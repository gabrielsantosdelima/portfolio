using Portfolio.Application.Common;
using Portfolio.Domain.Articles;

namespace Portfolio.Infrastructure.Articles;

public interface IDevToFeedClient
{
    Task<Result<IReadOnlyList<Article>>> FetchArticlesAsync(CancellationToken cancellationToken);
}
