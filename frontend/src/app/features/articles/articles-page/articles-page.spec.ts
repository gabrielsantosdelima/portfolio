import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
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

  it('requests articles from the configured API base URL', () => {
    TestBed.createComponent(ArticlesPage);
    TestBed.tick();

    const request = httpTestingController.expectOne(ARTICLES_ENDPOINT_URL);

    expect(request.request.method).toBe('GET');
    request.flush([]);
  });

  it('renders the articles once loaded', async () => {
    const pageFixture = TestBed.createComponent(ArticlesPage);
    TestBed.tick();
    httpTestingController.expectOne(ARTICLES_ENDPOINT_URL).flush([createArticleTestData()]);
    await pageFixture.whenStable();
    const renderedPage = pageFixture.nativeElement as HTMLElement;

    expect(renderedPage.querySelector('app-article-list')).not.toBeNull();
    expect(renderedPage.querySelectorAll('.article-card').length).toBe(1);
  });
});
