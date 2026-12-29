using Microsoft.Extensions.Options;
using Portfolio.Application.Skills;
using Portfolio.Domain.Skills;

namespace Portfolio.Infrastructure.Skills;

public sealed class ConfiguredSkillCatalog(IOptions<SkillsOptions> skillsOptions) : ISkillCatalog
{
    public IReadOnlyList<Skill> ListAllSkills() =>
    [
        .. skillsOptions.Value.Items.Select(skillEntry => new Skill(
            skillEntry.Name,
            skillEntry.Category,
            skillEntry.IconIdentifier,
            skillEntry.Subcategory)),
    ];
}
