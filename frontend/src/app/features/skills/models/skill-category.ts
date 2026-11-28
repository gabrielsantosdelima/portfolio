import { Skill } from './skill';

export interface SkillCategory {
  readonly category: string;
  readonly skills: readonly Skill[];
}
