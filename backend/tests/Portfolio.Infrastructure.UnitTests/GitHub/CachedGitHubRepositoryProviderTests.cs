using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Portfolio.Application.Common;
using Portfolio.Domain.Projects;
using Portfolio.Infrastructure.GitHub;

namespace Portfolio.Infrastructure.UnitTests.GitHub;

public sealed class CachedGitHubRepositoryProviderTests : IDisposable
{
    private static readonly TimeSpan ConfiguredCacheDuration = TimeSpan.FromMinutes(10);

    private readonly IGitHubApiClient gitHubApiClient = Substitute.For<IGitHubApiClient>();
    private readonly FakeTimeProvider fakeTimeProvider = new(new DateTimeOffset(2026, 11, 28, 9, 0, 0, TimeSpan.Zero));
    private readonly ServiceProvider hybridCacheServiceProvider;
    private readonly CachedGitHubRepositoryProvider cachedGitHubRepositoryProvider;

    public CachedGitHubRepositoryProviderTests()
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

        cachedGitHubRepositoryProvider = new CachedGitHubRepositoryProvider(
            gitHubApiClient,
            hybridCacheServiceProvider.GetRequiredService<HybridCache>(),
            fakeTimeProvider,
            gitHubOptions,
            NullLogger<CachedGitHubRepositoryProvider>.Instance);
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_OnFirstCall_FetchesFromGitHub()
    {
        GivenGitHubReturns(CreateRepositories("first-project"));

        var fetchResult = await cachedGitHubRepositoryProvider.FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.Select(repository => repository.Name).ShouldBe(["first-project"]);
        await gitHubApiClient.Received(1).FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_WithinCacheDuration_ServesCachedRepositoriesWithoutCallingGitHub()
    {
        GivenGitHubReturns(CreateRepositories("cached-project"));
        await cachedGitHubRepositoryProvider.FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);
        GivenGitHubReturns(CreateRepositories("newer-project"));
        fakeTimeProvider.Advance(ConfiguredCacheDuration - TimeSpan.FromSeconds(1));

        var fetchResult = await cachedGitHubRepositoryProvider.FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.Select(repository => repository.Name).ShouldBe(["cached-project"]);
        await gitHubApiClient.Received(1).FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_AfterCacheDuration_RefreshesFromGitHub()
    {
        GivenGitHubReturns(CreateRepositories("cached-project"));
        await cachedGitHubRepositoryProvider.FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);
        GivenGitHubReturns(CreateRepositories("refreshed-project"));
        fakeTimeProvider.Advance(ConfiguredCacheDuration);

        var fetchResult = await cachedGitHubRepositoryProvider.FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.Select(repository => repository.Name).ShouldBe(["refreshed-project"]);
        await gitHubApiClient.Received(2).FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_WhenGitHubFailsAfterCacheDuration_ServesLastCachedRepositories()
    {
        GivenGitHubReturns(CreateRepositories("last-known-project"));
        await cachedGitHubRepositoryProvider.FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);
        GivenGitHubFails();
        fakeTimeProvider.Advance(ConfiguredCacheDuration + TimeSpan.FromMinutes(5));

        var fetchResult = await cachedGitHubRepositoryProvider.FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        fetchResult.IsSuccess.ShouldBeTrue();
        fetchResult.Value.Select(repository => repository.Name).ShouldBe(["last-known-project"]);
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_WhenGitHubFailsAndNothingIsCached_ReturnsUnavailableFailure()
    {
        GivenGitHubFails();

        var fetchResult = await cachedGitHubRepositoryProvider.FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        fetchResult.IsFailure.ShouldBeTrue();
        fetchResult.Error.ShouldBe(ProjectErrors.ProjectsSourceUnavailable);
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_AfterFailureWithoutCache_FetchesAgainOnNextCall()
    {
        GivenGitHubFails();
        await cachedGitHubRepositoryProvider.FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);
        GivenGitHubReturns(CreateRepositories("recovered-project"));

        var fetchResult = await cachedGitHubRepositoryProvider.FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.Select(repository => repository.Name).ShouldBe(["recovered-project"]);
    }

    public void Dispose() => hybridCacheServiceProvider.Dispose();

    private void GivenGitHubReturns(IReadOnlyList<GitHubRepository> gitHubRepositories) =>
        gitHubApiClient.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Success(gitHubRepositories));

    private void GivenGitHubFails() =>
        gitHubApiClient.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Failure(ProjectErrors.ProjectsSourceUnavailable));

    private static IReadOnlyList<GitHubRepository> CreateRepositories(string repositoryName) =>
    [
        new GitHubRepository(
            repositoryName,
            null,
            null,
            [],
            0,
            new Uri($"https://github.com/octocat/{repositoryName}"),
            null,
            new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
            false,
            false),
    ];
}
