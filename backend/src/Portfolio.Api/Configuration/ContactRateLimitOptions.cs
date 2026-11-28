using System.ComponentModel.DataAnnotations;

namespace Portfolio.Api.Configuration;

public sealed class ContactRateLimitOptions
{
    public const string ConfigurationSectionName = "ContactRateLimit";

    [Range(1, 1000)]
    public int PermitLimit { get; init; } = 5;

    [Range(1, 86400)]
    public int WindowSeconds { get; init; } = 600;
}
