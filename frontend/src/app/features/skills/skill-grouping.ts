import { TranslationKey } from '../../core/i18n/translations/english-translations';
import { Skill } from './models/skill';
import { SkillGroup } from './models/skill-group';

const SUBCATEGORY_TRANSLATION_KEYS: ReadonlyMap<string, TranslationKey> = new Map([
  ['.NET', 'skills.subcategory.dotnet'],
  ['Architecture', 'skills.subcategory.architecture'],
  ['Messaging', 'skills.subcategory.messaging'],
  ['Mainframe', 'skills.subcategory.mainframe'],
]);

export function groupSkillsBySubcategory(skills: readonly Skill[]): readonly SkillGroup[] {
  const skillsBySubcategory = new Map<string | null, Skill[]>();

  for (const skill of skills) {
    const subcategory = skill.subcategory ?? null;
    skillsBySubcategory.set(subcategory, [...(skillsBySubcategory.get(subcategory) ?? []), skill]);
  }

  return Array.from(skillsBySubcategory, ([subcategory, groupedSkills]) => ({
    subcategory,
    skills: groupedSkills,
  }));
}

export function findSubcategoryTranslationKey(subcategory: string): TranslationKey | undefined {
  return SUBCATEGORY_TRANSLATION_KEYS.get(subcategory);
}
