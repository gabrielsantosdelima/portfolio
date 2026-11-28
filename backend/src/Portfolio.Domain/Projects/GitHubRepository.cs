namespace Portfolio.Domain.Projects;

public sealed record GitHubRepository(
    string Name,
    string? Description,
    string? PrimaryLanguage,
    IReadOnlyList<string> Topics,
    int StarCount,
    Uri RepositoryUrl,
    Uri? HomepageUrl,
    DateTimeOffset LastPushedAt,
    bool IsFork,
    bool IsArchived)
{
    public bool IsEligibleForPortfolio => !IsFork && !IsArchived;
}
