using System.Globalization;
using System.Net;
using System.Text.RegularExpressions;
using System.Xml;
using System.Xml.Linq;
using Portfolio.Domain.Articles;

namespace Portfolio.Infrastructure.Articles;

public static partial class RssArticleParser
{
    private const int MaximumSummaryLength = 240;

    public static IReadOnlyList<Article> ParseArticles(string rssXml)
    {
        var rssDocument = LoadDocumentWithoutDtdProcessing(rssXml);

        IReadOnlyList<Article> articles =
        [
            .. rssDocument.Descendants("item")
                .Select(TryParseArticle)
                .OfType<Article>(),
        ];

        return articles;
    }

    private static XDocument LoadDocumentWithoutDtdProcessing(string rssXml)
    {
        var readerSettings = new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit, XmlResolver = null };
        using var stringReader = new StringReader(rssXml);
        using var xmlReader = XmlReader.Create(stringReader, readerSettings);

        return XDocument.Load(xmlReader);
    }

    private static Article? TryParseArticle(XElement itemElement)
    {
        var title = itemElement.Element("title")?.Value.Trim();
        var isWebUrl = Uri.TryCreate(itemElement.Element("link")?.Value.Trim(), UriKind.Absolute, out var articleUrl)
            && (articleUrl.Scheme == Uri.UriSchemeHttps || articleUrl.Scheme == Uri.UriSchemeHttp);
        var hasPublishDate = DateTimeOffset.TryParse(
            itemElement.Element("pubDate")?.Value.Trim(),
            CultureInfo.InvariantCulture,
            DateTimeStyles.AssumeUniversal,
            out var publishedAt);

        if (string.IsNullOrWhiteSpace(title) || !isWebUrl || !hasPublishDate)
        {
            return null;
        }

        var tags = itemElement.Elements("category")
            .Select(categoryElement => categoryElement.Value.Trim())
            .Where(tag => tag.Length > 0)
            .ToArray();

        return new Article(title, articleUrl!, publishedAt, BuildSummary(itemElement.Element("description")?.Value), tags);
    }

    private static string? BuildSummary(string? descriptionHtml)
    {
        if (string.IsNullOrWhiteSpace(descriptionHtml))
        {
            return null;
        }

        var plainText = WebUtility.HtmlDecode(HtmlTagPattern().Replace(descriptionHtml, " "));
        var collapsedText = WhitespacePattern().Replace(plainText, " ").Trim();

        if (collapsedText.Length == 0)
        {
            return null;
        }

        return collapsedText.Length <= MaximumSummaryLength
            ? collapsedText
            : collapsedText[..MaximumSummaryLength].TrimEnd() + "…";
    }

    [GeneratedRegex("<[^>]*>")]
    private static partial Regex HtmlTagPattern();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespacePattern();
}
