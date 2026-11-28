using Portfolio.Application.Common;
using Portfolio.Domain.Projects;

namespace Portfolio.Application.Projects;

public interface IGitHubRepositoryProvider
{
    Task<Result<IReadOnlyList<GitHubRepository>>> FetchPublicRepositoriesAsync(CancellationToken cancellationToken);
}
