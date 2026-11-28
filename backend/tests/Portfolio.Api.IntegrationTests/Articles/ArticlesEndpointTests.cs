using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;

namespace Portfolio.Api.IntegrationTests.Articles;

public sealed class ArticlesEndpointTests : IAsyncDisposable
{
    private const string ArticlesEndpointPath = "/api/articles";
    private const string DevToFeedPath = $"/feed/{DevToStubbedWebApplicationFactory.StubDevToUsername}";

    private readonly DevToStubbedWebApplicationFactory devToStubbedFactory = new();

    [Fact]
    public async Task GetArticles_ParsesRssFeedIntoArticlesNewestFirstLimitedToConfiguredMaximum()
    {
        GivenFeedRespondsWith(BuildFeed(
            BuildItem("Oldest", "Mon, 02 Nov 2026 10:00:00 +0000"),
            BuildItem("Newest", "Fri, 20 Nov 2026 10:00:00 +0000", "<p>Intro text</p>", "dotnet", "angular"),
            BuildItem("Dropped by limit", "Sun, 01 Nov 2026 10:00:00 +0000")));

        using var articlesResponse = await RequestArticlesAsync();
        var articles = (await articlesResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken))
            .EnumerateArray().ToArray();

        articlesResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        articles.Select(article => article.GetProperty("title").GetString()).ShouldBe(["Newest", "Oldest"]);
        var newestArticle = articles[0];
        newestArticle.GetProperty("url").GetString().ShouldBe("https://dev.to/octocat/newest");
        newestArticle.GetProperty("publishedAt").GetDateTimeOffset().ShouldBe(new DateTimeOffset(2026, 11, 20, 10, 0, 0, TimeSpan.Zero));
        newestArticle.GetProperty("summary").GetString().ShouldBe("Intro text");
        newestArticle.GetProperty("tags").EnumerateArray().Select(tag => tag.GetString()).ShouldBe(["dotnet", "angular"]);
    }

    [Fact]
    public async Task GetArticles_WithEmptyFeed_ReturnsEmptyList()
    {
        GivenFeedRespondsWith(BuildFeed());

        using var articlesResponse = await RequestArticlesAsync();
        var articles = await articlesResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);

        articlesResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        articles.GetArrayLength().ShouldBe(0);
    }

    [Fact]
    public async Task GetArticles_WithinCacheDuration_DoesNotCallFeedAgain()
    {
        GivenFeedRespondsWith(BuildFeed(BuildItem("Cached", "Fri, 20 Nov 2026 10:00:00 +0000")));
        using var firstResponse = await RequestArticlesAsync();
        devToStubbedFactory.FakeTimeProvider.Advance(DevToStubbedWebApplicationFactory.ConfiguredCacheDuration - TimeSpan.FromSeconds(1));

        using var secondResponse = await RequestArticlesAsync();

        secondResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        devToStubbedFactory.DevToFeedStub.LogEntries.Count().ShouldBe(1);
    }

    [Fact]
    public async Task GetArticles_WhenFeedFailsAfterCacheExpiry_ServesLastCachedArticles()
    {
        GivenFeedRespondsWith(BuildFeed(BuildItem("Cached", "Fri, 20 Nov 2026 10:00:00 +0000")));
        using var warmUpResponse = await RequestArticlesAsync();
        devToStubbedFactory.DevToFeedStub.Reset();
        devToStubbedFactory.DevToFeedStub
            .Given(Request.Create().WithPath(DevToFeedPath).UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.InternalServerError));
        devToStubbedFactory.FakeTimeProvider.Advance(DevToStubbedWebApplicationFactory.ConfiguredCacheDuration + TimeSpan.FromMinutes(1));

        using var articlesResponse = await RequestArticlesAsync();
        var articles = await articlesResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);

        articlesResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        articles[0].GetProperty("title").GetString().ShouldBe("Cached");
    }

    [Fact]
    public async Task GetArticles_WhenFeedFailsAndNothingIsCached_ReturnsServiceUnavailableProblemDetails()
    {
        devToStubbedFactory.DevToFeedStub
            .Given(Request.Create().WithPath(DevToFeedPath).UsingGet())
            .RespondWith(Response.Create().WithStatusCode(HttpStatusCode.InternalServerError));

        using var articlesResponse = await RequestArticlesAsync();
        var problemDetails = await articlesResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        articlesResponse.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        problemDetails!.Extensions["errorCode"]!.ToString().ShouldBe("Articles.SourceUnavailable");
    }

    [Fact]
    public async Task GetArticles_WhenFeedIsNotXml_ReturnsServiceUnavailable()
    {
        GivenFeedRespondsWith("<html>blocked by a proxy");

        using var articlesResponse = await RequestArticlesAsync();

        articlesResponse.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
    }

    public async ValueTask DisposeAsync() => await devToStubbedFactory.DisposeAsync();

    private async Task<HttpResponseMessage> RequestArticlesAsync()
    {
        using var httpClient = devToStubbedFactory.CreateClient();

        return await httpClient.GetAsync(ArticlesEndpointPath, TestContext.Current.CancellationToken);
    }

    private void GivenFeedRespondsWith(string feedXml)
    {
        devToStubbedFactory.DevToFeedStub.Reset();
        devToStubbedFactory.DevToFeedStub
            .Given(Request.Create().WithPath(DevToFeedPath).UsingGet())
            .RespondWith(Response.Create()
                .WithStatusCode(HttpStatusCode.OK)
                .WithHeader("Content-Type", "application/rss+xml; charset=utf-8")
                .WithBody(feedXml));
    }

    private static string BuildFeed(params string[] itemXmls) =>
        $"""<?xml version="1.0" encoding="UTF-8"?><rss version="2.0"><channel><title>octocat</title>{string.Concat(itemXmls)}</channel></rss>""";

    private static string BuildItem(string title, string pubDate, string descriptionHtml = "", params string[] tags) =>
        $"""
        <item>
          <title><![CDATA[{title}]]></title>
          <description><![CDATA[{descriptionHtml}]]></description>
          <pubDate>{pubDate}</pubDate>
          <link>https://dev.to/octocat/{title.ToLowerInvariant().Replace(' ', '-')}</link>
          {string.Concat(tags.Select(tag => $"<category>{tag}</category>"))}
        </item>
        """;
}
