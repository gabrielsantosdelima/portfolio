using Microsoft.AspNetCore.Http.HttpResults;
using Portfolio.Api.Http;
using Portfolio.Application.About;

namespace Portfolio.Api.Endpoints;

public static class AboutEndpoints
{
    public const string AboutRoutePrefix = "/api/about";

    public static IEndpointRouteBuilder MapAboutEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var aboutGroup = endpoints.MapGroup(AboutRoutePrefix).WithTags("About");

        aboutGroup.MapGet(string.Empty, GetAboutProfileAsync)
            .WithName("GetAboutProfile")
            .WithSummary("Returns the short bio and photo reference from the versioned data file.");

        return endpoints;
    }

    private static async Task<Results<Ok<AboutProfileDto>, ProblemHttpResult>> GetAboutProfileAsync(
        GetAboutProfileUseCase getAboutProfileUseCase,
        CancellationToken cancellationToken)
    {
        var getProfileResult = await getAboutProfileUseCase.ExecuteAsync(cancellationToken);

        return getProfileResult.Match<Results<Ok<AboutProfileDto>, ProblemHttpResult>>(
            aboutProfile => TypedResults.Ok(aboutProfile),
            failureError => failureError.ToProblemHttpResult());
    }
}
