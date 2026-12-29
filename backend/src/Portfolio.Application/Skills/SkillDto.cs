using Portfolio.Domain.Skills;

namespace Portfolio.Application.Skills;

public sealed record SkillDto(string Name, string IconIdentifier, string? Subcategory = null)
{
    public static SkillDto FromSkill(Skill skill) => new(skill.Name, skill.IconIdentifier, skill.Subcategory);
}
