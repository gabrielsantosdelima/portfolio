using Microsoft.AspNetCore.Http.HttpResults;
using Portfolio.Domain.Errors;

namespace Portfolio.Api.Http;

public static class ErrorProblemHttpResultExtensions
{
    public const string ErrorCodeExtensionName = "errorCode";

    public static ProblemHttpResult ToProblemHttpResult(this Error error)
    {
        var statusCode = MapErrorCategoryToStatusCode(error.Category);
        var problemExtensions = new Dictionary<string, object?> { [ErrorCodeExtensionName] = error.Code };

        return TypedResults.Problem(
            title: MapErrorCategoryToTitle(error.Category),
            detail: error.Description,
            statusCode: statusCode,
            extensions: problemExtensions);
    }

    private static int MapErrorCategoryToStatusCode(ErrorCategory errorCategory) => errorCategory switch
    {
        ErrorCategory.Unavailable => StatusCodes.Status503ServiceUnavailable,
        ErrorCategory.NotFound => StatusCodes.Status404NotFound,
        ErrorCategory.Validation => StatusCodes.Status400BadRequest,
        _ => StatusCodes.Status500InternalServerError,
    };

    private static string MapErrorCategoryToTitle(ErrorCategory errorCategory) => errorCategory switch
    {
        ErrorCategory.Unavailable => "Service unavailable",
        ErrorCategory.NotFound => "Not found",
        ErrorCategory.Validation => "Invalid request",
        _ => "Unexpected error",
    };
}
