using Portfolio.Application.Common;
using Portfolio.Domain.Projects;

namespace Portfolio.Infrastructure.GitHub;

public interface IGitHubApiClient
{
    Task<Result<IReadOnlyList<GitHubRepository>>> FetchPublicRepositoriesAsync(CancellationToken cancellationToken);
}
