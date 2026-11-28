import { SkillCategory } from '../models/skill-category';

export function createSkillCategoryTestData(
  skillCategoryOverrides: Partial<SkillCategory> = {},
): SkillCategory {
  return {
    category: 'Backend',
    skills: [
      { name: 'C#', iconIdentifier: 'csharp' },
      { name: '.NET', iconIdentifier: 'dotnet' },
    ],
    ...skillCategoryOverrides,
  };
}
