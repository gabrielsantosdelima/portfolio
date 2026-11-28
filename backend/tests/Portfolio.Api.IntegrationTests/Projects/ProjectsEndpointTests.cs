using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Portfolio.Api.IntegrationTests.Projects;

public sealed class ProjectsEndpointTests : IAsyncDisposable
{
    private const string ProjectsEndpointPath = "/api/projects";
    private const string GitHubRepositoriesPath = $"/users/{GitHubStubbedWebApplicationFactory.StubGitHubUsername}/repos";

    private readonly GitHubStubbedWebApplicationFactory gitHubStubbedFactory = new();

    [Fact]
    public async Task GetProjects_ReturnsOnlyOwnNonArchivedRepositoriesOrderedByLastPushNewestFirst()
    {
        GivenGitHubRespondsWithRepositories(
            BuildRepositoryJson("older-project", "2026-10-01T10:00:00Z", homepage: ""),
            BuildRepositoryJson("forked-project", "2026-11-25T10:00:00Z", isFork: true),
            BuildRepositoryJson("newest-project", "2026-11-20T10:00:00Z", homepage: "https://octocat.dev"),
            BuildRepositoryJson("archived-project", "2026-11-26T10:00:00Z", isArchived: true));

        using var projectsResponse = await RequestProjectsAsync();
        var projectsJson = await ReadJsonArrayAsync(projectsResponse);

        projectsResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        projectsJson.Select(project => project.GetProperty("name").GetString()).ShouldBe(["newest-project", "older-project"]);
    }

