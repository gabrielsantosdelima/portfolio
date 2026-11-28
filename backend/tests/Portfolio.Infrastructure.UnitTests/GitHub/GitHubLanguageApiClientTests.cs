using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Portfolio.Domain.Skills;
using Portfolio.Infrastructure.GitHub;

namespace Portfolio.Infrastructure.UnitTests.GitHub;

public sealed class GitHubLanguageApiClientTests
{
    [Fact]
    public async Task FetchRepositoryLanguageBytesAsync_ParsesLanguagesPayloadFromConfiguredUsersRepository()
    {
        var stubHandler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("{\"C#\": 1200, \"HTML\": 30}", Encoding.UTF8, "application/json"),
        });

        var fetchResult = await CreateClient(stubHandler).FetchRepositoryLanguageBytesAsync("my repo", TestContext.Current.CancellationToken);

        fetchResult.Value["C#"].ShouldBe(1200);
        fetchResult.Value["HTML"].ShouldBe(30);
        stubHandler.ReceivedRequestUrls.ShouldHaveSingleItem().AbsolutePath.ShouldBe("/repos/octocat/my%20repo/languages");
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.Forbidden)]
    public async Task FetchRepositoryLanguageBytesAsync_WhenGitHubRespondsWithFailure_ReturnsUnavailable(HttpStatusCode failureStatusCode)
    {
        var stubHandler = new StubHttpMessageHandler(_ => new HttpResponseMessage(failureStatusCode));

        var fetchResult = await CreateClient(stubHandler).FetchRepositoryLanguageBytesAsync("api", TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(SkillErrors.LanguageUsageUnavailable);
    }

    [Fact]
    public async Task FetchRepositoryLanguageBytesAsync_WhenPayloadIsNotJson_ReturnsUnavailable()
    {
        var stubHandler = new StubHttpMessageHandler(_ => new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent("not json", Encoding.UTF8, "application/json"),
        });

        var fetchResult = await CreateClient(stubHandler).FetchRepositoryLanguageBytesAsync("api", TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(SkillErrors.LanguageUsageUnavailable);
    }

    private static GitHubLanguageApiClient CreateClient(StubHttpMessageHandler stubHandler) => new(
        new HttpClient(stubHandler) { BaseAddress = new Uri("https://api.github.test/") },
        Options.Create(new GitHubOptions { Username = "octocat" }),
        NullLogger<GitHubLanguageApiClient>.Instance);
}
