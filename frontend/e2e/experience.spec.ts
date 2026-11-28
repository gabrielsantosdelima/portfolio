import { expect, test } from '@playwright/test';

const STUBBED_EXPERIENCE = [
  {
    kind: 'work',
    title: 'Software Engineer',
    organization: 'Acme',
    location: 'Lisbon',
    startDate: '2022-05-01',
    endDate: null,
    isCurrent: true,
    summary: 'Built internal tools',
    highlights: ['Shipped the billing rewrite'],
  },
  {
    kind: 'education',
    title: 'BSc Computer Science',
    organization: 'Some University',
    location: null,
    startDate: '2017-02-01',
    endDate: '2020-12-01',
    isCurrent: false,
    summary: null,
    highlights: [],
  },
];

test.describe('experience timeline', () => {
  test('is reachable from the header navigation and groups work and education', async ({ page }) => {
    await page.route('**/api/projects', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );
    await page.route('**/api/experience', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(STUBBED_EXPERIENCE),
      }),
    );
    await page.goto('/');

    await page.getByRole('navigation', { name: 'Main' }).getByRole('link', { name: 'Experience' }).click();

    await expect(page).toHaveURL(/\/experience$/);
    await expect(page.getByRole('heading', { level: 1, name: 'Experience' })).toBeVisible();
    await expect(page.getByRole('heading', { level: 2 })).toHaveText(['Work', 'Education']);
    const workEntry = page.getByRole('region', { name: 'Work' }).getByRole('listitem').first();
    await expect(workEntry).toContainText('Software Engineer');
    await expect(workEntry).toContainText('Acme, Lisbon');
    await expect(workEntry).toContainText('May 2022');
    await expect(workEntry).toContainText('Present');
    await expect(workEntry).toContainText('Shipped the billing rewrite');
    const educationEntry = page.getByRole('region', { name: 'Education' }).getByRole('listitem').first();
    await expect(educationEntry).toContainText('2017');
    await expect(educationEntry).toContainText('2020');
    await expect(educationEntry).not.toContainText('Feb');
    await expect(educationEntry).not.toContainText('Dec');
  });

  test('shows a friendly error state and recovers after retrying', async ({ page }) => {
    let numberOfRequests = 0;
    await page.route('**/api/experience', (route) => {
      numberOfRequests += 1;
      return numberOfRequests === 1
        ? route.fulfill({ status: 503, contentType: 'application/problem+json', body: '{}' })
        : route.fulfill({
            status: 200,
            contentType: 'application/json',
            body: JSON.stringify(STUBBED_EXPERIENCE),
          });
    });

    await page.goto('/experience');

    const errorAlert = page.getByRole('alert');
    await expect(errorAlert).toContainText('Experience is unavailable');
    await errorAlert.getByRole('button', { name: 'Try again' }).click();
    await expect(page.getByRole('alert')).toHaveCount(0);
    await expect(page.getByRole('heading', { level: 2 })).toHaveText(['Work', 'Education']);
  });

  test('shows the empty state when there are no entries', async ({ page }) => {
    await page.route('**/api/experience', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );

    await page.goto('/experience');

    await expect(page.getByRole('heading', { name: 'Nothing here yet' })).toBeVisible();
  });
});
