using System.ComponentModel;

namespace Portfolio.Infrastructure.GitHub;

[ImmutableObject(true)]
public sealed record GitHubReadmeSnapshot(string Markdown, DateTimeOffset FetchedAt);
