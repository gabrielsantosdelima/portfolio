namespace Portfolio.Application.Skills;

public sealed record SkillCategoryDto(string Category, IReadOnlyList<SkillDto> Skills);
