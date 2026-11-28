using Microsoft.AspNetCore.Http.HttpResults;
using Portfolio.Api.Http;
using Portfolio.Application.Projects;

namespace Portfolio.Api.Endpoints;

public static class ProjectEndpoints
{
    public const string ProjectsRoutePrefix = "/api/projects";

    public static IEndpointRouteBuilder MapProjectEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var projectsGroup = endpoints.MapGroup(ProjectsRoutePrefix).WithTags("Projects");

        projectsGroup.MapGet(string.Empty, ListPortfolioProjectsAsync)
            .WithName("ListPortfolioProjects")
            .WithSummary("Lists public, non-fork, non-archived GitHub repositories ordered by last push date, newest first, with configured featured repositories pinned at the top.");

        projectsGroup.MapGet("{repositoryName}/readme", GetProjectReadmeAsync)
            .WithName("GetProjectReadme")
            .WithSummary("Returns a portfolio project with its README rendered as sanitized HTML.");

        return endpoints;
    }

    private static async Task<Results<Ok<ProjectReadmeDto>, ProblemHttpResult>> GetProjectReadmeAsync(
        string repositoryName,
        GetProjectReadmeUseCase getProjectReadmeUseCase,
        CancellationToken cancellationToken)
    {
        var getReadmeResult = await getProjectReadmeUseCase.ExecuteAsync(repositoryName, cancellationToken);

        return getReadmeResult.Match<Results<Ok<ProjectReadmeDto>, ProblemHttpResult>>(
            projectReadme => TypedResults.Ok(projectReadme),
            failureError => failureError.ToProblemHttpResult());
    }

    private static async Task<Results<Ok<IReadOnlyList<ProjectDto>>, ProblemHttpResult>> ListPortfolioProjectsAsync(
        ListPortfolioProjectsWithFeaturedFirstUseCase listPortfolioProjectsUseCase,
        CancellationToken cancellationToken)
    {
        var listProjectsResult = await listPortfolioProjectsUseCase.ExecuteAsync(cancellationToken);

        return listProjectsResult.Match<Results<Ok<IReadOnlyList<ProjectDto>>, ProblemHttpResult>>(
            portfolioProjects => TypedResults.Ok(portfolioProjects),
            failureError => failureError.ToProblemHttpResult());
    }
}
