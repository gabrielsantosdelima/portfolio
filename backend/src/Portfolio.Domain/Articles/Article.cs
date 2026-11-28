namespace Portfolio.Domain.Articles;

public sealed record Article(
    string Title,
    Uri Url,
    DateTimeOffset PublishedAt,
    string? Summary,
    IReadOnlyList<string> Tags);
