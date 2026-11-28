using Portfolio.Application.Articles;
using Portfolio.Application.Common;
using Portfolio.Domain.Articles;

namespace Portfolio.Application.UnitTests.Articles;

public sealed class ListLatestArticlesUseCaseTests
{
    private readonly IArticleFeedProvider articleFeedProvider = Substitute.For<IArticleFeedProvider>();

    [Fact]
    public async Task ExecuteAsync_OrdersArticlesNewestFirst()
    {
        GivenArticles(
            CreateArticle("oldest", new DateTimeOffset(2026, 1, 1, 0, 0, 0, TimeSpan.Zero)),
            CreateArticle("newest", new DateTimeOffset(2026, 11, 1, 0, 0, 0, TimeSpan.Zero)),
            CreateArticle("middle", new DateTimeOffset(2026, 6, 1, 0, 0, 0, TimeSpan.Zero)));

        var listArticlesResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listArticlesResult.Value.Select(article => article.Title).ShouldBe(["newest", "middle", "oldest"]);
    }

    [Fact]
    public async Task ExecuteAsync_MapsEveryArticleField()
    {
        var publishedAt = new DateTimeOffset(2026, 11, 1, 10, 0, 0, TimeSpan.Zero);
        GivenArticles(new Article("Title", new Uri("https://dev.to/me/title"), publishedAt, "Summary", ["dotnet", "angular"]));

        var listArticlesResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        var article = listArticlesResult.Value.ShouldHaveSingleItem();
        article.Title.ShouldBe("Title");
        article.Url.ShouldBe(new Uri("https://dev.to/me/title"));
        article.PublishedAt.ShouldBe(publishedAt);
        article.Summary.ShouldBe("Summary");
        article.Tags.ShouldBe(["dotnet", "angular"]);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProviderFails_ReturnsSameFailure()
    {
        articleFeedProvider.FetchArticlesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<Article>>.Failure(ArticleErrors.ArticlesSourceUnavailable));

        var listArticlesResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        listArticlesResult.Error.ShouldBe(ArticleErrors.ArticlesSourceUnavailable);
    }

    private ListLatestArticlesUseCase CreateUseCase() => new(articleFeedProvider);

    private void GivenArticles(params Article[] articles) =>
        articleFeedProvider.FetchArticlesAsync(Arg.Any<CancellationToken>())
            .Returns(Result<IReadOnlyList<Article>>.Success(articles));

    private static Article CreateArticle(string title, DateTimeOffset publishedAt) =>
        new(title, new Uri($"https://dev.to/me/{title}"), publishedAt, null, []);
}
