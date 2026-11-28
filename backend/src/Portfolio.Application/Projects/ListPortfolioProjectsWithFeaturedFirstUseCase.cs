using Portfolio.Application.Common;

namespace Portfolio.Application.Projects;

public sealed class ListPortfolioProjectsWithFeaturedFirstUseCase(
    ListPortfolioProjectsUseCase listPortfolioProjectsUseCase,
    IFeaturedProjectCatalog featuredProjectCatalog)
{
    public async Task<Result<IReadOnlyList<ProjectDto>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var listProjectsResult = await listPortfolioProjectsUseCase.ExecuteAsync(cancellationToken);

        return listProjectsResult.Map(PinFeaturedProjectsAtTop);
    }

    private IReadOnlyList<ProjectDto> PinFeaturedProjectsAtTop(IReadOnlyList<ProjectDto> projectsOrderedByLastPush)
    {
        var featuredProjects = SelectFeaturedProjectsInPinOrder(projectsOrderedByLastPush);
        var featuredProjectNames = featuredProjects
            .Select(featuredProject => featuredProject.Name)
            .ToHashSet(StringComparer.OrdinalIgnoreCase);

        var remainingProjects = projectsOrderedByLastPush
            .Where(project => !featuredProjectNames.Contains(project.Name));

        return [.. featuredProjects, .. remainingProjects];
    }

    private List<ProjectDto> SelectFeaturedProjectsInPinOrder(IReadOnlyList<ProjectDto> projects)
    {
        var featuredProjects = new List<ProjectDto>();

        foreach (var featuredRepositoryName in featuredProjectCatalog.ListFeaturedRepositoryNamesInPinOrder())
        {
            var matchingProject = projects.FirstOrDefault(project =>
                string.Equals(project.Name, featuredRepositoryName, StringComparison.OrdinalIgnoreCase));

            var isAlreadyPinned = matchingProject is not null
                && featuredProjects.Any(pinnedProject => pinnedProject.Name == matchingProject.Name);

            if (matchingProject is not null && !isAlreadyPinned)
            {
                featuredProjects.Add(matchingProject with { IsFeatured = true });
            }
        }

        return featuredProjects;
    }
}
