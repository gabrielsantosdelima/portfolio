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
      'ASP.NET Core',
      'C#',
    ]);
    await expect(page.getByRole('region', { name: 'Frontend' }).getByRole('listitem')).toHaveText([
      'Angular',
    ]);
  });

  test('orders skills alphabetically in English and Portuguese', async ({ page }) => {
    await page.route(SKILLS_API_ROUTE_PATTERN, (route) =>
      fulfillWithSkillCategories(route, [
        {
          category: 'Practices',
          skills: [
            { name: 'Scrum', iconIdentifier: 'scrum' },
            { name: 'Redis', iconIdentifier: 'redis' },
            { name: 'Álgebra', iconIdentifier: 'algebra' },
            { name: 'Azure', iconIdentifier: 'azure' },
            { name: 'Kanban', iconIdentifier: 'kanban' },
          ],
        },
      ]),
    );
    const expectedOrder = ['Álgebra', 'Azure', 'Kanban', 'Redis', 'Scrum'];
    const practicesSkills = page.getByRole('region', { name: 'Practices' }).getByRole('listitem');

    await openSkillsPage(page);
    await expect(practicesSkills).toHaveText(expectedOrder);

    await page.getByRole('button', { name: 'Português (Brasil)' }).click();

    await expect(page.locator('html')).toHaveAttribute('lang', 'pt-BR');
    await expect(practicesSkills).toHaveText(expectedOrder);
  });

  test('places each category on a block of its own color', async ({ page }) => {
    await page.route(SKILLS_API_ROUTE_PATTERN, (route) =>
      fulfillWithSkillCategories(route, STUBBED_SKILL_CATEGORIES),
    );

    await openSkillsPage(page);

    const readBlockColor = (category: string) =>
      page
        .getByRole('region', { name: category })
        .evaluate((block) => getComputedStyle(block).backgroundColor);
    expect(await readBlockColor('Backend')).not.toBe(await readBlockColor('Frontend'));
  });

  test('labels the backend subgroups in English and Portuguese', async ({ page }) => {
    await page.route(SKILLS_API_ROUTE_PATTERN, (route) =>
      fulfillWithSkillCategories(route, [
        {
          category: 'Backend',
          skills: [
            { name: 'C#', iconIdentifier: 'csharp', subcategory: '.NET' },
            { name: 'CQRS', iconIdentifier: 'cqrs', subcategory: 'Architecture' },
            { name: 'RabbitMQ', iconIdentifier: 'rabbitmq', subcategory: 'Messaging' },
          ],
        },
      ]),
    );
    const subgroupHeadings = page.getByRole('region', { name: 'Backend' }).getByRole('heading', { level: 3 });

    await openSkillsPage(page);
    await expect(subgroupHeadings).toHaveText(['.NET', 'Architecture', 'Messaging']);

    await page.getByRole('button', { name: 'Português (Brasil)' }).click();

    await expect(subgroupHeadings).toHaveText(['.NET', 'Arquitetura', 'Mensageria']);
  });

  test('brings forward the skills used at the chosen employer', async ({ page }) => {
    await page.route(SKILLS_API_ROUTE_PATTERN, (route) =>
      fulfillWithSkillCategories(route, STUBBED_SKILL_CATEGORIES),
    );
    await page.route('**/api/resume/employer-skills', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify([{ organization: 'Acme', skillNames: ['C#'] }]),
      }),
    );
    await openSkillsPage(page);
    const backendSkills = page.getByRole('region', { name: 'Backend' }).getByRole('listitem');
    await expect(backendSkills).toHaveText(['ASP.NET Core', 'C#']);

    await page.getByRole('button', { name: 'Acme' }).click();

    await expect(backendSkills).toHaveText(['C#', 'ASP.NET Core']);
    await expect(page.getByRole('button', { name: 'C#' })).toHaveAttribute('aria-current', 'true');
    await expect(page.getByText('1 of these used at Acme')).toBeVisible();
    await expect(page.getByRole('button', { name: 'ASP.NET Core' })).toHaveCSS('opacity', '0.65');

    await page.getByRole('button', { name: 'All', exact: true }).click();

    await expect(backendSkills).toHaveText(['ASP.NET Core', 'C#']);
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

test('a skill keeps reacting to hover and stays highlighted once clicked', async ({ page }) => {
  await page.route(SKILLS_API_ROUTE_PATTERN, (route) =>
    fulfillWithSkillCategories(route, STUBBED_SKILL_CATEGORIES),
  );
  await page.goto('/skills');
  const skillButton = page.getByRole('button', { name: 'Angular' });

  await skillButton.click();

  await expect(skillButton).toHaveAttribute('aria-pressed', 'true');
  await expect(skillButton).toHaveCSS('scale', '1.14');
});
