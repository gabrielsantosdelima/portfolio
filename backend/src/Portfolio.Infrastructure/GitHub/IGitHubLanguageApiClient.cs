using Portfolio.Application.Common;

namespace Portfolio.Infrastructure.GitHub;

public interface IGitHubLanguageApiClient
{
    Task<Result<IReadOnlyDictionary<string, long>>> FetchRepositoryLanguageBytesAsync(
        string repositoryName,
        CancellationToken cancellationToken);
}
