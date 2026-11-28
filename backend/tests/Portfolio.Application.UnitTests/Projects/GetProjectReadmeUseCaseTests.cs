using Portfolio.Application.Common;
using Portfolio.Application.Projects;
using Portfolio.Domain.Projects;

namespace Portfolio.Application.UnitTests.Projects;

public sealed class GetProjectReadmeUseCaseTests
{
    private readonly IGitHubRepositoryProvider gitHubRepositoryProvider = Substitute.For<IGitHubRepositoryProvider>();
    private readonly IGitHubReadmeProvider gitHubReadmeProvider = Substitute.For<IGitHubReadmeProvider>();
    private readonly IMarkdownRenderer markdownRenderer = Substitute.For<IMarkdownRenderer>();

    [Fact]
    public async Task ExecuteAsync_ForPortfolioProject_ReturnsProjectWithRenderedReadme()
    {
        GivenRepositories(CreateRepository("portfolio"));
        gitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", Arg.Any<CancellationToken>())
            .Returns(Result<string>.Success("# Title"));
        markdownRenderer.RenderToSanitizedHtml("# Title").Returns("<h1>Title</h1>");

        var getReadmeResult = await CreateUseCase().ExecuteAsync("portfolio", TestContext.Current.CancellationToken);

        getReadmeResult.Value.ShouldBe(new ProjectReadmeDto(
            "portfolio",
            "Description",
            new Uri("https://github.com/octocat/portfolio"),
            null,
            "<h1>Title</h1>"));
    }

    [Fact]
    public async Task ExecuteAsync_MatchesRepositoryNameIgnoringCase()
    {
        GivenRepositories(CreateRepository("Portfolio"));
        gitHubReadmeProvider.FetchReadmeMarkdownAsync("Portfolio", Arg.Any<CancellationToken>())
            .Returns(Result<string>.Success("text"));
        markdownRenderer.RenderToSanitizedHtml("text").Returns("<p>text</p>");

        var getReadmeResult = await CreateUseCase().ExecuteAsync("portfolio", TestContext.Current.CancellationToken);

        getReadmeResult.Value.Name.ShouldBe("Portfolio");
    }

    [Fact]
    public async Task ExecuteAsync_ForUnknownRepository_ReturnsNotFoundWithoutFetchingReadme()
    {
        GivenRepositories(CreateRepository("portfolio"));

        var getReadmeResult = await CreateUseCase().ExecuteAsync("secret-repo", TestContext.Current.CancellationToken);

        getReadmeResult.Error.ShouldBe(ProjectErrors.ProjectNotFound);
        await gitHubReadmeProvider.DidNotReceive().FetchReadmeMarkdownAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExecuteAsync_ForForkedRepository_ReturnsNotFound()
    {
        GivenRepositories(CreateRepository("forked", isFork: true));

        var getReadmeResult = await CreateUseCase().ExecuteAsync("forked", TestContext.Current.CancellationToken);

        getReadmeResult.Error.ShouldBe(ProjectErrors.ProjectNotFound);
    }

    [Fact]
    public async Task ExecuteAsync_WhenReadmeIsMissing_ReturnsReadmeNotFound()
    {
        GivenRepositories(CreateRepository("portfolio"));
        gitHubReadmeProvider.FetchReadmeMarkdownAsync("portfolio", Arg.Any<CancellationToken>())
            .Returns(Result<string>.Failure(ProjectErrors.ReadmeNotFound));

        var getReadmeResult = await CreateUseCase().ExecuteAsync("portfolio", TestContext.Current.CancellationToken);

        getReadmeResult.Error.ShouldBe(ProjectErrors.ReadmeNotFound);
    }

    [Fact]
    public async Task ExecuteAsync_WhenRepositoriesAreUnavailable_ReturnsSameFailure()
    {
        gitHubRepositoryProvider.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Failure(ProjectErrors.ProjectsSourceUnavailable));

        var getReadmeResult = await CreateUseCase().ExecuteAsync("portfolio", TestContext.Current.CancellationToken);

        getReadmeResult.Error.ShouldBe(ProjectErrors.ProjectsSourceUnavailable);
    }

    private GetProjectReadmeUseCase CreateUseCase() => new(gitHubRepositoryProvider, gitHubReadmeProvider, markdownRenderer);

    private void GivenRepositories(params GitHubRepository[] repositories) =>
        gitHubRepositoryProvider.FetchPublicRepositoriesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<GitHubRepository>>.Success(repositories));

    private static GitHubRepository CreateRepository(string repositoryName, bool isFork = false) => new(
        repositoryName,
        "Description",
        null,
        [],
        0,
        new Uri($"https://github.com/octocat/{repositoryName}"),
        null,
        new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero),
        isFork,
        false);
}
