namespace Portfolio.Domain.Skills;

public sealed record Skill(string Name, string Category, string IconIdentifier, string? Subcategory = null);
