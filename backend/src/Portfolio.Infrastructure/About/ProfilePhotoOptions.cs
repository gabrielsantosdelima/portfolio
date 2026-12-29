using System.ComponentModel.DataAnnotations;

namespace Portfolio.Infrastructure.About;

public sealed class ProfilePhotoOptions
{
    public const string ConfigurationSectionName = "Photo";

    [Required(AllowEmptyStrings = false)]
    public string FilePath { get; init; } = string.Empty;
}
