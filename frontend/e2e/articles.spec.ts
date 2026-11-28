import { expect, test } from '@playwright/test';

const STUBBED_ARTICLES = [
  {
    title: 'Building a portfolio',
    url: 'https://dev.to/octocat/building-a-portfolio',
    publishedAt: '2026-11-20T10:00:00+00:00',
    summary: 'A short introduction to the stack.',
    tags: ['dotnet', 'angular'],
  },
  {
    title: 'Caching GitHub responses',
    url: 'https://dev.to/octocat/caching-github-responses',
    publishedAt: '2026-10-02T09:00:00+00:00',
    summary: null,
    tags: [],
  },
];

test.describe('articles feed', () => {
  test('is reachable from the header and lists the latest articles with external links', async ({
    page,
  }) => {
    await page.route('**/api/projects', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );
    await page.route('**/api/articles', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(STUBBED_ARTICLES),
      }),
    );
    await page.goto('/');

    await page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name: 'Articles' }).click();

    await expect(page).toHaveURL(/\/articles$/);
    await expect(page.getByRole('heading', { level: 1, name: 'Articles' })).toBeVisible();
    const articleCards = page.getByRole('list', { name: 'Latest articles' }).getByRole('article');
    await expect(articleCards).toHaveCount(2);
    await expect(articleCards.first()).toContainText('A short introduction to the stack.');
    await expect(
      articleCards.first().getByRole('list', { name: 'Tags' }).getByRole('listitem'),
    ).toHaveText(['dotnet', 'angular']);
    const firstArticleLink = articleCards.first().getByRole('link');
    await expect(firstArticleLink).toHaveAttribute('href', 'https://dev.to/octocat/building-a-portfolio');
    await expect(firstArticleLink).toHaveAttribute('target', '_blank');
    await expect(firstArticleLink).toHaveAttribute('rel', 'noopener noreferrer');
  });

  test('shows loading skeletons until the articles arrive', async ({ page }) => {
    let releaseArticlesResponse: () => void = () => undefined;
    const articlesResponseReleased = new Promise<void>((resolve) => {
      releaseArticlesResponse = resolve;
    });
    await page.route('**/api/articles', async (route) => {
      await articlesResponseReleased;
      await route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(STUBBED_ARTICLES),
      });
    });

    await page.goto('/articles');

    await expect(page.getByRole('status').filter({ hasText: 'Loading articles' })).toBeAttached();

    releaseArticlesResponse();

    await expect(page.getByRole('article')).toHaveCount(2);
  });

  test('shows the empty state when the feed has no articles', async ({ page }) => {
    await page.route('**/api/articles', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );

    await page.goto('/articles');

    await expect(page.getByRole('heading', { name: 'No articles yet' })).toBeVisible();
  });

  test('shows a friendly error state and recovers after retrying', async ({ page }) => {
    let numberOfRequests = 0;
    await page.route('**/api/articles', (route) => {
      numberOfRequests += 1;
      return numberOfRequests === 1
        ? route.fulfill({ status: 503, contentType: 'application/problem+json', body: '{}' })
        : route.fulfill({
            status: 200,
            contentType: 'application/json',
            body: JSON.stringify(STUBBED_ARTICLES),
          });
    });

    await page.goto('/articles');

    const errorAlert = page.getByRole('alert');
    await expect(errorAlert).toContainText('Articles are unavailable');
    await errorAlert.getByRole('button', { name: 'Try again' }).click();
    await expect(page.getByRole('alert')).toHaveCount(0);
    await expect(page.getByRole('article')).toHaveCount(2);
  });
});
