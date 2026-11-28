import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { createArticleTestData } from '../testing/article-test-data';
import { ArticlesPage } from './articles-page';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const ARTICLES_ENDPOINT_URL = `${TEST_API_BASE_URL}/articles`;

describe('ArticlesPage', () => {
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ArticlesPage],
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

  function renderPage(): ComponentFixture<ArticlesPage> {
    const pageFixture = TestBed.createComponent(ArticlesPage);
    TestBed.tick();
    return pageFixture;
  }

  async function settle(pageFixture: ComponentFixture<ArticlesPage>): Promise<HTMLElement> {
    await pageFixture.whenStable();
    return pageFixture.nativeElement as HTMLElement;
  }

  it('requests articles from the configured API base URL', () => {
    renderPage();

    const request = httpTestingController.expectOne(ARTICLES_ENDPOINT_URL);

    expect(request.request.method).toBe('GET');
    request.flush([]);
  });

  it('shows loading skeletons while the request is in progress', () => {
    const pageFixture = renderPage();
    pageFixture.detectChanges();
    const renderedPage = pageFixture.nativeElement as HTMLElement;

    expect(renderedPage.querySelector('[role="status"]')?.getAttribute('aria-busy')).toBe('true');
    expect(renderedPage.querySelectorAll('.articles-skeleton-card').length).toBe(3);

    httpTestingController.expectOne(ARTICLES_ENDPOINT_URL).flush([]);
  });

  it('renders the articles once loaded', async () => {
    const pageFixture = renderPage();
    httpTestingController.expectOne(ARTICLES_ENDPOINT_URL).flush([createArticleTestData()]);

    const renderedPage = await settle(pageFixture);

    expect(renderedPage.querySelector('app-article-list')).not.toBeNull();
    expect(renderedPage.querySelectorAll('.article-card').length).toBe(1);
  });

  it('shows the empty state when the feed has no articles', async () => {
    const pageFixture = renderPage();
    httpTestingController.expectOne(ARTICLES_ENDPOINT_URL).flush([]);

    const renderedPage = await settle(pageFixture);

    expect(renderedPage.textContent).toContain('No articles yet');
    expect(renderedPage.querySelector('app-article-list')).toBeNull();
  });

  it('shows the error state and recovers on retry', async () => {
    const pageFixture = renderPage();
    httpTestingController
      .expectOne(ARTICLES_ENDPOINT_URL)
      .flush(null, { status: 503, statusText: 'Service Unavailable' });
    const renderedPageAfterFailure = await settle(pageFixture);

    expect(renderedPageAfterFailure.querySelector('[role="alert"]')?.textContent).toContain(
      'Articles are unavailable',
    );

    renderedPageAfterFailure.querySelector<HTMLButtonElement>('[role="alert"] button')?.click();
    TestBed.tick();
    httpTestingController.expectOne(ARTICLES_ENDPOINT_URL).flush([createArticleTestData()]);
    const renderedPageAfterRetry = await settle(pageFixture);

    expect(renderedPageAfterRetry.querySelector('[role="alert"]')).toBeNull();
    expect(renderedPageAfterRetry.querySelector('app-article-list')).not.toBeNull();
  });
});
