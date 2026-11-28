using Portfolio.Application.Common;

namespace Portfolio.Application.Certifications;

public sealed class ListCertificationsUseCase(ICertificationCatalog certificationCatalog, TimeProvider timeProvider)
{
    public async Task<Result<IReadOnlyList<CertificationDto>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var listCertificationsResult = await certificationCatalog.ListAllCertificationsAsync(cancellationToken);
        var today = DateOnly.FromDateTime(timeProvider.GetUtcNow().UtcDateTime);

        return listCertificationsResult.Map(certifications =>
            (IReadOnlyList<CertificationDto>)
            [
                .. certifications
                    .OrderByDescending(certification => certification.IssuedOn)
                    .ThenBy(certification => certification.Name, StringComparer.OrdinalIgnoreCase)
                    .Select(certification => CertificationDto.FromCertification(certification, today)),
            ]);
    }
}
