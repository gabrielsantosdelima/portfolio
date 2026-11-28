using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Portfolio.Api.Configuration;
using Portfolio.Api.Http;
using Portfolio.Application.Contact;

namespace Portfolio.Api.Endpoints;

public static class ContactEndpoints
{
    public const string ContactRoutePrefix = "/api/contact";
    public const long MaximumRequestBodyBytes = 16 * 1024;

    public static IEndpointRouteBuilder MapContactEndpoints(this IEndpointRouteBuilder endpoints)
    {
        var contactGroup = endpoints.MapGroup(ContactRoutePrefix).WithTags("Contact");

        contactGroup.MapPost(string.Empty, SendContactMessageAsync)
            .RequireRateLimiting(ContactRateLimitingServiceCollectionExtensions.ContactRateLimitPolicyName)
            .WithMetadata(new RequestSizeLimitAttribute(MaximumRequestBodyBytes))
            .WithName("SendContactMessage")
            .WithSummary("Emails a message from a visitor to the portfolio owner. The website field is a honeypot and must stay empty.");

        return endpoints;
    }

    private static async Task<Results<Accepted, ProblemHttpResult>> SendContactMessageAsync(
        ContactMessageRequest contactMessageRequest,
        SendContactMessageUseCase sendContactMessageUseCase,
        CancellationToken cancellationToken)
    {
        var sendResult = await sendContactMessageUseCase.ExecuteAsync(contactMessageRequest, cancellationToken);

        return sendResult.Match<Results<Accepted, ProblemHttpResult>>(
            _ => TypedResults.Accepted((string?)null),
            failureError => failureError.ToProblemHttpResult());
    }
}
