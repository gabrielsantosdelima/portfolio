using System.ComponentModel;
using Portfolio.Domain.Articles;

namespace Portfolio.Infrastructure.Articles;

[ImmutableObject(true)]
public sealed record ArticleFeedSnapshot(IReadOnlyList<Article> Articles, DateTimeOffset FetchedAt);
