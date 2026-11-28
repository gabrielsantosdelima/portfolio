using Portfolio.Domain.Skills;

namespace Portfolio.Application.Skills;

public interface ISkillCatalog
{
    IReadOnlyList<Skill> ListAllSkills();
}
