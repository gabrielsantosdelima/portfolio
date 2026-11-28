using Portfolio.Application.Common;
using Portfolio.Domain.Articles;

namespace Portfolio.Application.Articles;

public sealed class ListLatestArticlesUseCase(IArticleFeedProvider articleFeedProvider)
{
    public async Task<Result<IReadOnlyList<ArticleDto>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var fetchArticlesResult = await articleFeedProvider.FetchArticlesAsync(cancellationToken);

        return fetchArticlesResult.Map(OrderNewestFirst);
    }

    private static IReadOnlyList<ArticleDto> OrderNewestFirst(IReadOnlyList<Article> articles) =>
    [
        .. articles
            .OrderByDescending(article => article.PublishedAt)
            .Select(ArticleDto.FromArticle),
    ];
}
