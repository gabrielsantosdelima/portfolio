using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Portfolio.Application.Common;
using Portfolio.Application.Projects;
using Portfolio.Domain.Projects;

namespace Portfolio.Infrastructure.GitHub;

public sealed partial class CachedGitHubRepositoryProvider(
    IGitHubApiClient gitHubApiClient,
    HybridCache hybridCache,
    TimeProvider timeProvider,
    IOptions<GitHubOptions> gitHubOptions,
    ILogger<CachedGitHubRepositoryProvider> logger) : IGitHubRepositoryProvider
{
    private static readonly HybridCacheEntryOptions CacheOnlyReadEntryOptions = new()
    {
        Flags = HybridCacheEntryFlags.DisableUnderlyingData,
    };

    public async Task<Result<IReadOnlyList<GitHubRepository>>> FetchPublicRepositoriesAsync(CancellationToken cancellationToken)
    {
        var cachedSnapshot = await ReadCachedSnapshotAsync(cancellationToken);

        if (cachedSnapshot is not null && IsSnapshotFresh(cachedSnapshot))
        {
            return Result<IReadOnlyList<GitHubRepository>>.Success(cachedSnapshot.Repositories);
        }

        var fetchFromGitHubResult = await gitHubApiClient.FetchPublicRepositoriesAsync(cancellationToken);

        if (fetchFromGitHubResult.IsSuccess)
        {
            await StoreSnapshotAsync(fetchFromGitHubResult.Value, cancellationToken);
            return fetchFromGitHubResult;
        }

        if (cachedSnapshot is null)
        {
            return fetchFromGitHubResult;
        }

        LogServingStaleRepositories(logger, gitHubOptions.Value.Username, cachedSnapshot.FetchedAt);

        return Result<IReadOnlyList<GitHubRepository>>.Success(cachedSnapshot.Repositories);
    }

    private string RepositorySnapshotCacheKey => $"github:repositories:{gitHubOptions.Value.Username}";

    private async Task<GitHubRepositorySnapshot?> ReadCachedSnapshotAsync(CancellationToken cancellationToken) =>
        await hybridCache.GetOrCreateAsync<GitHubRepositorySnapshot?>(
            RepositorySnapshotCacheKey,
            _ => ValueTask.FromResult<GitHubRepositorySnapshot?>(null),
            CacheOnlyReadEntryOptions,
            cancellationToken: cancellationToken);

    private bool IsSnapshotFresh(GitHubRepositorySnapshot cachedSnapshot) =>
        timeProvider.GetUtcNow() - cachedSnapshot.FetchedAt < gitHubOptions.Value.CacheDuration;

    private async Task StoreSnapshotAsync(IReadOnlyList<GitHubRepository> fetchedRepositories, CancellationToken cancellationToken)
    {
        var snapshotRetention = gitHubOptions.Value.StaleCacheRetention;
        var snapshotEntryOptions = new HybridCacheEntryOptions
        {
            Expiration = snapshotRetention,
            LocalCacheExpiration = snapshotRetention,
        };
        var freshSnapshot = new GitHubRepositorySnapshot(fetchedRepositories, timeProvider.GetUtcNow());

        await hybridCache.SetAsync(RepositorySnapshotCacheKey, freshSnapshot, snapshotEntryOptions, cancellationToken: cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "GitHub is unavailable; serving cached repositories for user {GitHubUsername} fetched at {SnapshotFetchedAt}")]
    private static partial void LogServingStaleRepositories(ILogger logger, string gitHubUsername, DateTimeOffset snapshotFetchedAt);
}
