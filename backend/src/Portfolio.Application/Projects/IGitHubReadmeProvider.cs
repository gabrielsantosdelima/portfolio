using Portfolio.Application.Common;

namespace Portfolio.Application.Projects;

public interface IGitHubReadmeProvider
{
    Task<Result<string>> FetchReadmeMarkdownAsync(string repositoryName, CancellationToken cancellationToken);
}
