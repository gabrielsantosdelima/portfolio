import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { createProjectTestData } from '../testing/project-test-data';
import { ProjectsPage } from './projects-page';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const PROJECTS_ENDPOINT_URL = `${TEST_API_BASE_URL}/projects`;

describe('ProjectsPage', () => {
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ProjectsPage],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: TEST_API_BASE_URL },
      ],
    });
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  function renderProjectsPage(): ComponentFixture<ProjectsPage> {
    const projectsPageFixture = TestBed.createComponent(ProjectsPage);
    TestBed.tick();
    return projectsPageFixture;
  }

  async function settle(projectsPageFixture: ComponentFixture<ProjectsPage>): Promise<HTMLElement> {
    await projectsPageFixture.whenStable();
    return projectsPageFixture.nativeElement as HTMLElement;
  }

  it('requests projects from the configured API base URL', () => {
    renderProjectsPage();

    const projectsRequest = httpTestingController.expectOne(PROJECTS_ENDPOINT_URL);

    expect(projectsRequest.request.method).toBe('GET');
    projectsRequest.flush([]);
  });

  it('shows loading skeletons while the projects request is in progress', () => {
    const projectsPageFixture = renderProjectsPage();
    projectsPageFixture.detectChanges();
    const renderedPage = projectsPageFixture.nativeElement as HTMLElement;

    expect(
      renderedPage.querySelectorAll('[data-testid="project-card-skeleton"]').length,
    ).toBeGreaterThan(0);
    expect(renderedPage.querySelector('[role="status"]')?.getAttribute('aria-busy')).toBe('true');

    httpTestingController.expectOne(PROJECTS_ENDPOINT_URL).flush([]);
  });

  it('renders one card per project once loaded', async () => {
    const projectsPageFixture = renderProjectsPage();
    httpTestingController.expectOne(PROJECTS_ENDPOINT_URL).flush([
      createProjectTestData({
        name: 'newest-project',
        repositoryUrl: 'https://github.com/octocat/newest-project',
      }),
      createProjectTestData({
        name: 'older-project',
        repositoryUrl: 'https://github.com/octocat/older-project',
      }),
    ]);

    const renderedPage = await settle(projectsPageFixture);
    const renderedProjectNames = Array.from(
      renderedPage.querySelectorAll('app-project-card h2'),
    ).map((projectNameElement) => projectNameElement.textContent?.trim());

    expect(renderedProjectNames).toEqual(['newest-project', 'older-project']);
    expect(renderedPage.querySelector('[data-testid="project-card-skeleton"]')).toBeNull();
  });

  it('shows the empty state when there are no projects', async () => {
    const projectsPageFixture = renderProjectsPage();
    httpTestingController.expectOne(PROJECTS_ENDPOINT_URL).flush([]);

    const renderedPage = await settle(projectsPageFixture);

    expect(renderedPage.querySelector('app-projects-empty-state')).not.toBeNull();
    expect(renderedPage.querySelector('app-project-card')).toBeNull();
  });

  it('shows the error state when the API responds with a problem', async () => {
    const projectsPageFixture = renderProjectsPage();
    httpTestingController
      .expectOne(PROJECTS_ENDPOINT_URL)
      .flush(
        { title: 'Service unavailable', status: 503 },
        { status: 503, statusText: 'Service Unavailable' },
      );

    const renderedPage = await settle(projectsPageFixture);

    expect(renderedPage.querySelector('[role="alert"]')?.textContent).toContain(
      'Projects are unavailable',
    );
    expect(renderedPage.querySelector('app-project-card')).toBeNull();
  });

  it('requests projects again when retry is clicked after a failure', async () => {
    const projectsPageFixture = renderProjectsPage();
    httpTestingController
      .expectOne(PROJECTS_ENDPOINT_URL)
      .flush(null, { status: 503, statusText: 'Service Unavailable' });
    const renderedPageAfterFailure = await settle(projectsPageFixture);

    renderedPageAfterFailure.querySelector<HTMLButtonElement>('[role="alert"] button')?.click();
    TestBed.tick();
    httpTestingController
      .expectOne(PROJECTS_ENDPOINT_URL)
      .flush([createProjectTestData({ name: 'recovered-project' })]);
    const renderedPageAfterRetry = await settle(projectsPageFixture);

    expect(renderedPageAfterRetry.querySelector('[role="alert"]')).toBeNull();
    expect(renderedPageAfterRetry.querySelector('app-project-card h2')?.textContent?.trim()).toBe(
      'recovered-project',
    );
  });
});
