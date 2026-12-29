import { Skill } from './models/skill';

export function sortSkillsByName(skills: readonly Skill[], locale: string): readonly Skill[] {
  const nameCollator = new Intl.Collator(locale, { sensitivity: 'base' });

  return [...skills].sort((first, second) => nameCollator.compare(first.name, second.name));
}
