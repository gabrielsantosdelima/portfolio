using System.Globalization;
using System.Net;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.HttpOverrides;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Portfolio.Api.Http;

namespace Portfolio.Api.Configuration;

public static class ContactRateLimitingServiceCollectionExtensions
{
    public const string ContactRateLimitPolicyName = "contact";
    public const string RateLimitedErrorCode = "Contact.RateLimited";

    public static IServiceCollection AddContactRateLimiting(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<ContactRateLimitOptions>()
            .Bind(configuration.GetSection(ContactRateLimitOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddRateLimiter(_ => { });
        services.AddOptions<RateLimiterOptions>()
            .Configure<IOptions<ContactRateLimitOptions>>(ConfigureContactPolicy);

        services.Configure<ForwardedHeadersOptions>(forwardedHeadersOptions =>
        {
            forwardedHeadersOptions.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            forwardedHeadersOptions.KnownIPNetworks.Clear();
            forwardedHeadersOptions.KnownProxies.Clear();
        });

        return services;
    }

    private static void ConfigureContactPolicy(RateLimiterOptions rateLimiterOptions, IOptions<ContactRateLimitOptions> contactRateLimitOptions)
    {
        var permitLimit = contactRateLimitOptions.Value.PermitLimit;
        var window = TimeSpan.FromSeconds(contactRateLimitOptions.Value.WindowSeconds);

        rateLimiterOptions.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
        rateLimiterOptions.AddPolicy(ContactRateLimitPolicyName, httpContext => RateLimitPartition.GetFixedWindowLimiter(
            ResolveClientPartitionKey(httpContext),
            _ => new FixedWindowRateLimiterOptions
            {
                PermitLimit = permitLimit,
                Window = window,
                QueueLimit = 0,
                AutoReplenishment = true,
            }));
        rateLimiterOptions.OnRejected = WriteRateLimitedProblemAsync;
    }

    private static string ResolveClientPartitionKey(HttpContext httpContext) =>
        httpContext.Connection.RemoteIpAddress?.ToString() ?? IPAddress.None.ToString();

    private static async ValueTask WriteRateLimitedProblemAsync(OnRejectedContext rejectedContext, CancellationToken cancellationToken)
    {
        var httpContext = rejectedContext.HttpContext;
        httpContext.Response.StatusCode = StatusCodes.Status429TooManyRequests;

        if (rejectedContext.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retryAfter))
        {
            httpContext.Response.Headers.RetryAfter = ((int)Math.Ceiling(retryAfter.TotalSeconds)).ToString(CultureInfo.InvariantCulture);
        }

        var problemDetailsService = httpContext.RequestServices.GetRequiredService<IProblemDetailsService>();
        await problemDetailsService.WriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails =
            {
                Status = StatusCodes.Status429TooManyRequests,
                Title = "Too many requests",
                Detail = "Too many messages were sent from this address. Please try again later.",
                Extensions = { [ErrorProblemHttpResultExtensions.ErrorCodeExtensionName] = RateLimitedErrorCode },
            },
        });
    }
}
