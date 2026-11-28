using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Portfolio.Application.Articles;
using Portfolio.Application.Common;
using Portfolio.Domain.Articles;

namespace Portfolio.Infrastructure.Articles;

public sealed partial class CachedArticleFeedProvider(
    IDevToFeedClient devToFeedClient,
    HybridCache hybridCache,
    TimeProvider timeProvider,
    IOptions<DevToOptions> devToOptions,
    ILogger<CachedArticleFeedProvider> logger) : IArticleFeedProvider
{
    private static readonly HybridCacheEntryOptions CacheOnlyReadEntryOptions = new()
    {
        Flags = HybridCacheEntryFlags.DisableUnderlyingData,
    };

    public async Task<Result<IReadOnlyList<Article>>> FetchArticlesAsync(CancellationToken cancellationToken)
    {
        var cachedSnapshot = await ReadCachedSnapshotAsync(cancellationToken);

        if (cachedSnapshot is not null && IsSnapshotFresh(cachedSnapshot))
        {
            return Result<IReadOnlyList<Article>>.Success(cachedSnapshot.Articles);
        }

        var fetchFromFeedResult = await devToFeedClient.FetchArticlesAsync(cancellationToken);

        if (fetchFromFeedResult.IsSuccess)
        {
            await StoreSnapshotAsync(fetchFromFeedResult.Value, cancellationToken);
            return fetchFromFeedResult;
        }

        if (cachedSnapshot is null)
        {
            return fetchFromFeedResult;
        }

        LogServingStaleArticles(logger, devToOptions.Value.Username, cachedSnapshot.FetchedAt);

        return Result<IReadOnlyList<Article>>.Success(cachedSnapshot.Articles);
    }

    private string ArticleSnapshotCacheKey => $"devto:articles:{devToOptions.Value.Username}";

    private async Task<ArticleFeedSnapshot?> ReadCachedSnapshotAsync(CancellationToken cancellationToken) =>
        await hybridCache.GetOrCreateAsync<ArticleFeedSnapshot?>(
            ArticleSnapshotCacheKey,
            _ => ValueTask.FromResult<ArticleFeedSnapshot?>(null),
            CacheOnlyReadEntryOptions,
            cancellationToken: cancellationToken);

    private bool IsSnapshotFresh(ArticleFeedSnapshot cachedSnapshot) =>
        timeProvider.GetUtcNow() - cachedSnapshot.FetchedAt < devToOptions.Value.CacheDuration;

    private async Task StoreSnapshotAsync(IReadOnlyList<Article> fetchedArticles, CancellationToken cancellationToken)
    {
        var snapshotRetention = devToOptions.Value.StaleCacheRetention;
        var snapshotEntryOptions = new HybridCacheEntryOptions
        {
            Expiration = snapshotRetention,
            LocalCacheExpiration = snapshotRetention,
        };
        var freshSnapshot = new ArticleFeedSnapshot(fetchedArticles, timeProvider.GetUtcNow());

        await hybridCache.SetAsync(ArticleSnapshotCacheKey, freshSnapshot, snapshotEntryOptions, cancellationToken: cancellationToken);
    }

    [LoggerMessage(Level = LogLevel.Warning, Message = "The dev.to feed is unavailable; serving cached articles for user {DevToUsername} fetched at {SnapshotFetchedAt}")]
    private static partial void LogServingStaleArticles(ILogger logger, string devToUsername, DateTimeOffset snapshotFetchedAt);
}
