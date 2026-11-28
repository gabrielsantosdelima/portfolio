using Portfolio.Domain.Articles;

namespace Portfolio.Application.Articles;

public sealed record ArticleDto(
    string Title,
    Uri Url,
    DateTimeOffset PublishedAt,
    string? Summary,
    IReadOnlyList<string> Tags)
{
    public static ArticleDto FromArticle(Article article) => new(
        article.Title,
        article.Url,
        article.PublishedAt,
        article.Summary,
        article.Tags);
}
