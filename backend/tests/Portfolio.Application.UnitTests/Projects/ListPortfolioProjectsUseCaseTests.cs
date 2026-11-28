using Portfolio.Application.Common;
using Portfolio.Application.Projects;
using Portfolio.Domain.Projects;

namespace Portfolio.Application.UnitTests.Projects;

public sealed class ListPortfolioProjectsUseCaseTests
{
    private static readonly DateTimeOffset ReferencePushDate = new(2026, 11, 1, 12, 0, 0, TimeSpan.Zero);

    private readonly IGitHubRepositoryProvider gitHubRepositoryProvider = Substitute.For<IGitHubRepositoryProvider>();

    [Fact]
    public async Task ExecuteAsync_ExcludesForksAndArchivedRepositories()
    {
        GivenProviderReturnsRepositories(
            CreateGitHubRepository("kept-project", ReferencePushDate),
            CreateGitHubRepository("forked-project", ReferencePushDate, isFork: true),
            CreateGitHubRepository("archived-project", ReferencePushDate, isArchived: true));

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Value.Select(project => project.Name).ShouldBe(["kept-project"]);
    }

    [Fact]
    public async Task ExecuteAsync_OrdersProjectsByLastPushDateNewestFirst()
    {
        GivenProviderReturnsRepositories(
            CreateGitHubRepository("oldest-project", ReferencePushDate.AddDays(-30)),
            CreateGitHubRepository("newest-project", ReferencePushDate),
            CreateGitHubRepository("middle-project", ReferencePushDate.AddDays(-2)));

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Value.Select(project => project.Name).ShouldBe(["newest-project", "middle-project", "oldest-project"]);
    }

    [Fact]
    public async Task ExecuteAsync_MapsEveryRepositoryFieldToProjectDto()
    {
        var gitHubRepository = new GitHubRepository(
            "portfolio",
            "Personal portfolio",
            "TypeScript",
            ["angular", "dotnet"],
            12,
            new Uri("https://github.com/octocat/portfolio"),
            new Uri("https://octocat.dev"),
            ReferencePushDate,
            false,
            false);
        GivenProviderReturnsRepositories(gitHubRepository);

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.Value.ShouldHaveSingleItem().ShouldBeEquivalentTo(new ProjectDto(
            "portfolio",
            "Personal portfolio",
            "TypeScript",
            ["angular", "dotnet"],
            12,
            ReferencePushDate,
            new Uri("https://github.com/octocat/portfolio"),
            new Uri("https://octocat.dev")));
    }

    [Fact]
    public async Task ExecuteAsync_WhenProviderFails_ReturnsSameFailure()
    {
        gitHubRepositoryProvider.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Failure(ProjectErrors.ProjectsSourceUnavailable));

        var listProjectsResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listProjectsResult.IsFailure.ShouldBeTrue();
        listProjectsResult.Error.ShouldBe(ProjectErrors.ProjectsSourceUnavailable);
    }

    private ListPortfolioProjectsUseCase CreateUseCase() => new(gitHubRepositoryProvider);

    private void GivenProviderReturnsRepositories(params GitHubRepository[] gitHubRepositories) =>
        gitHubRepositoryProvider.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Success(gitHubRepositories));

    private static GitHubRepository CreateGitHubRepository(
        string repositoryName,
        DateTimeOffset lastPushedAt,
        bool isFork = false,
        bool isArchived = false) => new(
        repositoryName,
        null,
        null,
        [],
        0,
        new Uri($"https://github.com/octocat/{repositoryName}"),
        null,
        lastPushedAt,
        isFork,
        isArchived);
}
