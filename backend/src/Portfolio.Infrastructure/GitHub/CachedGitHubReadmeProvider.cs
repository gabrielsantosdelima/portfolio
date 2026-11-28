using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Portfolio.Application.Common;
using Portfolio.Application.Projects;
using Portfolio.Domain.Errors;

namespace Portfolio.Infrastructure.GitHub;

public sealed partial class CachedGitHubReadmeProvider(
    IGitHubReadmeApiClient gitHubReadmeApiClient,
    HybridCache hybridCache,
    TimeProvider timeProvider,
    IOptions<GitHubOptions> gitHubOptions,
    ILogger<CachedGitHubReadmeProvider> logger) : IGitHubReadmeProvider
{
    private static readonly HybridCacheEntryOptions CacheOnlyReadEntryOptions = new()
    {
        Flags = HybridCacheEntryFlags.DisableUnderlyingData,
    };

    public async Task<Result<string>> FetchReadmeMarkdownAsync(string repositoryName, CancellationToken cancellationToken)
    {
        var cacheKey = BuildReadmeSnapshotCacheKey(repositoryName);
        var cachedSnapshot = await ReadCachedSnapshotAsync(cacheKey, cancellationToken);

        if (cachedSnapshot is not null && IsSnapshotFresh(cachedSnapshot))
        {
            return Result<string>.Success(cachedSnapshot.Markdown);
        }

        var fetchFromGitHubResult = await gitHubReadmeApiClient.FetchReadmeMarkdownAsync(repositoryName, cancellationToken);

        if (fetchFromGitHubResult.IsSuccess)
        {
            await StoreSnapshotAsync(cacheKey, fetchFromGitHubResult.Value, cancellationToken);
            return fetchFromGitHubResult;
        }

        var canServeStaleSnapshot = cachedSnapshot is not null
            && fetchFromGitHubResult.Error.Category == ErrorCategory.Unavailable;

        if (!canServeStaleSnapshot)
        {
            return fetchFromGitHubResult;
        }

        LogServingStaleReadme(logger, repositoryName, cachedSnapshot!.FetchedAt);

        return Result<string>.Success(cachedSnapshot.Markdown);
    }

    private string BuildReadmeSnapshotCacheKey(string repositoryName) =>
        $"github:readme:{gitHubOptions.Value.Username}:{repositoryName.ToLowerInvariant()}";

    private async Task<GitHubReadmeSnapshot?> ReadCachedSnapshotAsync(string cacheKey, CancellationToken cancellationToken) =>
        await hybridCache.GetOrCreateAsync<GitHubReadmeSnapshot?>(
            cacheKey,
            _ => ValueTask.FromResult<GitHubReadmeSnapshot?>(null),
            CacheOnlyReadEntryOptions,
            cancellationToken: cancellationToken);

    private bool IsSnapshotFresh(GitHubReadmeSnapshot cachedSnapshot) =>
        timeProvider.GetUtcNow() - cachedSnapshot.FetchedAt < gitHubOptions.Value.CacheDuration;

    private async Task StoreSnapshotAsync(string cacheKey, string readmeMarkdown, CancellationToken cancellationToken)
    {
        var snapshotRetention = gitHubOptions.Value.StaleCacheRetention;
        var snapshotEntryOptions = new HybridCacheEntryOptions
        {
            Expiration = snapshotRetention,
            LocalCacheExpiration = snapshotRetention,
        };
        var freshSnapshot = new GitHubReadmeSnapshot(readmeMarkdown, timeProvider.GetUtcNow());

        await hybridCache.SetAsync(cacheKey, freshSnapshot, snapshotEntryOptions, cancellationToken: cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "GitHub is unavailable; serving cached README for repository {RepositoryName} fetched at {SnapshotFetchedAt}")]
    private static partial void LogServingStaleReadme(ILogger logger, string repositoryName, DateTimeOffset snapshotFetchedAt);
}
