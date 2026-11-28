using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Portfolio.Application.Common;
using Portfolio.Domain.Articles;
using Portfolio.Infrastructure.Articles;

namespace Portfolio.Infrastructure.UnitTests.Articles;

public sealed class CachedArticleFeedProviderTests : IDisposable
{
    private static readonly TimeSpan ConfiguredCacheDuration = TimeSpan.FromMinutes(30);

    private readonly IDevToFeedClient devToFeedClient = Substitute.For<IDevToFeedClient>();
    private readonly FakeTimeProvider fakeTimeProvider = new(new DateTimeOffset(2026, 11, 28, 9, 0, 0, TimeSpan.Zero));
    private readonly ServiceProvider hybridCacheServiceProvider;
    private readonly CachedArticleFeedProvider cachedArticleFeedProvider;

    public CachedArticleFeedProviderTests()
    {
        hybridCacheServiceProvider = new ServiceCollection()
            .AddSingleton<TimeProvider>(fakeTimeProvider)
            .AddHybridCache()
            .Services
            .BuildServiceProvider();

        var devToOptions = Options.Create(new DevToOptions
        {
            Username = "me",
            CacheDuration = ConfiguredCacheDuration,
            StaleCacheRetention = TimeSpan.FromDays(7),
        });

        cachedArticleFeedProvider = new CachedArticleFeedProvider(
            devToFeedClient,
            hybridCacheServiceProvider.GetRequiredService<HybridCache>(),
            fakeTimeProvider,
            devToOptions,
            NullLogger<CachedArticleFeedProvider>.Instance);
    }

    [Fact]
    public async Task FetchArticlesAsync_WithinCacheDuration_DoesNotCallFeedAgain()
    {
        GivenFeedReturns(CreateArticles("cached"));
        await cachedArticleFeedProvider.FetchArticlesAsync(TestContext.Current.CancellationToken);
        fakeTimeProvider.Advance(ConfiguredCacheDuration - TimeSpan.FromSeconds(1));

        var fetchResult = await cachedArticleFeedProvider.FetchArticlesAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.Select(article => article.Title).ShouldBe(["cached"]);
        await devToFeedClient.Received(1).FetchArticlesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task FetchArticlesAsync_AfterCacheExpiry_RefreshesFromFeed()
    {
        GivenFeedReturns(CreateArticles("old"));
        await cachedArticleFeedProvider.FetchArticlesAsync(TestContext.Current.CancellationToken);
        GivenFeedReturns(CreateArticles("new"));
        fakeTimeProvider.Advance(ConfiguredCacheDuration + TimeSpan.FromSeconds(1));

        var fetchResult = await cachedArticleFeedProvider.FetchArticlesAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.Select(article => article.Title).ShouldBe(["new"]);
    }

    [Fact]
    public async Task FetchArticlesAsync_WhenFeedIsUnavailableAfterExpiry_ServesStaleArticles()
    {
        GivenFeedReturns(CreateArticles("stale"));
        await cachedArticleFeedProvider.FetchArticlesAsync(TestContext.Current.CancellationToken);
        devToFeedClient.FetchArticlesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<Article>>.Failure(ArticleErrors.ArticlesSourceUnavailable));
        fakeTimeProvider.Advance(ConfiguredCacheDuration + TimeSpan.FromMinutes(1));

        var fetchResult = await cachedArticleFeedProvider.FetchArticlesAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.Select(article => article.Title).ShouldBe(["stale"]);
    }

    [Fact]
    public async Task FetchArticlesAsync_WhenFeedIsUnavailableAndNothingIsCached_ReturnsFailure()
    {
        devToFeedClient.FetchArticlesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<Article>>.Failure(ArticleErrors.ArticlesSourceUnavailable));

        var fetchResult = await cachedArticleFeedProvider.FetchArticlesAsync(TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(ArticleErrors.ArticlesSourceUnavailable);
    }

    public void Dispose() => hybridCacheServiceProvider.Dispose();

    private void GivenFeedReturns(IReadOnlyList<Article> articles) =>
        devToFeedClient.FetchArticlesAsync(Arg.Any<CancellationToken>()).Returns(Result<IReadOnlyList<Article>>.Success(articles));

    private static Article[] CreateArticles(string title) =>
        [new Article(title, new Uri($"https://dev.to/me/{title}"), new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero), null, [])];
}
