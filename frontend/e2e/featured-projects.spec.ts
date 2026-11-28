import { expect, test } from '@playwright/test';

const STUBBED_PROJECTS = [
  {
    name: 'pinned-project',
    description: 'Pinned at the top by configuration',
    primaryLanguage: 'C#',
    topics: [],
    starCount: 0,
    lastPushedAt: '2025-01-02T10:00:00Z',
    repositoryUrl: 'https://github.com/octocat/pinned-project',
    homepageUrl: null,
    isFeatured: true,
  },
  {
    name: 'recent-project',
    description: 'Most recently pushed',
    primaryLanguage: 'TypeScript',
    topics: [],
    starCount: 0,
    lastPushedAt: '2026-11-20T10:00:00Z',
    repositoryUrl: 'https://github.com/octocat/recent-project',
    homepageUrl: null,
    isFeatured: false,
  },
];

test.describe('featured projects', () => {
  test('shows featured projects first with a featured label', async ({ page }) => {
    await page.route('**/api/projects', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(STUBBED_PROJECTS),
      }),
    );

    await page.goto('/projects');

    const projectCards = page.getByRole('list', { name: 'Projects' }).getByRole('article');
    await expect(projectCards.getByRole('heading', { level: 2 })).toHaveText([
      'pinned-project',
      'recent-project',
    ]);
    await expect(projectCards.first().getByText('Featured', { exact: true })).toBeVisible();
    await expect(projectCards.last().getByText('Featured', { exact: true })).toHaveCount(0);
  });
});
