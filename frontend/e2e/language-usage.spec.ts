import { expect, test } from '@playwright/test';

const STUBBED_SKILL_CATEGORIES = [
  { category: 'Backend', skills: [{ name: 'C#', iconIdentifier: 'csharp' }] },
];

test.describe('github language usage on the skills page', () => {
  test.beforeEach(async ({ page }) => {
    await page.route('**/api/skills', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(STUBBED_SKILL_CATEGORIES),
      }),
    );
  });

  test('shows language percentages next to the curated skills', async ({ page }) => {
    await page.route('**/api/skills/languages', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify([
          { language: 'C#', percentage: 70 },
          { language: 'TypeScript', percentage: 30 },
        ]),
      }),
    );

    await page.goto('/skills');

    await expect(page.getByRole('region', { name: 'Backend' })).toBeVisible();
    const languagesSection = page.getByRole('region', { name: 'Languages on GitHub' });
    await expect(languagesSection.getByRole('listitem')).toHaveText([/C#\s*70\.0%/, /TypeScript\s*30\.0%/]);
  });

  test('keeps the curated skills when language usage is unavailable and recovers on retry', async ({
    page,
  }) => {
    let numberOfLanguageRequests = 0;
    await page.route('**/api/skills/languages', (route) => {
      numberOfLanguageRequests += 1;
      return numberOfLanguageRequests === 1
        ? route.fulfill({ status: 503, contentType: 'application/problem+json', body: '{}' })
        : route.fulfill({
            status: 200,
            contentType: 'application/json',
            body: JSON.stringify([{ language: 'C#', percentage: 100 }]),
          });
    });

    await page.goto('/skills');

    await expect(page.getByRole('region', { name: 'Backend' })).toBeVisible();
    await expect(page.getByText('Language usage is unavailable')).toBeVisible();

    await page.getByRole('button', { name: 'Try again' }).click();

    await expect(page.getByRole('region', { name: 'Languages on GitHub' }).getByRole('listitem')).toHaveText([
      /C#\s*100\.0%/,
    ]);
  });
});
