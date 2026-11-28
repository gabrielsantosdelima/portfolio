using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.Http;
using Portfolio.Application.Common;
using Portfolio.Application.Experience;

namespace Portfolio.Api.Endpoints;

public static class ExperienceEndpoints
{
    public const string ExperienceRoutePrefix = "/api/experience";

    public static IEndpointRouteBuilder MapExperienceEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var experienceGroup = endpoints.MapGroup(ExperienceRoutePrefix).WithTags("Experience");

        experienceGroup.MapGet(string.Empty, ListExperienceTimelineAsync)
            .WithName("ListExperienceTimeline")
            .WithSummary("Lists work and education entries from the versioned data file, current and newest first.");

        return endpoints;
    }

    private static async Task<Results<Ok<IReadOnlyList<ExperienceEntryDto>>, ProblemHttpResult>> ListExperienceTimelineAsync(
        ListExperienceTimelineUseCase listExperienceTimelineUseCase,
        [FromQuery(Name = "lang")] string? contentLanguageCode,
        CancellationToken cancellationToken)
    {
        var listTimelineResult = await listExperienceTimelineUseCase.ExecuteAsync(cancellationToken, ContentLanguageParser.ParseOrEnglish(contentLanguageCode));

        return listTimelineResult.Match<Results<Ok<IReadOnlyList<ExperienceEntryDto>>, ProblemHttpResult>>(
            experienceEntries => TypedResults.Ok(experienceEntries),
            failureError => failureError.ToProblemHttpResult());
    }
}
