using Portfolio.Application.Common;
using Portfolio.Domain.Articles;

namespace Portfolio.Application.Articles;

public interface IArticleFeedProvider
{
    Task<Result<IReadOnlyList<Article>>> FetchArticlesAsync(CancellationToken cancellationToken);
}
