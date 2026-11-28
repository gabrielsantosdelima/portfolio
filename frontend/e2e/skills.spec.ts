import { expect, Page, Route, test } from '@playwright/test';

const SKILLS_API_ROUTE_PATTERN = '**/api/skills';

const STUBBED_SKILL_CATEGORIES = [
  {
    category: 'Backend',
    skills: [
      { name: 'C#', iconIdentifier: 'csharp' },
      { name: 'ASP.NET Core', iconIdentifier: 'aspnetcore' },
    ],
  },
  {
    category: 'Frontend',
    skills: [{ name: 'Angular', iconIdentifier: 'angular' }],
  },
];

const SERVICE_UNAVAILABLE_PROBLEM = {
  title: 'Service unavailable',
  status: 503,
};

function fulfillWithSkillCategories(
  route: Route,
  skillCategories: readonly unknown[],
): Promise<void> {
  return route.fulfill({
    status: 200,
    contentType: 'application/json',
    body: JSON.stringify(skillCategories),
  });
}

async function openSkillsPage(page: Page): Promise<void> {
  await page.goto('/skills');
  await expect(page.getByRole('heading', { level: 1, name: 'Skills' })).toBeVisible();
}

test.describe('skills listing', () => {
  test('shows skills grouped under a heading per category', async ({ page }) => {
    await page.route(SKILLS_API_ROUTE_PATTERN, (route) =>
      fulfillWithSkillCategories(route, STUBBED_SKILL_CATEGORIES),
    );

    await openSkillsPage(page);

    await expect(page.getByRole('heading', { level: 2 })).toHaveText(['Backend', 'Frontend']);
    await expect(page.getByRole('region', { name: 'Backend' }).getByRole('listitem')).toHaveText([
      'C#',
      'ASP.NET Core',
    ]);
    await expect(page.getByRole('region', { name: 'Frontend' }).getByRole('listitem')).toHaveText([
      'Angular',
    ]);
  });

  test('shows loading skeletons until the skills arrive', async ({ page }) => {
    let releaseSkillsResponse: () => void = () => undefined;
    const skillsResponseReleased = new Promise<void>((resolve) => {
      releaseSkillsResponse = resolve;
    });
    await page.route(SKILLS_API_ROUTE_PATTERN, async (route) => {
      await skillsResponseReleased;
      await fulfillWithSkillCategories(route, STUBBED_SKILL_CATEGORIES);
    });

    await openSkillsPage(page);

    await expect(page.getByRole('status').filter({ hasText: 'Loading skills' })).toBeAttached();
    await expect(page.getByTestId('skill-skeleton').first()).toBeVisible();

    releaseSkillsResponse();

    await expect(page.getByTestId('skill-skeleton')).toHaveCount(0);
    await expect(page.getByRole('heading', { level: 2 })).toHaveCount(2);
  });

  test('shows the empty state when there are no skills', async ({ page }) => {
    await page.route(SKILLS_API_ROUTE_PATTERN, (route) => fulfillWithSkillCategories(route, []));

    await openSkillsPage(page);

    await expect(page.getByRole('heading', { name: 'No skills yet' })).toBeVisible();
  });

  test('shows a friendly error state and recovers after retrying', async ({ page }) => {
    let numberOfSkillsRequests = 0;
    await page.route(SKILLS_API_ROUTE_PATTERN, (route) => {
      numberOfSkillsRequests += 1;
      return numberOfSkillsRequests === 1
        ? route.fulfill({
            status: 503,
            contentType: 'application/problem+json',
            body: JSON.stringify(SERVICE_UNAVAILABLE_PROBLEM),
          })
        : fulfillWithSkillCategories(route, STUBBED_SKILL_CATEGORIES);
    });

    await openSkillsPage(page);

    const errorAlert = page.getByRole('alert');
    await expect(errorAlert).toContainText('Skills are unavailable');

    await errorAlert.getByRole('button', { name: 'Try again' }).click();

    await expect(page.getByRole('alert')).toHaveCount(0);
    await expect(page.getByRole('heading', { level: 2 })).toHaveText(['Backend', 'Frontend']);
  });
});
