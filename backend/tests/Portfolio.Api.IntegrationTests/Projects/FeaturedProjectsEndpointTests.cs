using System.Net.Http.Json;
using System.Text.Json;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Portfolio.Api.IntegrationTests.Projects;

public sealed class FeaturedProjectsEndpointTests : IAsyncDisposable
{
    private const string GitHubRepositoriesPath = $"/users/{GitHubStubbedWebApplicationFactory.StubGitHubUsername}/repos";

    private readonly GitHubStubbedWebApplicationFactory gitHubStubbedFactory = new();

    [Fact]
    public async Task GetProjects_PinsConfiguredFeaturedRepositoriesAtTopAndIgnoresUnknownNames()
    {
        GivenGitHubRespondsWithRepositoryNamesNewestFirst("newest", "middle", "oldest");
        using var featuredFactory = gitHubStubbedFactory.WithWebHostBuilder(webHostBuilder =>
        {
            webHostBuilder.UseSetting("FeaturedProjects:RepositoryNames:0", "oldest");
            webHostBuilder.UseSetting("FeaturedProjects:RepositoryNames:1", "missing-repository");
        });
        using var httpClient = featuredFactory.CreateClient();

        var projectsDocument = await httpClient.GetFromJsonAsync<JsonElement>("/api/projects", TestContext.Current.CancellationToken);
        var projects = projectsDocument.EnumerateArray().ToArray();

        projects.Select(project => project.GetProperty("name").GetString()).ShouldBe(["oldest", "newest", "middle"]);
        projects.Select(project => project.GetProperty("isFeatured").GetBoolean()).ShouldBe([true, false, false]);
    }

    public async ValueTask DisposeAsync() => await gitHubStubbedFactory.DisposeAsync();

    private void GivenGitHubRespondsWithRepositoryNamesNewestFirst(params string[] repositoryNames)
    {
        var repositoryJsonObjects = repositoryNames.Select((repositoryName, index) => JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["name"] = repositoryName,
            ["description"] = null,
            ["language"] = "C#",
            ["topics"] = Array.Empty<string>(),
            ["stargazers_count"] = 0,
            ["html_url"] = $"https://github.com/octocat/{repositoryName}",
            ["homepage"] = null,
            ["pushed_at"] = new DateTimeOffset(2026, 11, 20 - index, 10, 0, 0, TimeSpan.Zero).ToString("O"),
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
