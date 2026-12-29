import { TestBed } from '@angular/core/testing';
import { LanguageService } from '../../../core/i18n/language.service';
import { SkillCategory } from '../models/skill-category';
import { createSkillCategoryTestData } from '../testing/skill-category-test-data';
import { SkillCategoryList } from './skill-category-list';

describe('SkillCategoryList', () => {
  afterEach(() => localStorage.clear());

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

  it('lists the skills of a category alphabetically, as text only', async () => {
    const renderedList = await renderSkillCategoryList([
      createSkillCategoryTestData({
        skills: [
          { name: 'Scrum', iconIdentifier: 'scrum' },
          { name: 'C#', iconIdentifier: 'csharp' },
          { name: 'Azure', iconIdentifier: 'azure' },
        ],
      }),
    ]);

    const renderedSkillNames = Array.from(renderedList.querySelectorAll('.skill-name')).map(
      (nameElement) => nameElement.textContent?.trim(),
    );

    expect(renderedSkillNames).toEqual(['Azure', 'C#', 'Scrum']);
    expect(renderedList.querySelector('img')).toBeNull();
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

  it('splits a category into translated subgroups, sorted inside each one', async () => {
    TestBed.inject(LanguageService).selectLanguage('pt');
    const renderedList = await renderSkillCategoryList([
      createSkillCategoryTestData({
        skills: [
          { name: 'LINQ', iconIdentifier: 'linq', subcategory: '.NET' },
          { name: 'SOLID', iconIdentifier: 'solid', subcategory: 'Architecture' },
          { name: 'C#', iconIdentifier: 'csharp', subcategory: '.NET' },
          { name: 'RabbitMQ', iconIdentifier: 'rabbitmq', subcategory: 'Messaging' },
          { name: 'CQRS', iconIdentifier: 'cqrs', subcategory: 'Architecture' },
        ],
      }),
    ]);

    const renderedGroups = Array.from(renderedList.querySelectorAll('.skill-group')).map(
      (group) => [
        group.querySelector('h3')?.textContent?.trim(),
        Array.from(group.querySelectorAll('.skill-name')).map((name) => name.textContent?.trim()),
      ],
    );

    expect(renderedGroups).toEqual([
      ['.NET', ['C#', 'LINQ']],
      ['Arquitetura', ['CQRS', 'SOLID']],
      ['Mensageria', ['RabbitMQ']],
    ]);
  });

  it('shows no subgroup heading for skills without a subcategory', async () => {
    const renderedList = await renderSkillCategoryList([createSkillCategoryTestData()]);

    expect(renderedList.querySelector('h3')).toBeNull();
  });

  it('gives each category its own color', async () => {
    const renderedList = await renderSkillCategoryList([
      createSkillCategoryTestData({ category: 'Backend' }),
      createSkillCategoryTestData({ category: 'Frontend' }),
    ]);

    const categoryColors = Array.from(
      renderedList.querySelectorAll<HTMLElement>('.skill-category'),
    ).map((tile) => tile.style.getPropertyValue('--category-color'));

    expect(new Set(categoryColors).size).toBe(2);
  });

  it('spreads the subdivided category and a lone last one across the full width', async () => {
    const renderedList = await renderSkillCategoryList([
      createSkillCategoryTestData({
        category: 'Backend',
        skills: [{ name: 'C#', iconIdentifier: 'csharp', subcategory: '.NET' }],
      }),
      createSkillCategoryTestData({ category: 'Frontend' }),
      createSkillCategoryTestData({ category: 'Database' }),
      createSkillCategoryTestData({ category: 'AI' }),
    ]);

    const wideTiles = Array.from(renderedList.querySelectorAll('.skill-category')).map((tile) =>
      tile.classList.contains('skill-category-wide'),
    );

    expect(wideTiles).toEqual([true, false, false, true]);
  });

  it('moves the skills used at the selected employer to the front and marks them', async () => {
    const listFixture = TestBed.createComponent(SkillCategoryList);
    listFixture.componentRef.setInput('skillCategories', [createSkillCategoryTestData()]);
    listFixture.componentRef.setInput('employerSkills', [
      { organization: 'Acme', skillNames: ['C#'] },
    ]);
    await listFixture.whenStable();
    const renderedList = listFixture.nativeElement as HTMLElement;

    Array.from(renderedList.querySelectorAll<HTMLButtonElement>('.skill-employer-option'))
      .find((option) => option.textContent?.trim() === 'Acme')
      ?.click();
    await listFixture.whenStable();

    const skillButtons = Array.from(renderedList.querySelectorAll('.skill-chip'));
    expect(skillButtons.map((button) => button.textContent?.trim())).toEqual(['C#', '.NET']);
    expect(skillButtons.map((button) => button.getAttribute('aria-current'))).toEqual([
      'true',
      null,
    ]);
  });
});
