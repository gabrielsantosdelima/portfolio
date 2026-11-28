import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { createExperienceEntryTestData } from '../testing/experience-entry-test-data';
import { ExperiencePage } from './experience-page';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const EXPERIENCE_ENDPOINT_URL = `${TEST_API_BASE_URL}/experience`;

describe('ExperiencePage', () => {
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ExperiencePage],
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

  function renderPage(): ComponentFixture<ExperiencePage> {
    const pageFixture = TestBed.createComponent(ExperiencePage);
    TestBed.tick();
    return pageFixture;
  }

  async function settle(pageFixture: ComponentFixture<ExperiencePage>): Promise<HTMLElement> {
    await pageFixture.whenStable();
    return pageFixture.nativeElement as HTMLElement;
  }

  it('requests the experience from the configured API base URL', () => {
    renderPage();

    const experienceRequest = httpTestingController.expectOne(EXPERIENCE_ENDPOINT_URL);

    expect(experienceRequest.request.method).toBe('GET');
    experienceRequest.flush([]);
  });

  it('shows a loading status while the request is in progress', () => {
    const pageFixture = renderPage();
    pageFixture.detectChanges();

    expect(
      (pageFixture.nativeElement as HTMLElement)
        .querySelector('[role="status"]')
        ?.getAttribute('aria-busy'),
    ).toBe('true');

    httpTestingController.expectOne(EXPERIENCE_ENDPOINT_URL).flush([]);
  });

  it('renders the timeline once loaded', async () => {
    const pageFixture = renderPage();
    httpTestingController
      .expectOne(EXPERIENCE_ENDPOINT_URL)
      .flush([createExperienceEntryTestData({ title: 'Engineer' })]);

    const renderedPage = await settle(pageFixture);

    expect(renderedPage.querySelector('app-experience-timeline')).not.toBeNull();
    expect(renderedPage.querySelector('.experience-entry-title')?.textContent).toBe('Engineer');
  });

  it('shows the empty state when there are no entries', async () => {
    const pageFixture = renderPage();
    httpTestingController.expectOne(EXPERIENCE_ENDPOINT_URL).flush([]);

    const renderedPage = await settle(pageFixture);

    expect(renderedPage.textContent).toContain('Nothing here yet');
    expect(renderedPage.querySelector('app-experience-timeline')).toBeNull();
  });

  it('shows the error state and recovers on retry', async () => {
    const pageFixture = renderPage();
    httpTestingController
      .expectOne(EXPERIENCE_ENDPOINT_URL)
      .flush(null, { status: 503, statusText: 'Service Unavailable' });
    const renderedPageAfterFailure = await settle(pageFixture);

    expect(renderedPageAfterFailure.querySelector('[role="alert"]')?.textContent).toContain(
      'Experience is unavailable',
    );

    renderedPageAfterFailure.querySelector<HTMLButtonElement>('[role="alert"] button')?.click();
    TestBed.tick();
    httpTestingController.expectOne(EXPERIENCE_ENDPOINT_URL).flush([createExperienceEntryTestData()]);
    const renderedPageAfterRetry = await settle(pageFixture);

    expect(renderedPageAfterRetry.querySelector('[role="alert"]')).toBeNull();
    expect(renderedPageAfterRetry.querySelector('app-experience-timeline')).not.toBeNull();
  });
});
