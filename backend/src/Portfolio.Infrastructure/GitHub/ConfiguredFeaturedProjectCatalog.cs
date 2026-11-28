using Microsoft.Extensions.Options;
using Portfolio.Application.Projects;

namespace Portfolio.Infrastructure.GitHub;

public sealed class ConfiguredFeaturedProjectCatalog(IOptions<FeaturedProjectsOptions> featuredProjectsOptions)
    : IFeaturedProjectCatalog
{
    public IReadOnlyList<string> ListFeaturedRepositoryNamesInPinOrder() =>
    [
        .. featuredProjectsOptions.Value.RepositoryNames
            .Where(repositoryName => !string.IsNullOrWhiteSpace(repositoryName))
            .Select(repositoryName => repositoryName.Trim()),
    ];
}
