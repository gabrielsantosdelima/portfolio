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

        return endpoints;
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
