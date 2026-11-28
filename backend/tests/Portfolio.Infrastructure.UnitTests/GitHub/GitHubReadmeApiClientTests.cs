using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Portfolio.Domain.Projects;
using Portfolio.Infrastructure.GitHub;

namespace Portfolio.Infrastructure.UnitTests.GitHub;

public sealed class GitHubReadmeApiClientTests
{
    [Fact]
    public async Task FetchReadmeMarkdownAsync_RequestsRawReadmeOfConfiguredUsersRepository()
    {
        string? acceptHeader = null;
        var stubHandler = new StubHttpMessageHandler(request =>
        {
            acceptHeader = request.Headers.Accept.ToString();
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("# Hello", Encoding.UTF8) };
        });

        var fetchResult = await CreateClient(stubHandler).FetchReadmeMarkdownAsync("my repo", TestContext.Current.CancellationToken);

        fetchResult.Value.ShouldBe("# Hello");
        stubHandler.ReceivedRequestUrls.ShouldHaveSingleItem().AbsolutePath.ShouldBe("/repos/octocat/my%20repo/readme");
        acceptHeader.ShouldBe("application/vnd.github.raw+json");
    }

    [Fact]
    public async Task FetchReadmeMarkdownAsync_WhenGitHubReturnsNotFound_ReturnsReadmeNotFound()
    {
        var stubHandler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.NotFound));

        var fetchResult = await CreateClient(stubHandler).FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(ProjectErrors.ReadmeNotFound);
    }

    [Fact]
    public async Task FetchReadmeMarkdownAsync_WhenGitHubFails_ReturnsSourceUnavailable()
    {
        var stubHandler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.InternalServerError));

        var fetchResult = await CreateClient(stubHandler).FetchReadmeMarkdownAsync("portfolio", TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(ProjectErrors.ProjectsSourceUnavailable);
    }

    private static GitHubReadmeApiClient CreateClient(StubHttpMessageHandler stubHandler) => new(
        new HttpClient(stubHandler) { BaseAddress = new Uri("https://api.github.test/") },
        Options.Create(new GitHubOptions { Username = "octocat" }),
        NullLogger<GitHubReadmeApiClient>.Instance);
}
