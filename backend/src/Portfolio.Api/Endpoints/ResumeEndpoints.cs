using Microsoft.AspNetCore.Http.HttpResults;
using Portfolio.Api.Http;
using Portfolio.Application.Resume;

namespace Portfolio.Api.Endpoints;

public static class ResumeEndpoints
{
    public const string ResumeRoutePrefix = "/api/resume";

    public static IEndpointRouteBuilder MapResumeEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var resumeGroup = endpoints.MapGroup(ResumeRoutePrefix).WithTags("Resume");

        resumeGroup.MapGet(string.Empty, DownloadCurrentResumeAsync)
            .WithName("DownloadCurrentResume")
            .WithSummary("Downloads the current resume PDF as an attachment.");

        resumeGroup.MapGet("employer-skills", ListEmployerSkillsAsync)
            .WithName("ListEmployerSkills")
            .WithSummary("Lists the configured skills the resume mentions under each employer.");

        resumeGroup.MapGet("highlights", ListResumeHighlightsAsync)
            .WithName("ListResumeHighlights")
            .WithSummary("Lists the measurable results found in the current resume PDF.");

        return endpoints;
    }

    private static async Task<Results<Ok<IReadOnlyList<EmployerSkillsDto>>, ProblemHttpResult>> ListEmployerSkillsAsync(
        ListEmployerSkillsUseCase listEmployerSkillsUseCase,
        CancellationToken cancellationToken)
    {
        var listEmployerSkillsResult = await listEmployerSkillsUseCase.ExecuteAsync(cancellationToken);

        return listEmployerSkillsResult.Match<Results<Ok<IReadOnlyList<EmployerSkillsDto>>, ProblemHttpResult>>(
            employerSkills => TypedResults.Ok(employerSkills),
            failureError => failureError.ToProblemHttpResult());
    }

    private static async Task<Results<Ok<ResumeHighlightsDto>, ProblemHttpResult>> ListResumeHighlightsAsync(
        ListResumeHighlightsUseCase listResumeHighlightsUseCase,
        CancellationToken cancellationToken)
    {
        var listHighlightsResult = await listResumeHighlightsUseCase.ExecuteAsync(cancellationToken);

        return listHighlightsResult.Match<Results<Ok<ResumeHighlightsDto>, ProblemHttpResult>>(
            resumeHighlights => TypedResults.Ok(resumeHighlights),
            failureError => failureError.ToProblemHttpResult());
    }

    private static async Task<Results<FileStreamHttpResult, ProblemHttpResult>> DownloadCurrentResumeAsync(
        DownloadCurrentResumeUseCase downloadCurrentResumeUseCase,
        CancellationToken cancellationToken)
    {
        var downloadResumeResult = await downloadCurrentResumeUseCase.ExecuteAsync(cancellationToken);

        return downloadResumeResult.Match<Results<FileStreamHttpResult, ProblemHttpResult>>(
            resumeDownload => TypedResults.File(
                resumeDownload.Content,
                resumeDownload.ContentType,
                resumeDownload.FileName),
            failureError => failureError.ToProblemHttpResult());
    }
}
