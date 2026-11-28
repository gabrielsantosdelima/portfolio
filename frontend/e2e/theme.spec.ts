import { Page, expect, test } from '@playwright/test';

const DARK_BACKGROUND = 'rgb(20, 19, 15)';
const LIGHT_BACKGROUND = 'rgb(246, 243, 238)';

async function stubEmptyProjects(page: Page): Promise<void> {
  await page.route('**/api/projects', (route) =>
    route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
  );
}

async function readBackgroundColor(page: Page): Promise<string> {
  return page.evaluate(() => getComputedStyle(document.body).backgroundColor);
}

test.describe('light and dark theme', () => {
  test('follows a dark system preference without a manual choice', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'dark' });
    await stubEmptyProjects(page);

    await page.goto('/projects');

    expect(await readBackgroundColor(page)).toBe(DARK_BACKGROUND);
    await expect(page.locator('html')).not.toHaveAttribute('data-theme', /.*/);
    await expect(page.getByRole('button', { name: 'Switch to light theme' })).toBeVisible();
  });

  test('follows a light system preference by default', async ({ page }) => {
    await page.emulateMedia({ colorScheme: 'light' });
    await stubEmptyProjects(page);

    await page.goto('/projects');

    expect(await readBackgroundColor(page)).toBe(LIGHT_BACKGROUND);
  });

  test('toggles manually, overrides the system and persists across reloads without a flash', async ({
    page,
  }) => {
    await page.emulateMedia({ colorScheme: 'light' });
    await stubEmptyProjects(page);
    await page.goto('/projects');

    await page.getByRole('button', { name: 'Switch to dark theme' }).click();

    expect(await readBackgroundColor(page)).toBe(DARK_BACKGROUND);
    await expect(page.locator('html')).toHaveAttribute('data-theme', 'dark');

    await page.reload({ waitUntil: 'commit' });
    const themeBeforeApplicationStarts = await page.evaluate(() =>
      document.documentElement.getAttribute('data-theme'),
    );

    expect(themeBeforeApplicationStarts).toBe('dark');
    await expect(page.getByRole('button', { name: 'Switch to light theme' })).toBeVisible();
    expect(await readBackgroundColor(page)).toBe(DARK_BACKGROUND);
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
