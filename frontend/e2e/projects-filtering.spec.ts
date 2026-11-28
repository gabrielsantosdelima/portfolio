import { expect, test } from '@playwright/test';

const STUBBED_PROJECTS = [
  {
    name: 'alpha-api',
    description: 'Backend service for invoices',
    primaryLanguage: 'C#',
    topics: ['dotnet'],
    starCount: 2,
    lastPushedAt: '2026-11-20T10:00:00Z',
    repositoryUrl: 'https://github.com/octocat/alpha-api',
    homepageUrl: null,
    isFeatured: false,
  },
  {
    name: 'beta-site',
    description: 'Marketing website',
    primaryLanguage: 'TypeScript',
    topics: ['angular'],
    starCount: 1,
    lastPushedAt: '2026-10-20T10:00:00Z',
    repositoryUrl: 'https://github.com/octocat/beta-site',
    homepageUrl: null,
    isFeatured: false,
  },
];

test.describe('projects filters and search', () => {
  test.beforeEach(async ({ page }) => {
    await page.route('**/api/projects', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(STUBBED_PROJECTS),
      }),
    );
    await page.goto('/projects');
  });

  const projectHeadings = (page: import('@playwright/test').Page) =>
    page.getByRole('list', { name: 'Projects' }).getByRole('heading', { level: 2 });

  test('searches by description using the keyboard', async ({ page }) => {
    await page.getByRole('searchbox', { name: 'Search' }).fill('invoices');

    await expect(projectHeadings(page)).toHaveText(['alpha-api']);
    await expect(page.getByRole('status')).toHaveText('1 project');
  });

  test('filters by language and topic with the select controls', async ({ page }) => {
    await page.getByRole('combobox', { name: 'Language' }).selectOption('TypeScript');
    await expect(projectHeadings(page)).toHaveText(['beta-site']);

    await page.getByRole('combobox', { name: 'Language' }).selectOption('');
    await page.getByRole('combobox', { name: 'Topic' }).selectOption('dotnet');
    await expect(projectHeadings(page)).toHaveText(['alpha-api']);
  });

  test('shows a no-matches state that can be cleared', async ({ page }) => {
    await page.getByRole('searchbox', { name: 'Search' }).fill('nothing-like-this');

    await expect(page.getByRole('heading', { name: 'Nothing matches' })).toBeVisible();

    await page.getByRole('button', { name: 'Clear filters' }).click();

    await expect(projectHeadings(page)).toHaveText(['alpha-api', 'beta-site']);
  });

  test('controls are reachable by keyboard in reading order', async ({ page }) => {
    await page.getByRole('searchbox', { name: 'Search' }).focus();
    await page.keyboard.press('Tab');
    await expect(page.getByRole('combobox', { name: 'Language' })).toBeFocused();
    await page.keyboard.press('Tab');
    await expect(page.getByRole('combobox', { name: 'Topic' })).toBeFocused();
  });
});
