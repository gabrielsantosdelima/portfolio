using System.ComponentModel.DataAnnotations;

namespace Portfolio.Infrastructure.Certifications;

public sealed class CertificationDataOptions
{
    public const string ConfigurationSectionName = "Certifications";

    [Required(AllowEmptyStrings = false)]
    public string FilePath { get; init; } = string.Empty;
}
