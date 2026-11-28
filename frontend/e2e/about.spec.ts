import { expect, test } from '@playwright/test';

const STUBBED_ABOUT = {
  name: 'Gabriel Lima',
  headline: 'Software developer',
  location: 'Lisbon, Portugal',
  bioParagraphs: ['First paragraph about me.', 'Second paragraph about my work.'],
  photoPath: '/images/profile-placeholder.svg',
  photoAltText: 'Gabriel at his desk',
};

test.describe('about section', () => {
  test('is reachable from the header and shows the photo with alt text and the bio', async ({
    page,
  }) => {
    await page.route('**/api/projects', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );
    await page.route('**/api/about', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(STUBBED_ABOUT),
      }),
    );
    await page.goto('/');

    await page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name: 'About' }).click();

    await expect(page).toHaveURL(/\/about$/);
    await expect(page.getByRole('heading', { level: 1, name: 'About' })).toBeVisible();
    await expect(page.getByRole('heading', { level: 2, name: 'Gabriel Lima' })).toBeVisible();
    await expect(page.getByText('First paragraph about me.')).toBeVisible();
    await expect(page.getByText('Second paragraph about my work.')).toBeVisible();
    const photo = page.getByRole('img', { name: 'Gabriel at his desk' });
    await expect(photo).toBeVisible();
    const hasPhotoLoaded = await photo.evaluate(
      (photoElement) => (photoElement as HTMLImageElement).naturalWidth > 0,
    );
    expect(hasPhotoLoaded).toBe(true);
  });

  test('shows a friendly error state and recovers after retrying', async ({ page }) => {
    let numberOfRequests = 0;
    await page.route('**/api/about', (route) => {
      numberOfRequests += 1;
      return numberOfRequests === 1
        ? route.fulfill({ status: 503, contentType: 'application/problem+json', body: '{}' })
        : route.fulfill({
            status: 200,
            contentType: 'application/json',
            body: JSON.stringify(STUBBED_ABOUT),
          });
    });

    await page.goto('/about');

    const errorAlert = page.getByRole('alert');
    await expect(errorAlert).toContainText('About is unavailable');
    await errorAlert.getByRole('button', { name: 'Try again' }).click();
    await expect(page.getByRole('alert')).toHaveCount(0);
    await expect(page.getByRole('heading', { level: 2, name: 'Gabriel Lima' })).toBeVisible();
  });
});

test.describe('about portrait', () => {
  for (const colorScheme of ['light', 'dark'] as const) {
    test(`shows the real portrait as a loaded square in the ${colorScheme} theme`, async ({
      browser,
    }) => {
      const context = await browser.newContext({ colorScheme });
      const page = await context.newPage();
      await page.route('**/api/about', (route) =>
        route.fulfill({
          status: 200,
          contentType: 'application/json',
          body: JSON.stringify({
            ...STUBBED_ABOUT,
            headline: 'Software Engineer',
            location: 'Manaus, Brazil',
            photoPath: '/images/gabriel-lima-portrait.jpg',
            photoAltText: 'Portrait of Gabriel Lima, head and shoulders.',
          }),
        }),
      );

      await page.goto('/about');

      const portrait = page.getByRole('img', { name: /Portrait of Gabriel Lima/ });
      await expect(portrait).toBeVisible();
      await expect
        .poll(() => portrait.evaluate((portraitElement) => (portraitElement as HTMLImageElement).naturalWidth))
        .toBeGreaterThan(0);
      const renderedBox = await portrait.boundingBox();
      expect(Math.abs((renderedBox?.width ?? 0) - (renderedBox?.height ?? 1))).toBeLessThan(1);
      await expect(page.getByText('Software Engineer · Manaus, Brazil')).toBeVisible();
      await context.close();
    });
  }
});
