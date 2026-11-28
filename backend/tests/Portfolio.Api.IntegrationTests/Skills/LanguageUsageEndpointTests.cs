using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.IntegrationTests.Projects;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Portfolio.Api.IntegrationTests.Skills;

public sealed class LanguageUsageEndpointTests : IAsyncDisposable
{
    private const string LanguageUsagePath = "/api/skills/languages";
    private const string GitHubRepositoriesPath = $"/users/{GitHubStubbedWebApplicationFactory.StubGitHubUsername}/repos";

    private readonly GitHubStubbedWebApplicationFactory gitHubStubbedFactory = new();

    [Fact]
    public async Task GetLanguageUsage_AggregatesLanguagesAcrossRepositoriesAsPercentages()
    {
        GivenGitHubListsRepositories("api", "site");
        GivenGitHubReportsLanguages("api", "{\"C#\": 600, \"HTML\": 100}");
        GivenGitHubReportsLanguages("site", "{\"C#\": 100, \"TypeScript\": 200}");

        using var usageResponse = await RequestLanguageUsageAsync();
        var usage = (await usageResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken))
            .EnumerateArray()
            .Select(entry => (entry.GetProperty("language").GetString(), entry.GetProperty("percentage").GetDecimal()))
            .ToArray();

        usageResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        usage.ShouldBe([("C#", 70.0m), ("TypeScript", 20.0m), ("HTML", 10.0m)]);
    }

    [Fact]
    public async Task GetLanguageUsage_WithinCacheDuration_DoesNotCallGitHubAgain()
    {
        GivenGitHubListsRepositories("api");
        GivenGitHubReportsLanguages("api", "{\"C#\": 100}");
        using var firstResponse = await RequestLanguageUsageAsync();
        var requestCountAfterFirstResponse = gitHubStubbedFactory.GitHubApiStub.LogEntries.Count();

        using var secondResponse = await RequestLanguageUsageAsync();

        secondResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        gitHubStubbedFactory.GitHubApiStub.LogEntries.Count().ShouldBe(requestCountAfterFirstResponse);
    }

    [Fact]
    public async Task GetLanguageUsage_WhenGitHubFailsAndNothingIsCached_ReturnsServiceUnavailableProblemDetails()
    {
        gitHubStubbedFactory.GitHubApiStub
            .Given(Request.Create().WithPath(GitHubRepositoriesPath).UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.InternalServerError));

        using var usageResponse = await RequestLanguageUsageAsync();
        var problemDetails = await usageResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        usageResponse.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        problemDetails!.Extensions["errorCode"]!.ToString().ShouldBe("Skills.LanguageUsageUnavailable");
    }

    public async ValueTask DisposeAsync() => await gitHubStubbedFactory.DisposeAsync();

    private async Task<HttpResponseMessage> RequestLanguageUsageAsync()
    {
        using var httpClient = gitHubStubbedFactory.CreateClient();

        return await httpClient.GetAsync(LanguageUsagePath, TestContext.Current.CancellationToken);
    }

    private void GivenGitHubReportsLanguages(string repositoryName, string languagesJson) =>
        gitHubStubbedFactory.GitHubApiStub
            .Given(Request.Create()
                .WithPath($"/repos/{GitHubStubbedWebApplicationFactory.StubGitHubUsername}/{repositoryName}/languages")
                .UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/json")
                .WithBody(languagesJson));

    private void GivenGitHubListsRepositories(params string[] repositoryNames)
    {
        var repositoryJsonObjects = repositoryNames.Select(repositoryName => JsonSerializer.Serialize(new Dictionary<string, object?>
        {
            ["name"] = repositoryName,
            ["description"] = null,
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
