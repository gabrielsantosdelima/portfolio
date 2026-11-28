using Portfolio.Application.Common;
using Portfolio.Domain.Experience;

namespace Portfolio.Application.Experience;

public interface IExperienceCatalog
{
    Task<Result<IReadOnlyList<ExperienceEntry>>> ListAllEntriesAsync(CancellationToken cancellationToken, ContentLanguage contentLanguage = ContentLanguage.English);
}
