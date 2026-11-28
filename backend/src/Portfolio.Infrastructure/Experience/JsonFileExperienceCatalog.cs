using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Portfolio.Application.Common;
using Portfolio.Application.Experience;
using Portfolio.Infrastructure.Content;
using Portfolio.Domain.Experience;

namespace Portfolio.Infrastructure.Experience;

public sealed partial class JsonFileExperienceCatalog(
    IOptions<ExperienceDataOptions> experienceDataOptions,
    IHostEnvironment hostEnvironment,
    ILogger<JsonFileExperienceCatalog> logger) : IExperienceCatalog
{
    private static readonly JsonSerializerOptions ExperienceJsonSerializerOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase) },
    };

    public async Task<Result<IReadOnlyList<ExperienceEntry>>> ListAllEntriesAsync(CancellationToken cancellationToken, ContentLanguage contentLanguage = ContentLanguage.English)
    {
        var experienceFilePath = LocalizedContentFilePath.Resolve(
            Path.GetFullPath(experienceDataOptions.Value.FilePath, hostEnvironment.ContentRootPath),
            contentLanguage);

        try
        {
            await using var experienceFileStream = File.OpenRead(experienceFilePath);
            var experienceDocument = await JsonSerializer.DeserializeAsync<ExperienceDocument>(
                experienceFileStream,
                ExperienceJsonSerializerOptions,
                cancellationToken);

            IReadOnlyList<ExperienceEntry> experienceEntries =
            [
                .. (experienceDocument?.Entries ?? []).Select(documentEntry => documentEntry.ToExperienceEntry()),
            ];

            return Result<IReadOnlyList<ExperienceEntry>>.Success(experienceEntries);
        }
        catch (Exception exception) when (exception is IOException or JsonException or InvalidDataException or UnauthorizedAccessException)
        {
            LogExperienceDataUnreadable(logger, experienceFilePath, exception);

            return Result<IReadOnlyList<ExperienceEntry>>.Failure(ExperienceErrors.ExperienceDataUnavailable);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Experience data file {ExperienceFilePath} could not be read")]
    private static partial void LogExperienceDataUnreadable(ILogger logger, string experienceFilePath, Exception exception);
}
