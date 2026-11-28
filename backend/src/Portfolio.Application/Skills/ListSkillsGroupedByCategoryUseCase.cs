using Portfolio.Application.Common;
using Portfolio.Domain.Skills;

namespace Portfolio.Application.Skills;

public sealed class ListSkillsGroupedByCategoryUseCase(ISkillCatalog skillCatalog)
{
    public Result<IReadOnlyList<SkillCategoryDto>> Execute()
    {
        var skillCategories = GroupSkillsByCategoryPreservingCatalogOrder(skillCatalog.ListAllSkills());

        return Result<IReadOnlyList<SkillCategoryDto>>.Success(skillCategories);
    }

    private static IReadOnlyList<SkillCategoryDto> GroupSkillsByCategoryPreservingCatalogOrder(
        IReadOnlyList<Skill> skills) =>
    [
        .. skills
            .GroupBy(skill => skill.Category, StringComparer.OrdinalIgnoreCase)
            .Select(skillsInCategory => new SkillCategoryDto(
                skillsInCategory.First().Category,
                [.. skillsInCategory.Select(SkillDto.FromSkill)])),
    ];
}
