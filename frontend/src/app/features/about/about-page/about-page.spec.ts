import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { createAboutProfileTestData } from '../testing/about-profile-test-data';
import { AboutPage } from './about-page';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const ABOUT_ENDPOINT_URL = `${TEST_API_BASE_URL}/about`;

describe('AboutPage', () => {
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [AboutPage],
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

  function renderPage(): ComponentFixture<AboutPage> {
    const pageFixture = TestBed.createComponent(AboutPage);
    TestBed.tick();
    return pageFixture;
  }

  async function settle(pageFixture: ComponentFixture<AboutPage>): Promise<HTMLElement> {
    await pageFixture.whenStable();
    return pageFixture.nativeElement as HTMLElement;
  }

  it('requests the about profile from the configured API base URL', () => {
    renderPage();

    const request = httpTestingController.expectOne(ABOUT_ENDPOINT_URL);

    expect(request.request.method).toBe('GET');
    request.flush(createAboutProfileTestData());
  });

  it('shows a loading status while the request is in progress', () => {
    const pageFixture = renderPage();
    pageFixture.detectChanges();

    expect(
      (pageFixture.nativeElement as HTMLElement)
        .querySelector('[role="status"]')
        ?.getAttribute('aria-busy'),
    ).toBe('true');

    httpTestingController.expectOne(ABOUT_ENDPOINT_URL).flush(createAboutProfileTestData());
  });

  it('renders the profile once loaded', async () => {
    const pageFixture = renderPage();
    httpTestingController.expectOne(ABOUT_ENDPOINT_URL).flush(createAboutProfileTestData());

    const renderedPage = await settle(pageFixture);

    expect(renderedPage.querySelector('app-about-profile-card h2')?.textContent?.trim()).toBe(
      'Gabriel Lima',
    );
    expect(renderedPage.querySelector('img')?.getAttribute('alt')).toBe('Gabriel at his desk');
  });

  it('shows the error state and recovers on retry', async () => {
    const pageFixture = renderPage();
    httpTestingController
      .expectOne(ABOUT_ENDPOINT_URL)
      .flush(null, { status: 503, statusText: 'Service Unavailable' });
    const renderedPageAfterFailure = await settle(pageFixture);

    expect(renderedPageAfterFailure.querySelector('[role="alert"]')?.textContent).toContain(
      'About is unavailable',
    );

    renderedPageAfterFailure.querySelector<HTMLButtonElement>('[role="alert"] button')?.click();
    TestBed.tick();
    httpTestingController.expectOne(ABOUT_ENDPOINT_URL).flush(createAboutProfileTestData());
    const renderedPageAfterRetry = await settle(pageFixture);

    expect(renderedPageAfterRetry.querySelector('[role="alert"]')).toBeNull();
    expect(renderedPageAfterRetry.querySelector('app-about-profile-card')).not.toBeNull();
  });
});
