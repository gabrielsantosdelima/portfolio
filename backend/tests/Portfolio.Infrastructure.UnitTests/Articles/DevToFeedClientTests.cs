using System.Net;
using System.Text;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Portfolio.Domain.Articles;
using Portfolio.Infrastructure.Articles;
using Portfolio.Infrastructure.UnitTests.GitHub;

namespace Portfolio.Infrastructure.UnitTests.Articles;

public sealed class DevToFeedClientTests
{
    private const string FeedWithTwoArticles = """
        <rss><channel>
          <item><title>One</title><pubDate>Fri, 20 Nov 2026 10:00:00 +0000</pubDate><link>https://dev.to/me/one</link></item>
          <item><title>Two</title><pubDate>Thu, 19 Nov 2026 10:00:00 +0000</pubDate><link>https://dev.to/me/two</link></item>
        </channel></rss>
        """;

    [Fact]
    public async Task FetchArticlesAsync_RequestsFeedOfConfiguredUsername()
    {
        var stubHandler = new StubHttpMessageHandler(_ => CreateXmlResponse(FeedWithTwoArticles));

        var fetchResult = await CreateClient(stubHandler, maximumArticles: 10).FetchArticlesAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.Select(article => article.Title).ShouldBe(["One", "Two"]);
        stubHandler.ReceivedRequestUrls.ShouldHaveSingleItem().AbsolutePath.ShouldBe("/feed/some%20user");
    }

    [Fact]
    public async Task FetchArticlesAsync_KeepsOnlyTheConfiguredMaximumNumberOfArticles()
    {
        var stubHandler = new StubHttpMessageHandler(_ => CreateXmlResponse(FeedWithTwoArticles));

        var fetchResult = await CreateClient(stubHandler, maximumArticles: 1).FetchArticlesAsync(TestContext.Current.CancellationToken);

        fetchResult.Value.Select(article => article.Title).ShouldBe(["One"]);
    }

    [Theory]
    [InlineData(HttpStatusCode.InternalServerError)]
    [InlineData(HttpStatusCode.NotFound)]
    [InlineData(HttpStatusCode.TooManyRequests)]
    public async Task FetchArticlesAsync_WhenFeedRespondsWithFailure_ReturnsUnavailable(HttpStatusCode failureStatusCode)
    {
        var stubHandler = new StubHttpMessageHandler(_ => new HttpResponseMessage(failureStatusCode));

        var fetchResult = await CreateClient(stubHandler, maximumArticles: 10).FetchArticlesAsync(TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(ArticleErrors.ArticlesSourceUnavailable);
    }

    [Fact]
    public async Task FetchArticlesAsync_WhenBodyIsNotXml_ReturnsUnavailable()
    {
        var stubHandler = new StubHttpMessageHandler(_ => CreateXmlResponse("<html><body>blocked"));

        var fetchResult = await CreateClient(stubHandler, maximumArticles: 10).FetchArticlesAsync(TestContext.Current.CancellationToken);

        fetchResult.Error.ShouldBe(ArticleErrors.ArticlesSourceUnavailable);
    }

    private static HttpResponseMessage CreateXmlResponse(string xml) =>
        new(HttpStatusCode.OK) { Content = new StringContent(xml, Encoding.UTF8, "application/rss+xml") };

    private static DevToFeedClient CreateClient(StubHttpMessageHandler stubHandler, int maximumArticles) => new(
        new HttpClient(stubHandler) { BaseAddress = new Uri("https://dev.to.test/feed/") },
        Options.Create(new DevToOptions { Username = "some user", MaximumArticles = maximumArticles }),
        NullLogger<DevToFeedClient>.Instance);
}
