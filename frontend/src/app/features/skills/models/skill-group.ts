import { Skill } from './skill';

export interface SkillGroup {
  readonly subcategory: string | null;
  readonly skills: readonly Skill[];
}
