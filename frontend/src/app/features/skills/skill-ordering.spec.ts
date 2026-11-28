import { Skill } from './models/skill';
import { sortSkillsWithIconsFirstThenByName } from './skill-ordering';

function namesOf(skills: readonly Skill[]): string[] {
  return skills.map((skill) => skill.name);
}

describe('sortSkillsWithIconsFirstThenByName', () => {
  it('puts skills with an icon before skills without one, regardless of the alphabet', () => {
    const sortedSkills = sortSkillsWithIconsFirstThenByName(
      [
        { name: 'Agile', iconIdentifier: 'agile' },
        { name: 'Docker', iconIdentifier: 'docker' },
        { name: 'Clean Architecture', iconIdentifier: 'cleanarchitecture' },
        { name: 'Angular', iconIdentifier: 'angular' },
      ],
      'en-US',
    );

    expect(namesOf(sortedSkills)).toEqual(['Angular', 'Docker', 'Agile', 'Clean Architecture']);
  });

  it('sorts alphabetically inside the icon group and inside the no-icon group', () => {
    const sortedSkills = sortSkillsWithIconsFirstThenByName(
      [
        { name: 'Redis', iconIdentifier: 'redis' },
        { name: 'Kanban', iconIdentifier: 'kanban' },
        { name: 'Azure', iconIdentifier: 'azure' },
        { name: 'Code Review', iconIdentifier: 'codereview' },
      ],
      'en-US',
    );

    expect(namesOf(sortedSkills)).toEqual(['Azure', 'Redis', 'Code Review', 'Kanban']);
  });

  it('ignores case and accents when comparing names', () => {
    const sortedSkills = sortSkillsWithIconsFirstThenByName(
      [
        { name: 'zeta', iconIdentifier: 'none-1' },
        { name: 'Álgebra', iconIdentifier: 'none-2' },
        { name: 'beta', iconIdentifier: 'none-3' },
        { name: 'Alfa', iconIdentifier: 'none-4' },
      ],
      'pt-BR',
    );

    expect(namesOf(sortedSkills)).toEqual(['Alfa', 'Álgebra', 'beta', 'zeta']);
  });

  it('keeps the original relative order of names that compare as equal', () => {
    const sortedSkills = sortSkillsWithIconsFirstThenByName(
      [
        { name: 'Resume', iconIdentifier: 'none-1' },
        { name: 'résumé', iconIdentifier: 'none-2' },
        { name: 'RESUME', iconIdentifier: 'none-3' },
      ],
      'en-US',
    );

    expect(sortedSkills.map((skill) => skill.iconIdentifier)).toEqual([
      'none-1',
      'none-2',
      'none-3',
    ]);
  });

  it('orders by the collation rules of the given locale', () => {
    const skillsToSort: readonly Skill[] = [
      { name: 'Ärende', iconIdentifier: 'none-1' },
      { name: 'Zebra', iconIdentifier: 'none-2' },
    ];

    expect(namesOf(sortSkillsWithIconsFirstThenByName(skillsToSort, 'en-US'))).toEqual(['Ärende', 'Zebra']);
    expect(namesOf(sortSkillsWithIconsFirstThenByName(skillsToSort, 'sv-SE'))).toEqual(['Zebra', 'Ärende']);
  });

  it('sorts the displayed name, so a translated name can change the order between languages', () => {
    const englishNames: readonly Skill[] = [
      { name: 'Code Review', iconIdentifier: 'none-1' },
      { name: 'Pair Programming', iconIdentifier: 'none-2' },
    ];
    const portugueseNames: readonly Skill[] = [
      { name: 'Revisão de Código', iconIdentifier: 'none-1' },
      { name: 'Programação em Par', iconIdentifier: 'none-2' },
    ];

    expect(namesOf(sortSkillsWithIconsFirstThenByName(englishNames, 'en-US'))).toEqual([
      'Code Review',
      'Pair Programming',
    ]);
    expect(namesOf(sortSkillsWithIconsFirstThenByName(portugueseNames, 'pt-BR'))).toEqual([
      'Programação em Par',
      'Revisão de Código',
    ]);
  });

  it('does not mutate the given list', () => {
    const originalSkills: readonly Skill[] = [
      { name: 'B', iconIdentifier: 'none-1' },
      { name: 'A', iconIdentifier: 'docker' },
    ];

    sortSkillsWithIconsFirstThenByName(originalSkills, 'en-US');

    expect(namesOf(originalSkills)).toEqual(['B', 'A']);
  });
});
