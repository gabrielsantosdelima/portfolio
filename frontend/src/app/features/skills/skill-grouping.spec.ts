import { findSubcategoryTranslationKey, groupSkillsBySubcategory } from './skill-grouping';

describe('groupSkillsBySubcategory', () => {
  it('keeps the order in which each subcategory first appears', () => {
    const groups = groupSkillsBySubcategory([
      { name: 'C#', iconIdentifier: 'csharp', subcategory: '.NET' },
      { name: 'JCL', iconIdentifier: 'jcl', subcategory: 'Mainframe' },
      { name: 'LINQ', iconIdentifier: 'linq', subcategory: '.NET' },
    ]);

    expect(groups.map((group) => group.subcategory)).toEqual(['.NET', 'Mainframe']);
    expect(groups[0].skills.map((skill) => skill.name)).toEqual(['C#', 'LINQ']);
  });

  it('puts skills without a subcategory in one unnamed group', () => {
    const groups = groupSkillsBySubcategory([
      { name: 'Angular', iconIdentifier: 'angular' },
      { name: 'React', iconIdentifier: 'react', subcategory: null },
    ]);

    expect(groups).toHaveLength(1);
    expect(groups[0].subcategory).toBeNull();
  });

  it('has no translation key for an unknown subcategory', () => {
    expect(findSubcategoryTranslationKey('Quantum')).toBeUndefined();
  });
});
