import { expect, test } from '@playwright/test';

const ICON_IDENTIFIERS_WITH_ASSETS = [
  'csharp',
  'dotnet',
  'efcore',
  'swagger',
  'rabbitmq',
  'cobol',
  'angular',
  'react',
  'typescript',
  'javascript',
  'rxjs',
  'sass',
  'sqlserver',
  'postgresql',
  'oracle',
  'mongodb',
  'redis',
  'docker',
  'azure',
  'aws',
  'azuredevops',
  'githubactions',
  'git',
  'bicep',
  'opentelemetry',
  'xunit',
  'vitest',
  'playwright',
];

test('every known skill icon asset loads and skills without an icon render only their name', async ({
  page,
}) => {
  await page.route('**/api/skills', (route) =>
    route.fulfill({
      status: 200,
      contentType: 'application/json',
      body: JSON.stringify([
        {
          category: 'Backend',
          skills: [
            ...ICON_IDENTIFIERS_WITH_ASSETS.map((iconIdentifier) => ({
              name: `Skill ${iconIdentifier}`,
              iconIdentifier,
            })),
            { name: 'Domain-Driven Design', iconIdentifier: 'ddd' },
          ],
        },
      ]),
    }),
  );
  await page.route('**/api/skills/languages', (route) =>
    route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
  );

  await page.goto('/skills');
  await expect(page.getByRole('region', { name: 'Backend' })).toBeVisible();
  const iconImages = page.locator('.skill-icon-image');
  await expect(iconImages).toHaveCount(ICON_IDENTIFIERS_WITH_ASSETS.length);
  await page.evaluate(() =>
    Promise.all(
      Array.from(document.querySelectorAll('img.skill-icon-image')).map((image) =>
        (image as HTMLImageElement).decode().catch(() => undefined),
      ),
    ),
  );

  const brokenIconIdentifiers = await page.$$eval('.skill-icon-image', (images) =>
    images
      .filter((image) => (image as HTMLImageElement).naturalWidth === 0)
      .map((image) => image.getAttribute('src')),
  );

  expect(brokenIconIdentifiers).toEqual([]);
  const iconlessCard = page.getByRole('listitem').filter({ hasText: 'Domain-Driven Design' });
  await expect(iconlessCard).toBeVisible();
  await expect(iconlessCard.locator('.skill-icon')).toHaveCount(0);
  await expect(iconlessCard.locator('img')).toHaveCount(0);
});
