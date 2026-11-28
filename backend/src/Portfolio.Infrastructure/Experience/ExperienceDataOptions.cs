using System.ComponentModel.DataAnnotations;

namespace Portfolio.Infrastructure.Experience;

public sealed class ExperienceDataOptions
{
    public const string ConfigurationSectionName = "Experience";

    [Required(AllowEmptyStrings = false)]
    public string FilePath { get; init; } = string.Empty;
}
