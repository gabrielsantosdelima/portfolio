using System.Xml;
using Portfolio.Infrastructure.Articles;

namespace Portfolio.Infrastructure.UnitTests.Articles;

public sealed class RssArticleParserTests
{
    [Fact]
    public void ParseArticles_ReadsTitleUrlDateSummaryAndTags()
    {
        var rssXml = BuildFeed("""
            <item>
              <title><![CDATA[Building a portfolio]]></title>
              <description><![CDATA[<p>A <strong>short</strong> intro &amp; more.</p>]]></description>
              <pubDate>Fri, 20 Nov 2026 10:30:00 +0000</pubDate>
              <link>https://dev.to/me/building-a-portfolio-1abc</link>
              <category>dotnet</category>
              <category>angular</category>
            </item>
            """);

        var article = RssArticleParser.ParseArticles(rssXml).ShouldHaveSingleItem();

        article.Title.ShouldBe("Building a portfolio");
        article.Url.ShouldBe(new Uri("https://dev.to/me/building-a-portfolio-1abc"));
        article.PublishedAt.ShouldBe(new DateTimeOffset(2026, 11, 20, 10, 30, 0, TimeSpan.Zero));
        article.Summary.ShouldBe("A short intro & more.");
        article.Tags.ShouldBe(["dotnet", "angular"]);
    }

    [Fact]
    public void ParseArticles_TruncatesLongSummaries()
    {
        var longDescription = new string('a', 500);
        var rssXml = BuildFeed($"""
            <item>
              <title>Long</title>
              <description>{longDescription}</description>
              <pubDate>Fri, 20 Nov 2026 10:30:00 +0000</pubDate>
              <link>https://dev.to/me/long</link>
            </item>
            """);

        var article = RssArticleParser.ParseArticles(rssXml).ShouldHaveSingleItem();

        article.Summary!.Length.ShouldBe(241);
        article.Summary.ShouldEndWith("…");
    }

    [Fact]
    public void ParseArticles_WithoutDescription_HasNoSummary()
    {
        var rssXml = BuildFeed("""
            <item>
              <title>No summary</title>
              <pubDate>Fri, 20 Nov 2026 10:30:00 +0000</pubDate>
              <link>https://dev.to/me/no-summary</link>
            </item>
            """);

        RssArticleParser.ParseArticles(rssXml).ShouldHaveSingleItem().Summary.ShouldBeNull();
    }

    [Theory]
    [InlineData("<item><pubDate>Fri, 20 Nov 2026 10:30:00 +0000</pubDate><link>https://dev.to/a</link></item>")]
    [InlineData("<item><title>T</title><link>https://dev.to/a</link></item>")]
    [InlineData("<item><title>T</title><pubDate>not a date</pubDate><link>https://dev.to/a</link></item>")]
    [InlineData("<item><title>T</title><pubDate>Fri, 20 Nov 2026 10:30:00 +0000</pubDate></item>")]
    [InlineData("<item><title>T</title><pubDate>Fri, 20 Nov 2026 10:30:00 +0000</pubDate><link>javascript:alert(1)</link></item>")]
    [InlineData("<item><title>T</title><pubDate>Fri, 20 Nov 2026 10:30:00 +0000</pubDate><link>/relative</link></item>")]
    public void ParseArticles_SkipsItemsMissingRequiredFieldsOrWithUnsafeLinks(string invalidItemXml)
    {
        RssArticleParser.ParseArticles(BuildFeed(invalidItemXml)).ShouldBeEmpty();
    }

    [Fact]
    public void ParseArticles_KeepsValidItemsAroundInvalidOnes()
    {
        var rssXml = BuildFeed("""
            <item><title>Broken</title></item>
            <item><title>Good</title><pubDate>Fri, 20 Nov 2026 10:30:00 +0000</pubDate><link>https://dev.to/a</link></item>
            """);

        RssArticleParser.ParseArticles(rssXml).Select(article => article.Title).ShouldBe(["Good"]);
    }

    [Fact]
    public void ParseArticles_WithEmptyChannel_ReturnsEmptyList()
    {
        RssArticleParser.ParseArticles(BuildFeed(string.Empty)).ShouldBeEmpty();
    }

    [Fact]
    public void ParseArticles_WithMalformedXml_ThrowsXmlException()
    {
        Should.Throw<XmlException>(() => RssArticleParser.ParseArticles("<rss><channel>"));
    }

    [Fact]
    public void ParseArticles_RejectsDocumentTypeDeclarations()
    {
        const string xxePayload = """
            <?xml version="1.0"?>
            <!DOCTYPE rss [<!ENTITY secret SYSTEM "file:///etc/passwd">]>
            <rss><channel><item><title>&secret;</title></item></channel></rss>
            """;

        Should.Throw<XmlException>(() => RssArticleParser.ParseArticles(xxePayload));
    }

    private static string BuildFeed(string itemsXml) =>
        $"""<?xml version="1.0" encoding="UTF-8"?><rss version="2.0"><channel><title>Feed</title>{itemsXml}</channel></rss>""";
}
