using System.ComponentModel.DataAnnotations;

namespace Portfolio.Api.Configuration;

public sealed class FrontendCorsOptions
{
    public const string ConfigurationSectionName = "FrontendCors";

    [Required]
    [MinLength(1)]
    public string[] AllowedOrigins { get; init; } = [];
}
