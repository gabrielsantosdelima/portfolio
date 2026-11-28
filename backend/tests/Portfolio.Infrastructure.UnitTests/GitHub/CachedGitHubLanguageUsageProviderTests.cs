using Microsoft.Extensions.Caching.Hybrid;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Time.Testing;
using Portfolio.Application.Common;
using Portfolio.Application.Projects;
using Portfolio.Domain.Projects;
using Portfolio.Domain.Skills;
using Portfolio.Infrastructure.GitHub;

namespace Portfolio.Infrastructure.UnitTests.GitHub;

public sealed class CachedGitHubLanguageUsageProviderTests : IDisposable
{
    private static readonly TimeSpan ConfiguredCacheDuration = TimeSpan.FromMinutes(10);

    private readonly IGitHubRepositoryProvider gitHubRepositoryProvider = Substitute.For<IGitHubRepositoryProvider>();
    private readonly IGitHubLanguageApiClient gitHubLanguageApiClient = Substitute.For<IGitHubLanguageApiClient>();
    private readonly FakeTimeProvider fakeTimeProvider = new(new DateTimeOffset(2026, 11, 28, 9, 0, 0, TimeSpan.Zero));
    private readonly ServiceProvider hybridCacheServiceProvider;
    private readonly CachedGitHubLanguageUsageProvider cachedGitHubLanguageUsageProvider;

    public CachedGitHubLanguageUsageProviderTests()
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

        cachedGitHubLanguageUsageProvider = new CachedGitHubLanguageUsageProvider(
            gitHubRepositoryProvider,
            gitHubLanguageApiClient,
            hybridCacheServiceProvider.GetRequiredService<HybridCache>(),
            fakeTimeProvider,
            gitHubOptions,
            NullLogger<CachedGitHubLanguageUsageProvider>.Instance);
    }

    [Fact]
    public async Task FetchLanguageByteCountsAsync_SumsBytesPerLanguageAcrossEligibleRepositories()
    {
        GivenRepositories(CreateRepository("api"), CreateRepository("site"), CreateRepository("forked", isFork: true));
        GivenLanguages("api", new Dictionary<string, long> { ["C#"] = 100, ["HTML"] = 10 });
        GivenLanguages("site", new Dictionary<string, long> { ["C#"] = 50, ["TypeScript"] = 200 });

        var fetchResult = await cachedGitHubLanguageUsageProvider.FetchLanguageByteCountsAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.ShouldBe(
            [new LanguageByteCount("C#", 150), new LanguageByteCount("HTML", 10), new LanguageByteCount("TypeScript", 200)],
            ignoreOrder: true);
        await gitHubLanguageApiClient.DidNotReceive().FetchRepositoryLanguageBytesAsync("forked", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task FetchLanguageByteCountsAsync_WithinCacheDuration_DoesNotCallGitHubAgain()
    {
        GivenRepositories(CreateRepository("api"));
        GivenLanguages("api", new Dictionary<string, long> { ["C#"] = 100 });
        await cachedGitHubLanguageUsageProvider.FetchLanguageByteCountsAsync(TestContext.Current.CancellationToken);
        fakeTimeProvider.Advance(ConfiguredCacheDuration - TimeSpan.FromSeconds(1));

        await cachedGitHubLanguageUsageProvider.FetchLanguageByteCountsAsync(TestContext.Current.CancellationToken);

        await gitHubLanguageApiClient.Received(1).FetchRepositoryLanguageBytesAsync("api", Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task FetchLanguageByteCountsAsync_WhenGitHubFailsAfterExpiry_ServesStaleUsage()
    {
        GivenRepositories(CreateRepository("api"));
        GivenLanguages("api", new Dictionary<string, long> { ["C#"] = 100 });
        await cachedGitHubLanguageUsageProvider.FetchLanguageByteCountsAsync(TestContext.Current.CancellationToken);
        gitHubLanguageApiClient.FetchRepositoryLanguageBytesAsync("api", Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyDictionary<string, long>>.Failure(SkillErrors.LanguageUsageUnavailable));
        fakeTimeProvider.Advance(ConfiguredCacheDuration + TimeSpan.FromMinutes(1));

        var fetchResult = await cachedGitHubLanguageUsageProvider.FetchLanguageByteCountsAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.ShouldBe([new LanguageByteCount("C#", 100)]);
    }

    [Fact]
    public async Task FetchLanguageByteCountsAsync_WhenAnyRepositoryFailsAndNothingIsCached_ReturnsUnavailable()
    {
        GivenRepositories(CreateRepository("api"), CreateRepository("site"));
        GivenLanguages("api", new Dictionary<string, long> { ["C#"] = 100 });
        gitHubLanguageApiClient.FetchRepositoryLanguageBytesAsync("site", Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyDictionary<string, long>>.Failure(SkillErrors.LanguageUsageUnavailable));

        var fetchResult = await cachedGitHubLanguageUsageProvider.FetchLanguageByteCountsAsync(TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(SkillErrors.LanguageUsageUnavailable);
    }

    [Fact]
    public async Task FetchLanguageByteCountsAsync_WhenRepositoriesCannotBeListed_ReturnsUnavailable()
    {
        gitHubRepositoryProvider.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Failure(ProjectErrors.ProjectsSourceUnavailable));

        var fetchResult = await cachedGitHubLanguageUsageProvider.FetchLanguageByteCountsAsync(TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(SkillErrors.LanguageUsageUnavailable);
    }

    public void Dispose() => hybridCacheServiceProvider.Dispose();

    private void GivenRepositories(params GitHubRepository[] repositories) =>
        gitHubRepositoryProvider.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Success(repositories));

    private void GivenLanguages(string repositoryName, Dictionary<string, long> languageBytes) =>
        gitHubLanguageApiClient.FetchRepositoryLanguageBytesAsync(repositoryName, Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyDictionary<string, long>>.Success(languageBytes));

    private static GitHubRepository CreateRepository(string repositoryName, bool isFork = false) => new(
        repositoryName,
        null,
        null,
        [],
        0,
        new Uri($"https://github.com/octocat/{repositoryName}"),
        null,
        new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
        isFork,
        false);
}
