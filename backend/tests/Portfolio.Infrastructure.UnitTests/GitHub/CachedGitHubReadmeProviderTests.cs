using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Portfolio.Application.Common;
using Portfolio.Domain.Projects;
using Portfolio.Infrastructure.GitHub;

namespace Portfolio.Infrastructure.UnitTests.GitHub;

public sealed class CachedGitHubReadmeProviderTests : IDisposable
{
    private static readonly TimeSpan ConfiguredCacheDuration = TimeSpan.FromMinutes(10);

    private readonly IGitHubReadmeApiClient gitHubReadmeApiClient = Substitute.For<IGitHubReadmeApiClient>();
    private readonly FakeTimeProvider fakeTimeProvider = new(new DateTimeOffset(2026, 11, 28, 9, 0, 0, TimeSpan.Zero));
    private readonly ServiceProvider hybridCacheServiceProvider;
    private readonly CachedGitHubReadmeProvider cachedGitHubReadmeProvider;

    public CachedGitHubReadmeProviderTests()
    {
        hybridCacheServiceProvider = new ServiceCollection()
            .AddSingleton<TimeProvider>(fakeTimeProvider)
            .AddHybridCache()
            .Services
            .BuildServiceProvider();

        var gitHubOptions = Options.Create(new GitHubOptions
        {
            Username = "octocat",
            CacheDuration = ConfiguredCacheDuration,
            StaleCacheRetention = TimeSpan.FromDays(7),
        });

        cachedGitHubReadmeProvider = new CachedGitHubReadmeProvider(
            gitHubReadmeApiClient,
            hybridCacheServiceProvider.GetRequiredService<HybridCache>(),
            fakeTimeProvider,
            gitHubOptions,
            NullLogger<CachedGitHubReadmeProvider>.Instance);
    }

    [Fact]
    public async Task FetchReadmeMarkdownAsync_WithinCacheDuration_DoesNotCallGitHubAgain()
    {
        GivenGitHubReturns(Result<string>.Success("# cached"));
        await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);
        fakeTimeProvider.Advance(ConfiguredCacheDuration - TimeSpan.FromSeconds(1));

        var fetchResult = await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);

        fetchResult.Value.ShouldBe("# cached");
        await gitHubReadmeApiClient.Received(1).FetchReadmeMarkdownAsync("portfolio", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task FetchReadmeMarkdownAsync_CachesEachRepositorySeparately()
    {
        gitHubReadmeApiClient.FetchReadmeMarkdownAsync("first", Arg.Any<CancellationToken>()).Returns(Result<string>.Success("first readme"));
        gitHubReadmeApiClient.FetchReadmeMarkdownAsync("second", Arg.Any<CancellationToken>()).Returns(Result<string>.Success("second readme"));

        var firstResult = await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("first", TestContext.Current.CancellationToken);
        var secondResult = await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("second", TestContext.Current.CancellationToken);

        firstResult.Value.ShouldBe("first readme");
        secondResult.Value.ShouldBe("second readme");
    }

    [Fact]
    public async Task FetchReadmeMarkdownAsync_AfterCacheExpiry_RefreshesFromGitHub()
    {
        GivenGitHubReturns(Result<string>.Success("old"));
        await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);
        GivenGitHubReturns(Result<string>.Success("new"));
        fakeTimeProvider.Advance(ConfiguredCacheDuration + TimeSpan.FromSeconds(1));

        var fetchResult = await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);

        fetchResult.Value.ShouldBe("new");
    }

    [Fact]
    public async Task FetchReadmeMarkdownAsync_WhenGitHubIsUnavailableAfterExpiry_ServesStaleReadme()
    {
        GivenGitHubReturns(Result<string>.Success("stale but available"));
        await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);
        GivenGitHubReturns(Result<string>.Failure(ProjectErrors.ProjectsSourceUnavailable));
        fakeTimeProvider.Advance(ConfiguredCacheDuration + TimeSpan.FromMinutes(1));

        var fetchResult = await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);

        fetchResult.Value.ShouldBe("stale but available");
    }

    [Fact]
    public async Task FetchReadmeMarkdownAsync_WhenReadmeWasRemovedAfterExpiry_ReturnsNotFound()
    {
        GivenGitHubReturns(Result<string>.Success("existing"));
        await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);
        GivenGitHubReturns(Result<string>.Failure(ProjectErrors.ReadmeNotFound));
        fakeTimeProvider.Advance(ConfiguredCacheDuration + TimeSpan.FromMinutes(1));

        var fetchResult = await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(ProjectErrors.ReadmeNotFound);
    }

    [Fact]
    public async Task FetchReadmeMarkdownAsync_WhenNothingIsCachedAndGitHubFails_ReturnsFailure()
    {
        GivenGitHubReturns(Result<string>.Failure(ProjectErrors.ProjectsSourceUnavailable));

        var fetchResult = await cachedGitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(ProjectErrors.ProjectsSourceUnavailable);
    }

    public void Dispose() => hybridCacheServiceProvider.Dispose();

    private void GivenGitHubReturns(Result<string> readmeResult) =>
        gitHubReadmeApiClient.FetchReadmeMarkdownAsync(Arg.Any<string>(), Arg.Any<CancellationToken>()).Returns(readmeResult);
}
