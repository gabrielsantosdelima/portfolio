using Portfolio.Domain.Errors;

namespace Portfolio.Domain.Articles;

public static class ArticleErrors
{
    public static readonly Error ArticlesSourceUnavailable = new(
        "Articles.SourceUnavailable",
        "The articles feed is temporarily unavailable. Please try again later.",
        ErrorCategory.Unavailable);
}
