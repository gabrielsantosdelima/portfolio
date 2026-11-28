using System.ComponentModel.DataAnnotations;

namespace Portfolio.Infrastructure.GitHub;

public sealed class GitHubOptions
{
    public const string ConfigurationSectionName = "GitHub";

    public const string ResilienceConfigurationSectionName = ConfigurationSectionName + ":Resilience";

    [Required(AllowEmptyStrings = false)]
    public string Username { get; init; } = string.Empty;

    [Required]
    public Uri ApiBaseUrl { get; init; } = new("https://api.github.com/");

    public string? AccessToken { get; init; }

    [Range(typeof(TimeSpan), "00:00:01", "1.00:00:00")]
    public TimeSpan CacheDuration { get; init; } = TimeSpan.FromMinutes(10);

    [Range(typeof(TimeSpan), "00:00:01", "30.00:00:00")]
    public TimeSpan StaleCacheRetention { get; init; } = TimeSpan.FromDays(7);
}
