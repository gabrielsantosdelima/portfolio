using Portfolio.Application.Common;
using Portfolio.Domain.Skills;

namespace Portfolio.Application.Skills;

public interface IGitHubLanguageUsageProvider
{
    Task<Result<IReadOnlyList<LanguageByteCount>>> FetchLanguageByteCountsAsync(CancellationToken cancellationToken);
}
