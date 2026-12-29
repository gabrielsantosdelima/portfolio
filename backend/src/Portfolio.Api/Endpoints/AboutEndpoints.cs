using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.Http;
using Portfolio.Application.Common;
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
            .WithSummary("Returns the short bio and photo reference from the versioned data file; lang=pt selects the Portuguese file when present.");

        aboutGroup.MapGet("photo", GetProfilePhotoAsync)
            .WithName("GetProfilePhoto")
            .WithSummary("Returns the uploaded profile photo, when there is one.");

        return endpoints;
    }

    private static async Task<Results<FileStreamHttpResult, ProblemHttpResult>> GetProfilePhotoAsync(
        GetProfilePhotoUseCase getProfilePhotoUseCase,
        CancellationToken cancellationToken)
    {
        var getPhotoResult = await getProfilePhotoUseCase.ExecuteAsync(cancellationToken);

        return getPhotoResult.Match<Results<FileStreamHttpResult, ProblemHttpResult>>(
            photo => TypedResults.File(photo.Content, photo.ContentType, lastModified: photo.ModifiedAt),
            failureError => failureError.ToProblemHttpResult());
    }

    private static async Task<Results<Ok<AboutProfileDto>, ProblemHttpResult>> GetAboutProfileAsync(
        GetAboutProfileUseCase getAboutProfileUseCase,
        [FromQuery(Name = "lang")] string? contentLanguageCode,
        CancellationToken cancellationToken)
    {
        var getProfileResult = await getAboutProfileUseCase.ExecuteAsync(cancellationToken, ContentLanguageParser.ParseOrEnglish(contentLanguageCode));

        return getProfileResult.Match<Results<Ok<AboutProfileDto>, ProblemHttpResult>>(
            aboutProfile => TypedResults.Ok(aboutProfile),
            failureError => failureError.ToProblemHttpResult());
    }
}
