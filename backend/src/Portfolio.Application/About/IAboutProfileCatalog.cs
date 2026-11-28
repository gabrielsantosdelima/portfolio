using Portfolio.Application.Common;
using Portfolio.Domain.About;

namespace Portfolio.Application.About;

public interface IAboutProfileCatalog
{
    Task<Result<AboutProfile>> GetProfileAsync(CancellationToken cancellationToken);
}
