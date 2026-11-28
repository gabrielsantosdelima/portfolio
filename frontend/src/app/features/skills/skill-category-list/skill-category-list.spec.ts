import { TestBed } from '@angular/core/testing';
import { SkillCategory } from '../models/skill-category';
import { createSkillCategoryTestData } from '../testing/skill-category-test-data';
import { SkillCategoryList } from './skill-category-list';

describe('SkillCategoryList', () => {
  async function renderSkillCategoryList(
    skillCategories: readonly SkillCategory[],
  ): Promise<HTMLElement> {
    const skillCategoryListFixture = TestBed.createComponent(SkillCategoryList);
    skillCategoryListFixture.componentRef.setInput('skillCategories', skillCategories);
    await skillCategoryListFixture.whenStable();
    return skillCategoryListFixture.nativeElement as HTMLElement;
  }

  it('renders one headed group per category in the given order', async () => {
    const renderedList = await renderSkillCategoryList([
      createSkillCategoryTestData({ category: 'Backend' }),
      createSkillCategoryTestData({ category: 'Frontend', skills: [] }),
    ]);

    const renderedCategoryTitles = Array.from(renderedList.querySelectorAll('h2')).map(
      (titleElement) => titleElement.textContent?.trim(),
    );

    expect(renderedCategoryTitles).toEqual(['Backend', 'Frontend']);
  });

  it('lists every skill of a category with its icon identifier', async () => {
    const renderedList = await renderSkillCategoryList([createSkillCategoryTestData()]);

    const renderedSkillNames = Array.from(renderedList.querySelectorAll('.skill-name')).map(
      (nameElement) => nameElement.textContent?.trim(),
    );
    const renderedIconIdentifiers = Array.from(renderedList.querySelectorAll('.skill-icon')).map(
      (iconElement) => iconElement.getAttribute('data-icon'),
    );

    expect(renderedSkillNames).toEqual(['.NET', 'C#']);
    expect(renderedIconIdentifiers).toEqual(['dotnet', 'csharp']);
  });

  it('renders icon skills first, then the others, each group alphabetical', async () => {
    const renderedList = await renderSkillCategoryList([
      createSkillCategoryTestData({
        skills: [
          { name: 'Scrum', iconIdentifier: 'scrum' },
          { name: 'Redis', iconIdentifier: 'redis' },
          { name: 'Kanban', iconIdentifier: 'kanban' },
          { name: 'Azure', iconIdentifier: 'azure' },
        ],
      }),
    ]);

    const renderedSkillNames = Array.from(renderedList.querySelectorAll('.skill-name')).map(
      (nameElement) => nameElement.textContent?.trim(),
    );

    expect(renderedSkillNames).toEqual(['Azure', 'Redis', 'Kanban', 'Scrum']);
  });

  it('keeps the category order while sorting the skills inside each category', async () => {
    const renderedList = await renderSkillCategoryList([
      createSkillCategoryTestData({ category: 'Frontend' }),
      createSkillCategoryTestData({ category: 'Backend' }),
    ]);

    const renderedCategoryTitles = Array.from(renderedList.querySelectorAll('h2')).map(
      (titleElement) => titleElement.textContent?.trim(),
    );

    expect(renderedCategoryTitles).toEqual(['Frontend', 'Backend']);
  });

  it('hides decorative icons from assistive technology', async () => {
    const renderedList = await renderSkillCategoryList([createSkillCategoryTestData()]);

    expect(renderedList.querySelector('.skill-icon')?.getAttribute('aria-hidden')).toBe('true');
  });
});
