import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import {
  ActivatedRouteSnapshot,
  GuardResult,
  RouterStateSnapshot,
  UrlTree,
  provideRouter,
} from '@angular/router';
import { Observable, firstValueFrom } from 'rxjs';
import { API_BASE_URL } from '../../core/config/api-base-url.token';
import { allowArticlesRouteOnlyWhenArticlesExist } from './articles-route.guard';
import { createArticleTestData } from './testing/article-test-data';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const ARTICLES_ENDPOINT_URL = `${TEST_API_BASE_URL}/articles`;

describe('allowArticlesRouteOnlyWhenArticlesExist', () => {
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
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

  async function runGuardAfterResponse(flushResponse: () => void): Promise<GuardResult> {
    const guardOutcome = TestBed.runInInjectionContext(() =>
      allowArticlesRouteOnlyWhenArticlesExist(
        {} as ActivatedRouteSnapshot,
        {} as RouterStateSnapshot,
      ),
    ) as Observable<GuardResult>;
    const pendingResult = firstValueFrom(guardOutcome);
    TestBed.tick();
    flushResponse();
    TestBed.tick();
    return pendingResult;
  }

  it('allows the route when articles exist', async () => {
    const guardResult = await runGuardAfterResponse(() =>
      httpTestingController.expectOne(ARTICLES_ENDPOINT_URL).flush([createArticleTestData()]),
    );

    expect(guardResult).toBe(true);
  });

  it('redirects home when the feed is empty', async () => {
    const guardResult = await runGuardAfterResponse(() =>
      httpTestingController.expectOne(ARTICLES_ENDPOINT_URL).flush([]),
    );

    expect((guardResult as UrlTree).toString()).toBe('/');
  });

  it('redirects home when the request fails', async () => {
    const guardResult = await runGuardAfterResponse(() =>
      httpTestingController
        .expectOne(ARTICLES_ENDPOINT_URL)
        .flush(null, { status: 503, statusText: 'Service Unavailable' }),
    );

    expect((guardResult as UrlTree).toString()).toBe('/');
  });
});
