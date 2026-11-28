import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { createCertificationTestData } from '../testing/certification-test-data';
import { CertificationsPage } from './certifications-page';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const CERTIFICATIONS_ENDPOINT_URL = `${TEST_API_BASE_URL}/certifications`;

describe('CertificationsPage', () => {
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [CertificationsPage],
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

  function renderPage(): ComponentFixture<CertificationsPage> {
    const pageFixture = TestBed.createComponent(CertificationsPage);
    TestBed.tick();
    return pageFixture;
  }

  async function settle(pageFixture: ComponentFixture<CertificationsPage>): Promise<HTMLElement> {
    await pageFixture.whenStable();
    return pageFixture.nativeElement as HTMLElement;
  }

  it('requests certifications from the configured API base URL', () => {
    renderPage();

    const request = httpTestingController.expectOne(CERTIFICATIONS_ENDPOINT_URL);

    expect(request.request.method).toBe('GET');
    request.flush([]);
  });

  it('shows a loading status while the request is in progress', () => {
    const pageFixture = renderPage();
    pageFixture.detectChanges();

    expect(
      (pageFixture.nativeElement as HTMLElement)
        .querySelector('[role="status"]')
        ?.getAttribute('aria-busy'),
    ).toBe('true');

    httpTestingController.expectOne(CERTIFICATIONS_ENDPOINT_URL).flush([]);
  });

  it('renders one card per certification once loaded', async () => {
    const pageFixture = renderPage();
    httpTestingController.expectOne(CERTIFICATIONS_ENDPOINT_URL).flush([
      createCertificationTestData({ name: 'First', verificationUrl: 'https://v.example.com/1' }),
      createCertificationTestData({ name: 'Second', verificationUrl: 'https://v.example.com/2' }),
    ]);

    const renderedPage = await settle(pageFixture);

    expect(Array.from(renderedPage.querySelectorAll('h2')).map((h) => h.textContent?.trim())).toEqual([
      'First',
      'Second',
    ]);
  });

  it('shows the empty state when there are no certifications', async () => {
    const pageFixture = renderPage();
    httpTestingController.expectOne(CERTIFICATIONS_ENDPOINT_URL).flush([]);

    const renderedPage = await settle(pageFixture);

    expect(renderedPage.textContent).toContain('No certifications yet');
    expect(renderedPage.querySelector('app-certification-list')).toBeNull();
  });

  it('shows the error state and recovers on retry', async () => {
    const pageFixture = renderPage();
    httpTestingController
      .expectOne(CERTIFICATIONS_ENDPOINT_URL)
      .flush(null, { status: 503, statusText: 'Service Unavailable' });
    const renderedPageAfterFailure = await settle(pageFixture);

    expect(renderedPageAfterFailure.querySelector('[role="alert"]')?.textContent).toContain(
      'Certifications are unavailable',
    );

    renderedPageAfterFailure.querySelector<HTMLButtonElement>('[role="alert"] button')?.click();
    TestBed.tick();
    httpTestingController
      .expectOne(CERTIFICATIONS_ENDPOINT_URL)
      .flush([createCertificationTestData()]);
    const renderedPageAfterRetry = await settle(pageFixture);

    expect(renderedPageAfterRetry.querySelector('[role="alert"]')).toBeNull();
    expect(renderedPageAfterRetry.querySelector('app-certification-list')).not.toBeNull();
  });
});
