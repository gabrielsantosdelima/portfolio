using Portfolio.Application.Common;

namespace Portfolio.Infrastructure.GitHub;

public interface IGitHubReadmeApiClient
{
    Task<Result<string>> FetchReadmeMarkdownAsync(string repositoryName, CancellationToken cancellationToken);
}
