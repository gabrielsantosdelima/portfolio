using Microsoft.AspNetCore.Http.HttpResults;
using Portfolio.Api.Http;
using Portfolio.Application.Articles;

namespace Portfolio.Api.Endpoints;

public static class ArticleEndpoints
{
    public const string ArticlesRoutePrefix = "/api/articles";

    public static IEndpointRouteBuilder MapArticleEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var articlesGroup = endpoints.MapGroup(ArticlesRoutePrefix).WithTags("Articles");

        articlesGroup.MapGet(string.Empty, ListLatestArticlesAsync)
            .WithName("ListLatestArticles")
            .WithSummary("Lists the latest articles from the configured dev.to RSS feed, newest first.");

        return endpoints;
    }

    private static async Task<Results<Ok<IReadOnlyList<ArticleDto>>, ProblemHttpResult>> ListLatestArticlesAsync(
        ListLatestArticlesUseCase listLatestArticlesUseCase,
        CancellationToken cancellationToken)
    {
        var listArticlesResult = await listLatestArticlesUseCase.ExecuteAsync(cancellationToken);

        return listArticlesResult.Match<Results<Ok<IReadOnlyList<ArticleDto>>, ProblemHttpResult>>(
            articles => TypedResults.Ok(articles),
            failureError => failureError.ToProblemHttpResult());
    }
}
