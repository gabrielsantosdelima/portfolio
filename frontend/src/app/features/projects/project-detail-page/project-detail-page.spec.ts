import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { ProjectDetailPage } from './project-detail-page';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const README_ENDPOINT_URL = `${TEST_API_BASE_URL}/projects/portfolio/readme`;

describe('ProjectDetailPage', () => {
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ProjectDetailPage],
      providers: [
        provideRouter([]),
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

  function renderDetailPage(): ComponentFixture<ProjectDetailPage> {
    const detailFixture = TestBed.createComponent(ProjectDetailPage);
    detailFixture.componentRef.setInput('repositoryName', 'portfolio');
    TestBed.tick();
    return detailFixture;
  }

  async function settle(detailFixture: ComponentFixture<ProjectDetailPage>): Promise<HTMLElement> {
    await detailFixture.whenStable();
    return detailFixture.nativeElement as HTMLElement;
  }

  it('requests the readme of the routed repository', () => {
    renderDetailPage();

    const readmeRequest = httpTestingController.expectOne(README_ENDPOINT_URL);

    expect(readmeRequest.request.method).toBe('GET');
    readmeRequest.flush(null, { status: 503, statusText: 'Service Unavailable' });
  });

  it('shows a loading status while the readme is requested', () => {
    const detailFixture = renderDetailPage();
    detailFixture.detectChanges();

    expect(
      (detailFixture.nativeElement as HTMLElement)
        .querySelector('[role="status"]')
        ?.getAttribute('aria-busy'),
    ).toBe('true');

    httpTestingController.expectOne(README_ENDPOINT_URL).flush(null, { status: 503, statusText: '' });
  });

  it('renders the project header and readme once loaded', async () => {
    const detailFixture = renderDetailPage();
    httpTestingController.expectOne(README_ENDPOINT_URL).flush({
      name: 'portfolio',
      description: 'Personal site',
      repositoryUrl: 'https://github.com/octocat/portfolio',
      homepageUrl: null,
      readmeHtml: '<h2>Setup</h2><p>Run it.</p>',
    });

    const renderedPage = await settle(detailFixture);

    expect(renderedPage.querySelector('h1')?.textContent?.trim()).toBe('portfolio');
    expect(renderedPage.textContent).toContain('Personal site');
    expect(renderedPage.querySelector('app-readme-content h2')?.textContent).toBe('Setup');
    const repositoryLink = renderedPage.querySelector<HTMLAnchorElement>('a[target="_blank"]');
    expect(repositoryLink?.getAttribute('rel')).toBe('noopener noreferrer');
  });

  it('shows a not-found state when the backend responds with 404', async () => {
    const detailFixture = renderDetailPage();
    httpTestingController
      .expectOne(README_ENDPOINT_URL)
      .flush({ title: 'Not found' }, { status: 404, statusText: 'Not Found' });

    const renderedPage = await settle(detailFixture);

    expect(renderedPage.querySelector('h1')?.textContent).toContain('Project not found');
    expect(renderedPage.querySelector('[role="alert"]')).toBeNull();
  });

  it('shows an error state with retry when the backend is unavailable', async () => {
    const detailFixture = renderDetailPage();
    httpTestingController
      .expectOne(README_ENDPOINT_URL)
      .flush(null, { status: 503, statusText: 'Service Unavailable' });
    const renderedPageAfterFailure = await settle(detailFixture);

    expect(renderedPageAfterFailure.querySelector('[role="alert"]')?.textContent).toContain(
      'README is unavailable',
    );

    renderedPageAfterFailure.querySelector<HTMLButtonElement>('[role="alert"] button')?.click();
    TestBed.tick();
    httpTestingController.expectOne(README_ENDPOINT_URL).flush({
      name: 'portfolio',
      description: null,
      repositoryUrl: 'https://github.com/octocat/portfolio',
      homepageUrl: null,
      readmeHtml: '<p>Back</p>',
    });
    const renderedPageAfterRetry = await settle(detailFixture);

    expect(renderedPageAfterRetry.querySelector('[role="alert"]')).toBeNull();
    expect(renderedPageAfterRetry.querySelector('app-readme-content p')?.textContent).toBe('Back');
  });
});
