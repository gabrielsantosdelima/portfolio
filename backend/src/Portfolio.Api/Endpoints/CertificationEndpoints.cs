using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.Http;
using Portfolio.Application.Common;
using Portfolio.Application.Certifications;

namespace Portfolio.Api.Endpoints;

public static class CertificationEndpoints
{
    public const string CertificationsRoutePrefix = "/api/certifications";

    public static IEndpointRouteBuilder MapCertificationEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var certificationsGroup = endpoints.MapGroup(CertificationsRoutePrefix).WithTags("Certifications");

        certificationsGroup.MapGet(string.Empty, ListCertificationsAsync)
            .WithName("ListCertifications")
            .WithSummary("Lists certifications from the versioned data file, newest first.");

        return endpoints;
    }

    private static async Task<Results<Ok<IReadOnlyList<CertificationDto>>, ProblemHttpResult>> ListCertificationsAsync(
        ListCertificationsUseCase listCertificationsUseCase,
        [FromQuery(Name = "lang")] string? contentLanguageCode,
        CancellationToken cancellationToken)
    {
        var listCertificationsResult = await listCertificationsUseCase.ExecuteAsync(cancellationToken, ContentLanguageParser.ParseOrEnglish(contentLanguageCode));

        return listCertificationsResult.Match<Results<Ok<IReadOnlyList<CertificationDto>>, ProblemHttpResult>>(
            certifications => TypedResults.Ok(certifications),
            failureError => failureError.ToProblemHttpResult());
    }
}
