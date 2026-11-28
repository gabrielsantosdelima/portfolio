using System.ComponentModel.DataAnnotations;

namespace Portfolio.Infrastructure.About;

public sealed class AboutDataOptions
{
    public const string ConfigurationSectionName = "About";

    [Required(AllowEmptyStrings = false)]
    public string FilePath { get; init; } = string.Empty;
}
