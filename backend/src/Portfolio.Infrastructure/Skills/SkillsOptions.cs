using System.ComponentModel.DataAnnotations;
using Microsoft.Extensions.Options;

namespace Portfolio.Infrastructure.Skills;

public sealed class SkillsOptions
{
    public const string ConfigurationSectionName = "Skills";

    [ValidateEnumeratedItems]
    public List<SkillOptionsEntry> Items { get; init; } = [];
}

public sealed class SkillOptionsEntry
{
    [Required(AllowEmptyStrings = false)]
    public string Name { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    public string Category { get; init; } = string.Empty;

    [Required(AllowEmptyStrings = false)]
    public string IconIdentifier { get; init; } = string.Empty;

    public string? Subcategory { get; init; }
}
