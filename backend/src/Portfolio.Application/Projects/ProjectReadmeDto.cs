namespace Portfolio.Application.Projects;

public sealed record ProjectReadmeDto(
    string Name,
    string? Description,
    Uri RepositoryUrl,
    Uri? HomepageUrl,
    string ReadmeHtml);
