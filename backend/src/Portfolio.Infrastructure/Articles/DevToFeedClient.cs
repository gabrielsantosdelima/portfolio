using System.Xml;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Polly;
using Portfolio.Application.Common;
using Portfolio.Domain.Articles;

namespace Portfolio.Infrastructure.Articles;

public sealed partial class DevToFeedClient(
    HttpClient httpClient,
    IOptions<DevToOptions> devToOptions,
    ILogger<DevToFeedClient> logger) : IDevToFeedClient
{
    public const string HttpClientName = "DevToFeed";

    public async Task<Result<IReadOnlyList<Article>>> FetchArticlesAsync(CancellationToken cancellationToken)
    {
        try
        {
            var feedXml = await httpClient.GetStringAsync(BuildFeedRelativeUrl(), cancellationToken);
            var articles = RssArticleParser.ParseArticles(feedXml);

            return Result<IReadOnlyList<Article>>.Success([.. articles.Take(devToOptions.Value.MaximumArticles)]);
        }
        catch (Exception exception) when (IsFeedUnavailabilityException(exception, cancellationToken))
        {
            LogFeedUnavailable(logger, devToOptions.Value.Username, exception);

            return Result<IReadOnlyList<Article>>.Failure(ArticleErrors.ArticlesSourceUnavailable);
        }
    }

    private string BuildFeedRelativeUrl() => Uri.EscapeDataString(devToOptions.Value.Username);

    private static bool IsFeedUnavailabilityException(Exception exception, CancellationToken cancellationToken) => exception switch
    {
        HttpRequestException => true,
        XmlException => true,
        ExecutionRejectedException => true,
        OperationCanceledException => !cancellationToken.IsCancellationRequested,
        _ => false,
    };

    [LoggerMessage(Level = LogLevel.Warning, Message = "The dev.to feed for user {DevToUsername} could not be fetched")]
    private static partial void LogFeedUnavailable(ILogger logger, string devToUsername, Exception exception);
}
