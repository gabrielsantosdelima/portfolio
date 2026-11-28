using Portfolio.Application.Common;
using Portfolio.Application.Projects;
using Portfolio.Domain.Projects;

namespace Portfolio.Application.UnitTests.Projects;

public sealed class ListPortfolioProjectsWithFeaturedFirstUseCaseTests
{
    private static readonly DateTimeOffset ReferencePushDate = new(2026, 11, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly IGitHubRepositoryProvider gitHubRepositoryProvider = Substitute.For<IGitHubRepositoryProvider>();
    private readonly IFeaturedProjectCatalog featuredProjectCatalog = Substitute.For<IFeaturedProjectCatalog>();

    [Fact]
    public async Task ExecuteAsync_PinsFeaturedProjectsAtTopInConfiguredOrder()
    {
        GivenRepositories("newest", "middle", "oldest");
        GivenFeaturedNames("oldest", "middle");

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Value.Select(project => project.Name).ShouldBe(["oldest", "middle", "newest"]);
    }

    [Fact]
    public async Task ExecuteAsync_MarksOnlyFeaturedProjectsAsFeatured()
    {
        GivenRepositories("newest", "oldest");
        GivenFeaturedNames("oldest");

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Value.Select(project => project.IsFeatured).ShouldBe([true, false]);
    }

    [Fact]
    public async Task ExecuteAsync_IgnoresUnknownFeaturedNames()
    {
        GivenRepositories("newest", "oldest");
        GivenFeaturedNames("does-not-exist", "oldest");

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Value.Select(project => project.Name).ShouldBe(["oldest", "newest"]);
    }

    [Fact]
    public async Task ExecuteAsync_MatchesFeaturedNamesIgnoringCase()
    {
        GivenRepositories("newest", "Oldest");
        GivenFeaturedNames("OLDEST");

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Value.First().Name.ShouldBe("Oldest");
    }

    [Fact]
    public async Task ExecuteAsync_ListsRepeatedFeaturedNameOnlyOnce()
    {
        GivenRepositories("newest", "oldest");
        GivenFeaturedNames("oldest", "oldest");

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Value.Select(project => project.Name).ShouldBe(["oldest", "newest"]);
    }

    [Fact]
    public async Task ExecuteAsync_WithoutFeaturedNames_KeepsLastPushOrder()
    {
        GivenRepositories("newest", "oldest");
        GivenFeaturedNames();

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Value.Select(project => project.Name).ShouldBe(["newest", "oldest"]);
        listProjectsResult.Value.ShouldAllBe(project => !project.IsFeatured);
    }

    [Fact]
    public async Task ExecuteAsync_DoesNotFeatureForkedRepositories()
    {
        gitHubRepositoryProvider.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Success(
                [CreateRepository("kept", ReferencePushDate), CreateRepository("forked", ReferencePushDate, isFork: true)]));
        GivenFeaturedNames("forked");

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Value.Select(project => project.Name).ShouldBe(["kept"]);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProviderFails_ReturnsSameFailure()
    {
        gitHubRepositoryProvider.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Failure(ProjectErrors.ProjectsSourceUnavailable));
        GivenFeaturedNames("anything");

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Error.ShouldBe(ProjectErrors.ProjectsSourceUnavailable);
    }

    private ListPortfolioProjectsWithFeaturedFirstUseCase CreateUseCase() =>
        new(new ListPortfolioProjectsUseCase(gitHubRepositoryProvider), featuredProjectCatalog);

    private void GivenFeaturedNames(params string[] featuredNames) =>
        featuredProjectCatalog.ListFeaturedRepositoryNamesInPinOrder().Returns(featuredNames);

    private void GivenRepositories(params string[] repositoryNamesNewestFirst)
    {
        var repositories = repositoryNamesNewestFirst
            .Select((repositoryName, index) => CreateRepository(repositoryName, ReferencePushDate.AddDays(-index)))
            .ToArray();

        gitHubRepositoryProvider.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Success(repositories));
    }

    private static GitHubRepository CreateRepository(string repositoryName, DateTimeOffset lastPushedAt, bool isFork = false) => new(
        repositoryName,
        null,
        null,
        [],
        0,
        new Uri($"https://github.com/octocat/{repositoryName}"),
        null,
        lastPushedAt,
        isFork,
        false);
}
