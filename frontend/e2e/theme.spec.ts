import { Page, expect, test } from '@playwright/test';

const DARKEST_LIGHT_BACKGROUND_BRIGHTNESS = 200;
const BRIGHTEST_DARK_BACKGROUND_BRIGHTNESS = 60;

async function stubEmptyProjects(page: Page): Promise<void> {
  await page.route('**/api/projects', (route) =>
    route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
  );
}

async function readBackgroundBrightness(page: Page): Promise<number> {
  const backgroundColor = await page.evaluate(
    () => getComputedStyle(document.body).backgroundColor,
  );
  const channels = (backgroundColor.match(/\d+/g) ?? []).slice(0, 3).map(Number);
  return channels.reduce((total, channel) => total + channel, 0) / channels.length;
}

async function expectDarkBackground(page: Page): Promise<void> {
  await expect
    .poll(() => readBackgroundBrightness(page))
    .toBeLessThan(BRIGHTEST_DARK_BACKGROUND_BRIGHTNESS);
}

async function expectLightBackground(page: Page): Promise<void> {
  await expect
    .poll(() => readBackgroundBrightness(page))
    .toBeGreaterThan(DARKEST_LIGHT_BACKGROUND_BRIGHTNESS);
}

test.describe('light and dark theme', () => {
  test('follows a dark system preference without a manual choice', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'dark' });
    await stubEmptyProjects(page);

    await page.goto('/projects');

    await expectDarkBackground(page);
    await expect(page.locator('html')).not.toHaveAttribute('data-theme', /.*/);
    await expect(page.getByRole('button', { name: 'Switch to light theme' })).toBeVisible();
  });

  test('follows a light system preference by default', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'light' });
    await stubEmptyProjects(page);

    await page.goto('/projects');

    await expectLightBackground(page);
  });

  test('toggles manually, overrides the system and persists across reloads without a flash', async ({
    page,
  }) => {
    await page.emulateMedia({ colorScheme: 'light' });
    await stubEmptyProjects(page);
    await page.goto('/projects');

    await page.getByRole('button', { name: 'Switch to dark theme' }).click();

    await expectDarkBackground(page);
    await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');

    await page.reload({ waitUntil: 'commit' });
    const themeBeforeApplicationStarts = await page.evaluate(() =>
      document.documentElement.getAttribute('data-theme'),
    );

    expect(themeBeforeApplicationStarts).toBe('dark');
    await expect(page.getByRole('button', { name: 'Switch to light theme' })).toBeVisible();
    await expectDarkBackground(page);
  });

  test('the toggle is reachable and operable with the keyboard', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'light' });
    await stubEmptyProjects(page);
    await page.goto('/projects');

    await page.getByRole('button', { name: 'Switch to dark theme' }).focus();
    await page.keyboard.press('Enter');

    await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');
  });
});
