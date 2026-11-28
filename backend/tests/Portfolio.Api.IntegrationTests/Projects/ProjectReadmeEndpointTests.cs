using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Portfolio.Api.IntegrationTests.Projects;

public sealed class ProjectReadmeEndpointTests : IAsyncDisposable
{
    private const string GitHubRepositoriesPath = $"/users/{GitHubStubbedWebApplicationFactory.StubGitHubUsername}/repos";
    private const string PortfolioReadmePath = $"/repos/{GitHubStubbedWebApplicationFactory.StubGitHubUsername}/portfolio/readme";

    private readonly GitHubStubbedWebApplicationFactory gitHubStubbedFactory = new();

    [Fact]
    public async Task GetReadme_RendersMarkdownAndExposesProjectDetails()
    {
        GivenGitHubListsRepositories("portfolio");
        GivenGitHubServesReadme("# Portfolio\n\nA **great** project.");

        using var readmeResponse = await RequestReadmeAsync("portfolio");
        var readmeJson = await readmeResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);

        readmeResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        readmeJson.GetProperty("name").GetString().ShouldBe("portfolio");
        readmeJson.GetProperty("repositoryUrl").GetString().ShouldBe("https://github.com/octocat/portfolio");
        readmeJson.GetProperty("readmeHtml").GetString()!.ShouldContain("<strong>great</strong>");
    }

    [Fact]
    public async Task GetReadme_WithMaliciousReadme_ReturnsSanitizedHtml()
    {
        GivenGitHubListsRepositories("portfolio");
        GivenGitHubServesReadme(
            "# Hi\n\n<script>alert('xss')</script>\n\n<img src=x onerror=alert(1)>\n\n[go](javascript:alert(1))\n\n<iframe src=\"https://evil.example\"></iframe>");

        using var readmeResponse = await RequestReadmeAsync("portfolio");
        var readmeHtml = (await readmeResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken))
            .GetProperty("readmeHtml").GetString()!;

        readmeHtml.ShouldContain("<h1");
        readmeHtml.ShouldNotContain("<script", Case.Insensitive);
        readmeHtml.ShouldNotContain("onerror", Case.Insensitive);
        readmeHtml.ShouldNotContain("javascript:", Case.Insensitive);
        readmeHtml.ShouldNotContain("<iframe", Case.Insensitive);
    }

    [Fact]
    public async Task GetReadme_ForRepositoryOutsideThePortfolio_ReturnsNotFoundWithoutCallingGitHubForReadme()
    {
        GivenGitHubListsRepositories("portfolio");

        using var readmeResponse = await RequestReadmeAsync("private-notes");

        readmeResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        gitHubStubbedFactory.GitHubApiStub.LogEntries.ShouldNotContain(entry => entry.RequestMessage!.Path.EndsWith("/readme"));
    }

    [Fact]
    public async Task GetReadme_WhenRepositoryHasNoReadme_ReturnsNotFoundProblemDetails()
    {
        GivenGitHubListsRepositories("portfolio");
        gitHubStubbedFactory.GitHubApiStub
            .Given(Request.Create().WithPath(PortfolioReadmePath).UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.NotFound));

        using var readmeResponse = await RequestReadmeAsync("portfolio");
        var problemDetails = await readmeResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        readmeResponse.StatusCode.ShouldBe(HttpStatusCode.NotFound);
        problemDetails!.Extensions["errorCode"]!.ToString().ShouldBe("Projects.ReadmeNotFound");
    }

    [Fact]
    public async Task GetReadme_WhenGitHubFails_ReturnsServiceUnavailable()
    {
        GivenGitHubListsRepositories("portfolio");
        gitHubStubbedFactory.GitHubApiStub
            .Given(Request.Create().WithPath(PortfolioReadmePath).UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.InternalServerError));

        using var readmeResponse = await RequestReadmeAsync("portfolio");

        readmeResponse.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
    }

    [Fact]
    public async Task GetReadme_WithinCacheDuration_DoesNotCallGitHubForReadmeAgain()
    {
        GivenGitHubListsRepositories("portfolio");
        GivenGitHubServesReadme("# cached");
        using var firstResponse = await RequestReadmeAsync("portfolio");

        using var secondResponse = await RequestReadmeAsync("portfolio");

        secondResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        gitHubStubbedFactory.GitHubApiStub.LogEntries.Count(entry => entry.RequestMessage!.Path.EndsWith("/readme")).ShouldBe(1);
    }

    public async ValueTask DisposeAsync() => await gitHubStubbedFactory.DisposeAsync();

    private async Task<HttpResponseMessage> RequestReadmeAsync(string repositoryName)
    {
        using var httpClient = gitHubStubbedFactory.CreateClient();

        return await httpClient.GetAsync($"/api/projects/{repositoryName}/readme", TestContext.Current.CancellationToken);
    }

    private void GivenGitHubServesReadme(string readmeMarkdown) =>
        gitHubStubbedFactory.GitHubApiStub
            .Given(Request.Create().WithPath(PortfolioReadmePath).UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "text/plain; charset=utf-8")
                .WithBody(readmeMarkdown));

    private void GivenGitHubListsRepositories(params string[] repositoryNames)
    {
        var repositoryJsonObjects = repositoryNames.Select(repositoryName => JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["name"] = repositoryName,
            ["description"] = "A project",
            ["language"] = "C#",
            ["topics"] = Array.Empty<string>(),
            ["stargazers_count"] = 0,
            ["html_url"] = $"https://github.com/octocat/{repositoryName}",
            ["homepage"] = null,
            ["pushed_at"] = "2026-11-20T10:00:00Z",
            ["created_at"] = "2025-01-01T00:00:00Z",
            ["fork"] = false,
            ["archived"] = false,
        }));

        gitHubStubbedFactory.GitHubApiStub
            .Given(Request.Create().WithPath(GitHubRepositoriesPath).UsingGet())
            .RespondWith(Response.Create()
                .WithHeader("Content-Type", "application/json")
                .WithBody($"[{string.Join(',', repositoryJsonObjects)}]"));
    }
}
