using System.ComponentModel.DataAnnotations;

namespace Portfolio.Infrastructure.Resume;

public sealed class ResumeStorageOptions
{
    public const string ConfigurationSectionName = "Resume";

    [Required(AllowEmptyStrings = false)]
    public string FilePath { get; init; } = string.Empty;
}
