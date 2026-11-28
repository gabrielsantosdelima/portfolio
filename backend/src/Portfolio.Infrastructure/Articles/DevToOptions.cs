using System.ComponentModel.DataAnnotations;

namespace Portfolio.Infrastructure.Articles;

public sealed class DevToOptions
{
    public const string ConfigurationSectionName = "DevTo";

    public const string ResilienceConfigurationSectionName = ConfigurationSectionName + ":Resilience";

    [Required(AllowEmptyStrings = false)]
    public string Username { get; init; } = string.Empty;

    [Required]
    public Uri FeedBaseUrl { get; init; } = new("https://dev.to/feed/");

    [Range(typeof(TimeSpan), "00:00:01", "1.00:00:00")]
    public TimeSpan CacheDuration { get; init; } = TimeSpan.FromMinutes(30);

    [Range(typeof(TimeSpan), "00:00:01", "30.00:00:00")]
    public TimeSpan StaleCacheRetention { get; init; } = TimeSpan.FromDays(7);

    [Range(1, 50)]
    public int MaximumArticles { get; init; } = 10;
}
