using System.Text.Json;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Portfolio.Application.Certifications;
using Portfolio.Application.Common;
using Portfolio.Domain.Certifications;
using Portfolio.Infrastructure.Content;

namespace Portfolio.Infrastructure.Certifications;

public sealed partial class JsonFileCertificationCatalog(
    IOptions<CertificationDataOptions> certificationDataOptions,
    IHostEnvironment hostEnvironment,
    ILogger<JsonFileCertificationCatalog> logger) : ICertificationCatalog
{
    private static readonly JsonSerializerOptions CertificationJsonSerializerOptions = new(JsonSerializerDefaults.Web);

    public async Task<Result<IReadOnlyList<Certification>>> ListAllCertificationsAsync(CancellationToken cancellationToken, ContentLanguage contentLanguage = ContentLanguage.English)
    {
        var certificationFilePath = LocalizedContentFilePath.Resolve(
            Path.GetFullPath(certificationDataOptions.Value.FilePath, hostEnvironment.ContentRootPath),
            contentLanguage);

        try
        {
            await using var certificationFileStream = File.OpenRead(certificationFilePath);
            var certificationDocument = await JsonSerializer.DeserializeAsync<CertificationDocument>(
                certificationFileStream,
                CertificationJsonSerializerOptions,
                cancellationToken);

            IReadOnlyList<Certification> certifications =
            [
                .. (certificationDocument?.Certifications ?? []).Select(documentEntry => documentEntry.ToCertification()),
            ];

            return Result<IReadOnlyList<Certification>>.Success(certifications);
        }
        catch (Exception exception) when (exception is IOException or JsonException or InvalidDataException or UnauthorizedAccessException)
        {
            LogCertificationDataUnreadable(logger, certificationFilePath, exception);

            return Result<IReadOnlyList<Certification>>.Failure(CertificationErrors.CertificationDataUnavailable);
        }
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "Certification data file {CertificationFilePath} could not be read")]
    private static partial void LogCertificationDataUnreadable(ILogger logger, string certificationFilePath, Exception exception);
}
