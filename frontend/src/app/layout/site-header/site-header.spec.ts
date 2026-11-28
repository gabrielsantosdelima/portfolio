import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { API_BASE_URL } from '../../core/config/api-base-url.token';
import { createArticleTestData } from '../../features/articles/testing/article-test-data';
import { SiteHeader } from './site-header';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const ARTICLES_ENDPOINT_URL = `${TEST_API_BASE_URL}/articles`;

describe('SiteHeader', () => {
  let httpTestingController: HttpTestingController;
  let headerFixture: ComponentFixture<SiteHeader>;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [SiteHeader],
      providers: [
        provideRouter([]),
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: TEST_API_BASE_URL },
      ],
    });
    httpTestingController = TestBed.inject(HttpTestingController);
    headerFixture = TestBed.createComponent(SiteHeader);
    TestBed.tick();
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  function readNavigationLabels(): string[] {
    headerFixture.detectChanges();
    const headerElement = headerFixture.nativeElement as HTMLElement;
    return Array.from(headerElement.querySelectorAll('.site-header-link')).map((linkElement) =>
      (linkElement.textContent ?? '').trim(),
    );
  }

  it('does not show the Articles link while the request is in flight', () => {
    expect(readNavigationLabels()).not.toContain('Articles');

    httpTestingController.expectOne(ARTICLES_ENDPOINT_URL).flush([]);
  });

  it('shows the Articles link when articles are available', async () => {
    httpTestingController.expectOne(ARTICLES_ENDPOINT_URL).flush([createArticleTestData()]);
    await headerFixture.whenStable();

    expect(readNavigationLabels()).toContain('Articles');
  });

  it('omits the Articles link when the feed is empty', () => {
    httpTestingController.expectOne(ARTICLES_ENDPOINT_URL).flush([]);

    expect(readNavigationLabels()).not.toContain('Articles');
  });

  it('omits the Articles link when the request fails', () => {
    httpTestingController
      .expectOne(ARTICLES_ENDPOINT_URL)
      .flush(null, { status: 503, statusText: 'Service Unavailable' });

    const navigationLabels = readNavigationLabels();

    expect(navigationLabels).not.toContain('Articles');
    expect(navigationLabels).toContain('Projects');
  });
});
