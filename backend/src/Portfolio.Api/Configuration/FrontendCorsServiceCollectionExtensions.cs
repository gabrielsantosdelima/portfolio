using Microsoft.AspNetCore.Cors.Infrastructure;
using Microsoft.Extensions.Options;

namespace Portfolio.Api.Configuration;

public static class FrontendCorsServiceCollectionExtensions
{
    public const string FrontendCorsPolicyName = "FrontendCorsPolicy";

    public static IServiceCollection AddFrontendCorsPolicy(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddOptions<FrontendCorsOptions>()
            .Bind(configuration.GetSection(FrontendCorsOptions.ConfigurationSectionName))
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services.AddCors();

        services.AddOptions<CorsOptions>()
            .Configure<IOptions<FrontendCorsOptions>>((corsOptions, frontendCorsOptions) =>
                corsOptions.AddPolicy(FrontendCorsPolicyName, corsPolicyBuilder => corsPolicyBuilder
                    .WithOrigins(frontendCorsOptions.Value.AllowedOrigins)
                    .WithMethods(HttpMethods.Get, HttpMethods.Post)
                    .AllowAnyHeader()));

        return services;
    }
}