    [Fact]
    public async Task GetProjects_ExposesEveryProjectFieldInCamelCase()
    {
        GivenGitHubRespondsWithRepositories(BuildRepositoryJson("portfolio", "2026-11-20T10:00:00Z", homepage: "https://octocat.dev"));

        using var projectsResponse = await RequestProjectsAsync();
        var project = (await ReadJsonArrayAsync(projectsResponse)).ShouldHaveSingleItem();

        project.GetProperty("name").GetString().ShouldBe("portfolio");
        project.GetProperty("description").GetString().ShouldBe("The portfolio repository");
        project.GetProperty("primaryLanguage").GetString().ShouldBe("C#");
        project.GetProperty("topics").EnumerateArray().Select(topic => topic.GetString()).ShouldBe(["dotnet", "angular"]);
        project.GetProperty("starCount").GetInt32().ShouldBe(4);
        project.GetProperty("lastPushedAt").GetDateTimeOffset().ShouldBe(new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero));
        project.GetProperty("repositoryUrl").GetString().ShouldBe("https://github.com/octocat/portfolio");
        project.GetProperty("homepageUrl").GetString().ShouldBe("https://octocat.dev");
    }

    [Fact]
    public async Task GetProjects_WithoutHomepage_ReturnsNullHomepageUrl()
    {
        GivenGitHubRespondsWithRepositories(BuildRepositoryJson("portfolio", "2026-11-20T10:00:00Z", homepage: null));

        using var projectsResponse = await RequestProjectsAsync();
        var project = (await ReadJsonArrayAsync(projectsResponse)).ShouldHaveSingleItem();

        project.GetProperty("homepageUrl").ValueKind.ShouldBe(JsonValueKind.Null);
    }

    [Fact]
    public async Task GetProjects_WhenUserHasNoRepositories_ReturnsEmptyList()
    {
        GivenGitHubRespondsWithRepositories();

        using var projectsResponse = await RequestProjectsAsync();

        projectsResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        (await ReadJsonArrayAsync(projectsResponse)).ShouldBeEmpty();
    }

    [Fact]
    public async Task GetProjects_SendsConfiguredTokenAndGitHubApiHeaders()
    {
        GivenGitHubRespondsWithRepositories();

        using var projectsResponse = await RequestProjectsAsync();

        var gitHubRequest = gitHubStubbedFactory.GitHubApiStub.LogEntries.ShouldHaveSingleItem().RequestMessage!;
        gitHubRequest.Headers!["Authorization"].ShouldBe([$"Bearer {GitHubStubbedWebApplicationFactory.StubGitHubAccessToken}"]);
        gitHubRequest.Headers["Accept"].ShouldContain("application/vnd.github+json");
        gitHubRequest.Headers["X-GitHub-Api-Version"].ShouldBe(["2022-11-28"]);
        gitHubRequest.Headers.ShouldContainKey("User-Agent");
    }

    [Fact]
    public async Task GetProjects_WithinCacheDuration_DoesNotCallGitHubAgain()
    {
        GivenGitHubRespondsWithRepositories(BuildRepositoryJson("portfolio", "2026-11-20T10:00:00Z"));
        using var firstProjectsResponse = await RequestProjectsAsync();
        gitHubStubbedFactory.FakeTimeProvider.Advance(GitHubStubbedWebApplicationFactory.ConfiguredCacheDuration - TimeSpan.FromSeconds(1));

        using var secondProjectsResponse = await RequestProjectsAsync();

        secondProjectsResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        gitHubStubbedFactory.GitHubApiStub.LogEntries.Count().ShouldBe(1);
    }

    [Fact]
    public async Task GetProjects_WhenGitHubIsUnavailableAfterCacheExpiry_ServesLastCachedProjects()
    {
        GivenGitHubRespondsWithRepositories(BuildRepositoryJson("cached-project", "2026-11-20T10:00:00Z"));
        using var warmUpResponse = await RequestProjectsAsync();
        GivenGitHubRespondsWithServerError();
        gitHubStubbedFactory.FakeTimeProvider.Advance(GitHubStubbedWebApplicationFactory.ConfiguredCacheDuration + TimeSpan.FromMinutes(1));

        using var projectsResponse = await RequestProjectsAsync();
        var projectsJson = await ReadJsonArrayAsync(projectsResponse);

        projectsResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        projectsJson.Select(project => project.GetProperty("name").GetString()).ShouldBe(["cached-project"]);
    }

    [Fact]
    public async Task GetProjects_WhenGitHubIsUnavailableAndNothingIsCached_ReturnsServiceUnavailableProblemDetails()
    {
        GivenGitHubRespondsWithServerError();

        using var projectsResponse = await RequestProjectsAsync();
        var problemDetails = await projectsResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        projectsResponse.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        projectsResponse.Content.Headers.ContentType!.MediaType.ShouldBe("application/problem+json");
        problemDetails.ShouldNotBeNull();
        problemDetails.Status.ShouldBe(StatusCodes.Status503ServiceUnavailable);
        problemDetails.Extensions["errorCode"]!.ToString().ShouldBe("Projects.SourceUnavailable");
    }

    public async ValueTask DisposeAsync() => await gitHubStubbedFactory.DisposeAsync();

    private async Task<HttpResponseMessage> RequestProjectsAsync()
    {
        using var httpClient = gitHubStubbedFactory.CreateClient();

        return await httpClient.GetAsync(ProjectsEndpointPath, TestContext.Current.CancellationToken);
    }

    private static async Task<IReadOnlyList<JsonElement>> ReadJsonArrayAsync(HttpResponseMessage projectsResponse)
    {
        var projectsDocument = await projectsResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);

        return [.. projectsDocument.EnumerateArray()];
    }

    private void GivenGitHubRespondsWithRepositories(params string[] repositoryJsonObjects)
    {
        gitHubStubbedFactory.GitHubApiStub.Reset();
        gitHubStubbedFactory.GitHubApiStub
            .Given(Request.Create().WithPath(GitHubRepositoriesPath).UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody($"[{string.Join(',', repositoryJsonObjects)}]"));
    }

    private void GivenGitHubRespondsWithServerError()
    {
        gitHubStubbedFactory.GitHubApiStub.Reset();
        gitHubStubbedFactory.GitHubApiStub
            .Given(Request.Create().WithPath(GitHubRepositoriesPath).UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.InternalServerError));
    }

    private static string BuildRepositoryJson(
        string repositoryName,
        string pushedAt,
        string? homepage = null,
        bool isFork = false,
        bool isArchived = false) =>
        JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["name"] = repositoryName,
            ["description"] = $"The {repositoryName} repository",
            ["language"] = "C#",
            ["topics"] = new[] { "dotnet", "angular" },
            ["stargazers_count"] = 4,
            ["html_url"] = $"https://github.com/octocat/{repositoryName}",
            ["homepage"] = homepage,
            ["pushed_at"] = pushedAt,
            ["created_at"] = "2025-01-01T00:00:00Z",
            ["fork"] = isFork,
            ["archived"] = isArchived,
        });
}
