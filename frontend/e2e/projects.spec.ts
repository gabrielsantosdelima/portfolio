import { expect, Page, Route, test } from '@playwright/test';

const PROJECTS_API_ROUTE_PATTERN = '**/api/projects';

const STUBBED_PROJECTS = [
  {
    name: 'portfolio',
    description: 'Personal portfolio built with ASP.NET Core and Angular',
    primaryLanguage: 'TypeScript',
    topics: ['angular', 'dotnet'],
    starCount: 12,
    lastPushedAt: '2026-11-20T10:00:00Z',
    repositoryUrl: 'https://github.com/octocat/portfolio',
    homepageUrl: 'https://octocat.dev',
  },
  {
    name: 'task-tracker',
    description: null,
    primaryLanguage: 'C#',
    topics: [],
    starCount: 1,
    lastPushedAt: '2026-09-02T08:30:00Z',
    repositoryUrl: 'https://github.com/octocat/task-tracker',
    homepageUrl: null,
  },
];

const SERVICE_UNAVAILABLE_PROBLEM = {
  type: 'https://tools.ietf.org/html/rfc9110#section-15.6.4',
  title: 'Service unavailable',
  status: 503,
  detail: 'The projects source is temporarily unavailable. Please try again later.',
  errorCode: 'Projects.SourceUnavailable',
};

function fulfillWithProjects(route: Route, projects: readonly unknown[]): Promise<void> {
  return route.fulfill({
    status: 200,
    contentType: 'application/json',
    body: JSON.stringify(projects),
  });
}

function fulfillWithServiceUnavailable(route: Route): Promise<void> {
  return route.fulfill({
    status: 503,
    contentType: 'application/problem+json',
    body: JSON.stringify(SERVICE_UNAVAILABLE_PROBLEM),
  });
}

async function openProjectsPage(page: Page): Promise<void> {
  await page.goto('/projects');
  await expect(page.getByRole('heading', { level: 1, name: 'Projects' })).toBeVisible();
}

test.describe('projects listing', () => {
  test('root path redirects to the projects page', async ({ page }) => {
    await page.route(PROJECTS_API_ROUTE_PATTERN, (route) =>
      fulfillWithProjects(route, STUBBED_PROJECTS),
    );

    await page.goto('/');

    await expect(page).toHaveURL(/\/projects$/);
    await expect(page.getByRole('heading', { level: 1, name: 'Projects' })).toBeVisible();
  });

  test('shows a card for each project with its details and links', async ({ page }) => {
    await page.route(PROJECTS_API_ROUTE_PATTERN, (route) =>
      fulfillWithProjects(route, STUBBED_PROJECTS),
    );

    await openProjectsPage(page);

    const projectCards = page.getByRole('list', { name: 'Projects' }).getByRole('article');
    await expect(projectCards).toHaveCount(2);
    await expect(projectCards.getByRole('heading', { level: 2 })).toHaveText([
      'portfolio',
      'task-tracker',
    ]);

    const portfolioCard = projectCards.filter({ hasText: 'portfolio' }).first();
    await expect(portfolioCard).toContainText(
      'Personal portfolio built with ASP.NET Core and Angular',
    );
    await expect(portfolioCard).toContainText('TypeScript');
    await expect(
      portfolioCard.getByRole('list', { name: 'Topics' }).getByRole('listitem'),
    ).toHaveText(['angular', 'dotnet']);
    await expect(portfolioCard.getByLabel('12 stars')).toBeVisible();
    await expect(portfolioCard.locator('time')).toHaveAttribute('datetime', '2026-11-20T10:00:00Z');

    const repositoryLink = portfolioCard.getByRole('link', { name: /Repository/ });
    await expect(repositoryLink).toHaveAttribute('href', 'https://github.com/octocat/portfolio');
    await expect(repositoryLink).toHaveAttribute('target', '_blank');
    await expect(repositoryLink).toHaveAttribute('rel', 'noopener noreferrer');
    await expect(portfolioCard.getByRole('link', { name: /Live demo/ })).toHaveAttribute(
      'href',
      'https://octocat.dev',
    );

    const taskTrackerCard = projectCards.filter({ hasText: 'task-tracker' });
    await expect(taskTrackerCard.getByRole('link', { name: /Live demo/ })).toHaveCount(0);
  });

  test('shows loading skeletons until the projects arrive', async ({ page }) => {
    let releaseProjectsResponse: () => void = () => undefined;
    const projectsResponseReleased = new Promise<void>((resolve) => {
      releaseProjectsResponse = resolve;
    });
    await page.route(PROJECTS_API_ROUTE_PATTERN, async (route) => {
      await projectsResponseReleased;
      await fulfillWithProjects(route, STUBBED_PROJECTS);
    });

    await openProjectsPage(page);

    await expect(page.getByRole('status').filter({ hasText: 'Loading projects' })).toBeAttached();
    await expect(page.getByTestId('project-card-skeleton').first()).toBeVisible();

    releaseProjectsResponse();

    await expect(page.getByTestId('project-card-skeleton')).toHaveCount(0);
    await expect(page.getByRole('article')).toHaveCount(2);
  });

  test('shows the empty state when there are no projects', async ({ page }) => {
    await page.route(PROJECTS_API_ROUTE_PATTERN, (route) => fulfillWithProjects(route, []));

    await openProjectsPage(page);

    await expect(page.getByRole('heading', { name: 'No projects yet' })).toBeVisible();
    await expect(page.getByRole('article')).toHaveCount(0);
  });

  test('shows a friendly error state and recovers after retrying', async ({ page }) => {
    let numberOfProjectsRequests = 0;
    await page.route(PROJECTS_API_ROUTE_PATTERN, (route) => {
      numberOfProjectsRequests += 1;
      return numberOfProjectsRequests === 1
        ? fulfillWithServiceUnavailable(route)
        : fulfillWithProjects(route, STUBBED_PROJECTS);
    });

    await openProjectsPage(page);

    const errorAlert = page.getByRole('alert');
    await expect(errorAlert).toContainText('Projects are unavailable');
    await expect(errorAlert).toContainText("We couldn't load the projects right now");

    await errorAlert.getByRole('button', { name: 'Try again' }).click();

    await expect(page.getByRole('alert')).toHaveCount(0);
    await expect(page.getByRole('article')).toHaveCount(2);
  });
});
