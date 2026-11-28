using System.Net;
using System.Text;
using System.Web;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Portfolio.Domain.Projects;
using Portfolio.Infrastructure.GitHub;

namespace Portfolio.Infrastructure.UnitTests.GitHub;

public sealed class GitHubApiClientTests
{
    private const string GitHubUsername = "octocat";

    [Fact]
    public async Task FetchPublicRepositoriesAsync_RequestsOwnerRepositoriesOfConfiguredUser()
    {
        var stubHandler = new StubHttpMessageHandler(_ => CreateJsonResponse(BuildRepositoryPageJson(1, "portfolio")));

        await CreateGitHubApiClient(stubHandler).FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        var requestedUrl = stubHandler.ReceivedRequestUrls.ShouldHaveSingleItem();
        requestedUrl.AbsolutePath.ShouldBe($"/users/{GitHubUsername}/repos");
        var queryParameters = HttpUtility.ParseQueryString(requestedUrl.Query);
        queryParameters["type"].ShouldBe("owner");
        queryParameters["per_page"].ShouldBe("100");
        queryParameters["page"].ShouldBe("1");
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_DeserializesGitHubSnakeCasePayload()
    {
        var stubHandler = new StubHttpMessageHandler(_ => CreateJsonResponse(BuildRepositoryPageJson(1, "portfolio")));

        var fetchResult = await CreateGitHubApiClient(stubHandler).FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        var gitHubRepository = fetchResult.Value.ShouldHaveSingleItem();
        gitHubRepository.Name.ShouldBe("portfolio-1");
        gitHubRepository.StarCount.ShouldBe(7);
        gitHubRepository.PrimaryLanguage.ShouldBe("C#");
        gitHubRepository.Topics.ShouldBe(["dotnet"]);
        gitHubRepository.RepositoryUrl.ShouldBe(new Uri("https://github.com/octocat/portfolio-1"));
        gitHubRepository.HomepageUrl.ShouldBe(new Uri("https://octocat.dev"));
        gitHubRepository.LastPushedAt.ShouldBe(new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero));
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_WhenFirstPageIsFull_FetchesFollowingPages()
    {
        var stubHandler = new StubHttpMessageHandler(request =>
        {
            var requestedPage = HttpUtility.ParseQueryString(request.RequestUri!.Query)["page"];
            var repositoriesOnPage = requestedPage == "1" ? 100 : 3;
            return CreateJsonResponse(BuildRepositoryPageJson(repositoriesOnPage, $"page{requestedPage}"));
        });

        var fetchResult = await CreateGitHubApiClient(stubHandler).FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.Count.ShouldBe(103);
        stubHandler.ReceivedRequestUrls.Count.ShouldBe(2);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.Forbidden)]
    [InlineData(HttpStatusCode.NotFound)]
    public async Task FetchPublicRepositoriesAsync_WhenGitHubRespondsWithError_ReturnsUnavailableFailure(HttpStatusCode gitHubStatusCode)
    {
        var stubHandler = new StubHttpMessageHandler(_ => new HttpResponseMessage(gitHubStatusCode));

        var fetchResult = await CreateGitHubApiClient(stubHandler).FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(ProjectErrors.ProjectsSourceUnavailable);
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_WhenPayloadIsMalformed_ReturnsUnavailableFailure()
    {
        var stubHandler = new StubHttpMessageHandler(_ => CreateJsonResponse("{ not json"));

        var fetchResult = await CreateGitHubApiClient(stubHandler).FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(ProjectErrors.ProjectsSourceUnavailable);
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_WhenNetworkFails_ReturnsUnavailableFailure()
    {
        var stubHandler = new StubHttpMessageHandler(_ => throw new HttpRequestException("Connection refused"));

        var fetchResult = await CreateGitHubApiClient(stubHandler).FetchPublicRepositoriesAsync(TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(ProjectErrors.ProjectsSourceUnavailable);
    }

    [Fact]
    public async Task FetchPublicRepositoriesAsync_WhenCallerCancels_PropagatesCancellation()
    {
        using var cancellationTokenSource = new CancellationTokenSource();
        await cancellationTokenSource.CancelAsync();
        var stubHandler = new StubHttpMessageHandler(_ => CreateJsonResponse("[]"));

        await Should.ThrowAsync<OperationCanceledException>(() =>
            CreateGitHubApiClient(stubHandler).FetchPublicRepositoriesAsync(cancellationTokenSource.Token));
    }

    private static GitHubApiClient CreateGitHubApiClient(StubHttpMessageHandler stubHandler)
    {
        var httpClient = new HttpClient(stubHandler) { BaseAddress = new Uri("https://api.github.test/") };
        var gitHubOptions = Options.Create(new GitHubOptions { Username = GitHubUsername });

        return new GitHubApiClient(httpClient, gitHubOptions, NullLogger<GitHubApiClient>.Instance);
    }

    private static HttpResponseMessage CreateJsonResponse(string jsonPayload) => new(HttpStatusCode.OK)
    {
        Content = new StringContent(jsonPayload, Encoding.UTF8, "application/json"),
    };

    private static string BuildRepositoryPageJson(int numberOfRepositories, string repositoryNamePrefix)
    {
        var repositoryJsonObjects = Enumerable.Range(1, numberOfRepositories).Select(repositoryIndex => $$"""
            {
              "name": "{{repositoryNamePrefix}}-{{repositoryIndex}}",
              "description": "Repository {{repositoryIndex}}",
              "language": "C#",
              "topics": ["dotnet"],
              "stargazers_count": 7,
              "html_url": "https://github.com/octocat/{{repositoryNamePrefix}}-{{repositoryIndex}}",
              "homepage": "https://octocat.dev",
              "pushed_at": "2026-11-20T10:00:00Z",
              "created_at": "2025-01-01T00:00:00Z",
              "fork": false,
              "archived": false
            }
            """);

        return $"[{string.Join(',', repositoryJsonObjects)}]";
    }
}
