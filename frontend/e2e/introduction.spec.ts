import { expect, test } from '@playwright/test';

const STUBBED_HIGHLIGHTS = {
  volumeHighlight: {
    organization: 'Contoso',
    millionsOfDailyTransactions: 7,
    statements: ['Authorized 7 million transactions a day.'],
  },
  improvementHighlights: [
    {
      organization: 'Acme',
      statement: 'Reduced response time from 400ms to 100ms.',
      improvementPercentage: 75,
      beforeMilliseconds: 400,
      afterMilliseconds: 100,
    },
  ],
};

test.beforeEach(async ({ page }) => {
  await page.route('**/api/projects', (route) =>
    route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
  );
  await page.route('**/api/resume/highlights', (route) =>
    route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify(STUBBED_HIGHLIGHTS),
    }),
  );
});

test('the migration control rewrites the code as the visitor drags it', async ({ page }) => {
  await page.emulateMedia({ reducedMotion: 'reduce' });
  await page.goto('/projects');

  const migrationControl = page.getByRole('slider', { name: 'Drag to migrate' });
  await expect(page.getByText('22 of 22 lines on .NET 10')).toBeVisible();

  await migrationControl.fill('0');

  await expect(page.getByText('0 of 22 lines on .NET 10', { exact: true })).toBeVisible();

  await page.getByRole('button', { name: '.NET 10', exact: true }).click();

  await expect(page.getByText('22 of 22 lines on .NET 10')).toBeVisible();
});

test('the introduction headline follows the selected language', async ({ page }) => {
  await page.goto('/projects');
  const introduction = page.getByRole('region', { name: /Introduction|Apresentação/ });
  await expect(introduction).toContainText('I move legacy systems to modern .NET.');

  await page.getByRole('button', { name: 'Português (Brasil)' }).click();

  await expect(introduction).toContainText('Levo sistemas legados para o .NET moderno.');
});

test('shows the measured results read from the resume', async ({ page }) => {
  await page.goto('/projects');

  const measuredResults = page.getByRole('list', { name: 'Measured results' });

  await expect(measuredResults.getByRole('listitem')).toHaveText([
    /7 million\s*credit card transactions a day\s*Authorized/,
    /100 ms\s*down from 400 ms\s*Acme/,
  ]);
});

test('each section takes its own accent color', async ({ page }) => {
  await page.goto('/projects');
  const applicationRoot = page.locator('app-root');
  await expect(applicationRoot).toHaveAttribute('data-section', 'projects');

  await page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name: 'Skills' }).click();

  await expect(applicationRoot).toHaveAttribute('data-section', 'skills');
});
