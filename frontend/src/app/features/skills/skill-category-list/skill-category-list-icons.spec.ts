import { TestBed } from '@angular/core/testing';
import { SkillCategory } from '../models/skill-category';
import { resolveSkillIconPath } from '../skill-icon-catalog';
import { SkillCategoryList } from './skill-category-list';

describe('SkillCategoryList icons', () => {
  async function renderSkillItems(skillNamesWithIcons: readonly [string, string][]): Promise<HTMLElement[]> {
    const skillCategories: readonly SkillCategory[] = [
      {
        category: 'Backend',
        skills: skillNamesWithIcons.map(([name, iconIdentifier]) => ({ name, iconIdentifier })),
      },
    ];
    const listFixture = TestBed.createComponent(SkillCategoryList);
    listFixture.componentRef.setInput('skillCategories', skillCategories);
    await listFixture.whenStable();
    return Array.from((listFixture.nativeElement as HTMLElement).querySelectorAll<HTMLElement>('.skill-item'));
  }

  it('shows the official icon image for a skill with a known icon identifier', async () => {
    const [csharpItem] = await renderSkillItems([['C#', 'csharp']]);

    const iconImage = csharpItem.querySelector('img');

    expect(iconImage?.getAttribute('src')).toBe('/icons/skills/csharp.svg');
    expect(iconImage?.getAttribute('alt')).toBe('');
    expect(csharpItem.querySelector('.skill-icon-with-image')).not.toBeNull();
  });

  it('falls back to a monogram without an image for a skill with no icon', async () => {
    const [dddItem] = await renderSkillItems([['Domain-Driven Design', 'ddd']]);

    expect(dddItem.querySelector('img')).toBeNull();
    expect(dddItem.querySelector('.skill-icon')?.getAttribute('data-monogram')).toBe('DDD');
  });

  it('builds initials for multi-word names and two letters for single words', async () => {
    const items = await renderSkillItems([
      ['Event-Driven Architecture', 'eventdriven'],
      ['Code Review', 'codereview'],
      ['LINQ', 'linq'],
    ]);

    expect(items.map((item) => item.querySelector('.skill-icon')?.getAttribute('data-monogram'))).toEqual([
      'EDA',
      'CR',
      'LI',
    ]);
  });

  it('resolves ASP.NET Core to the shared .NET icon and unknown identifiers to nothing', () => {
    expect(resolveSkillIconPath('aspnetcore')).toBe('/icons/skills/dotnet.svg');
    expect(resolveSkillIconPath('xunit')).toBe('/icons/skills/xunit.png');
    expect(resolveSkillIconPath('does-not-exist')).toBeNull();
  });
});
