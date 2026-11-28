import { Skill } from './models/skill';
import { resolveSkillIconPath } from './skill-icon-catalog';

export function sortSkillsWithIconsFirstThenByName(
  skills: readonly Skill[],
  locale: string,
): readonly Skill[] {
  const nameCollator = new Intl.Collator(locale, { sensitivity: 'base' });

  return skills
    .map((skill) => ({ skill, hasIcon: resolveSkillIconPath(skill.iconIdentifier) !== null }))
    .sort((first, second) =>
      first.hasIcon === second.hasIcon
        ? nameCollator.compare(first.skill.name, second.skill.name)
        : first.hasIcon
          ? -1
          : 1,
    )
    .map((skillWithIconFlag) => skillWithIconFlag.skill);
}
