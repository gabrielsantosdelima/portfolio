import { expect, test } from '@playwright/test';

const PROJECTS = [
  {
    name: 'portfolio',
    description: 'Personal site',
    primaryLanguage: 'TypeScript',
    topics: [],
    starCount: 1,
    lastPushedAt: '2026-11-20T10:00:00Z',
    repositoryUrl: 'https://github.com/octocat/portfolio',
    homepageUrl: null,
    isFeatured: false,
  },
];

const README_RESPONSE = {
  name: 'portfolio',
  description: 'Personal site',
  repositoryUrl: 'https://github.com/octocat/portfolio',
  homepageUrl: 'https://octocat.dev',
  readmeHtml:
    '<h2>Getting started</h2><p>Install it.</p><img src="x" onerror="window.__readmeHacked = true"><script>window.__readmeHacked = true</script>',
};

test.describe('project detail', () => {
  test('opens from a project card and renders the readme sanitized', async ({ page }) => {
    await page.route('**/api/projects', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: JSON.stringify(PROJECTS) }),
    );
    await page.route('**/api/projects/portfolio/readme', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(README_RESPONSE),
      }),
    );
    await page.goto('/projects');

    await page.getByRole('link', { name: /README of portfolio/ }).click();

    await expect(page).toHaveURL(/\/projects\/portfolio$/);
    await expect(page.getByRole('heading', { level: 1, name: 'portfolio' })).toBeVisible();
    await expect(page.getByRole('heading', { level: 2, name: 'Getting started' })).toBeVisible();
    await expect(page.getByRole('link', { name: /Live demo/ })).toHaveAttribute(
      'href',
      'https://octocat.dev',
    );
    expect(await page.evaluate(() => (window as unknown as Record<string, unknown>)['__readmeHacked'])).toBeUndefined();
    await expect(page.locator('app-readme-content script')).toHaveCount(0);
    await expect(page.locator('app-readme-content img')).not.toHaveAttribute('onerror', /.*/);
  });

  test('shows a not-found state for an unknown project', async ({ page }) => {
    await page.route('**/api/projects/ghost/readme', (route) =>
      route.fulfill({
        status: 404,
        contentType: 'application/problem+json',
        body: JSON.stringify({ title: 'Not found', status: 404 }),
      }),
    );

    await page.goto('/projects/ghost');

    await expect(page.getByRole('heading', { name: 'Project not found' })).toBeVisible();
    await page.getByRole('link', { name: 'All projects' }).click();
    await expect(page).toHaveURL(/\/projects$/);
  });

  test('shows loading then an error state that recovers on retry', async ({ page }) => {
    let requestCount = 0;
    await page.route('**/api/projects/portfolio/readme', (route) => {
      requestCount += 1;
      return requestCount === 1
        ? route.fulfill({ status: 503, contentType: 'application/problem+json', body: '{}' })
        : route.fulfill({
            status: 200,
            contentType: 'application/json',
            body: JSON.stringify(README_RESPONSE),
          });
    });

    await page.goto('/projects/portfolio');

    const errorAlert = page.getByRole('alert');
    await expect(errorAlert).toContainText('README is unavailable');
    await errorAlert.getByRole('button', { name: 'Try again' }).click();
    await expect(page.getByRole('heading', { level: 1, name: 'portfolio' })).toBeVisible();
  });
});
