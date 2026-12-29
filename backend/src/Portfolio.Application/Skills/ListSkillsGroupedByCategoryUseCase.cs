using Portfolio.Application.Common;
using Portfolio.Application.Resume;
using Portfolio.Domain.Skills;

namespace Portfolio.Application.Skills;

public sealed class ListSkillsGroupedByCategoryUseCase(ISkillCatalog skillCatalog, IResumeTextReader resumeTextReader)
{
    public async Task<Result<IReadOnlyList<SkillCategoryDto>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var resumeText = await resumeTextReader.ReadCurrentResumeTextAsync(cancellationToken);
        var skills = ResumeSkillResolver.ResolveSkills(resumeText, skillCatalog.ListAllSkills());
        var skillCategories = GroupSkillsByCategoryPreservingCatalogOrder(skills);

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
