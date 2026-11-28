using Portfolio.Application.Common;
using Portfolio.Domain.Certifications;

namespace Portfolio.Application.Certifications;

public interface ICertificationCatalog
{
    Task<Result<IReadOnlyList<Certification>>> ListAllCertificationsAsync(CancellationToken cancellationToken, ContentLanguage contentLanguage = ContentLanguage.English);
}
