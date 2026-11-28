namespace Portfolio.Infrastructure.GitHub;

public sealed class FeaturedProjectsOptions
{
    public const string ConfigurationSectionName = "FeaturedProjects";

    public List<string> RepositoryNames { get; init; } = [];
}
