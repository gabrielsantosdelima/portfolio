using Portfolio.Domain.Projects;

namespace Portfolio.Application.Projects;

public sealed record ProjectDto(
    string Name,
    string? Description,
    string? PrimaryLanguage,
    IReadOnlyList<string> Topics,
    int StarCount,
    DateTimeOffset LastPushedAt,
    Uri RepositoryUrl,
    Uri? HomepageUrl)
{
    public bool IsFeatured { get; init; }

    public static ProjectDto FromGitHubRepository(GitHubRepository gitHubRepository) => new(
        gitHubRepository.Name,
        gitHubRepository.Description,
        gitHubRepository.PrimaryLanguage,
        gitHubRepository.Topics,
        gitHubRepository.StarCount,
        gitHubRepository.LastPushedAt,
        gitHubRepository.RepositoryUrl,
        gitHubRepository.HomepageUrl);
}
