using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Portfolio.Application.About;
using Portfolio.Application.Common;
using Portfolio.Domain.About;
using Portfolio.Infrastructure.Content;

namespace Portfolio.Infrastructure.About;

public sealed partial class JsonFileAboutProfileCatalog(
    IOptions<AboutDataOptions> aboutDataOptions,
    IHostEnvironment hostEnvironment,
    ILogger<JsonFileAboutProfileCatalog> logger) : IAboutProfileCatalog
{
    private static readonly JsonSerializerOptions AboutJsonSerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<Result<AboutProfile>> GetProfileAsync(CancellationToken cancellationToken, ContentLanguage contentLanguage = ContentLanguage.English)
    {
        var aboutFilePath = LocalizedContentFilePath.Resolve(
            Path.GetFullPath(aboutDataOptions.Value.FilePath, hostEnvironment.ContentRootPath),
            contentLanguage);

        try
        {
            await using var aboutFileStream = File.OpenRead(aboutFilePath);
            var aboutDocument = await JsonSerializer.DeserializeAsync<AboutDocument>(
                aboutFileStream,
                AboutJsonSerializerOptions,
                cancellationToken) ?? throw new InvalidDataException("The about data file is empty.");

            return Result<AboutProfile>.Success(aboutDocument.ToAboutProfile());
        }
        catch (Exception exception) when (exception is IOException or JsonException or InvalidDataException or UnauthorizedAccessException)
        {
            LogAboutDataUnreadable(logger, aboutFilePath, exception);

            return Result<AboutProfile>.Failure(AboutErrors.AboutDataUnavailable);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "About data file {AboutFilePath} could not be read")]
    private static partial void LogAboutDataUnreadable(ILogger logger, string aboutFilePath, Exception exception);
}
