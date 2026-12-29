import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { ImpactResults } from './impact-results';

const HIGHLIGHTS_ENDPOINT_URL = 'https://api.portfolio.test/resume/highlights';

describe('ImpactResults', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ImpactResults],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: 'https://api.portfolio.test' },
      ],
    });
  });

  async function renderWithResponse(
    respond: (httpTestingController: HttpTestingController) => void,
  ): Promise<HTMLElement> {
    const resultsFixture = TestBed.createComponent(ImpactResults);
    TestBed.tick();
    respond(TestBed.inject(HttpTestingController));
    await resultsFixture.whenStable();
    return resultsFixture.nativeElement as HTMLElement;
  }

  it('features the daily card volume and lists the other results read from the resume', async () => {
    const renderedResults = await renderWithResponse((httpTestingController) =>
      httpTestingController.expectOne(HIGHLIGHTS_ENDPOINT_URL).flush({
        volumeHighlight: {
          organization: 'Contoso',
          millionsOfDailyTransactions: 7,
          statements: ['Authorized 7 million transactions a day.', 'Handled duplicate requests.'],
        },
        improvementHighlights: [
          {
            organization: 'Acme',
            statement: 'Reduced response time from 400ms to 100ms.',
            improvementPercentage: 75,
            beforeMilliseconds: 400,
            afterMilliseconds: 100,
          },
          {
            organization: 'Globex',
            statement: 'Reduced costs by 30%.',
            improvementPercentage: 30,
            beforeMilliseconds: null,
            afterMilliseconds: null,
          },
        ],
      }),
    );

    const renderedValues = Array.from(renderedResults.querySelectorAll('.impact-value')).map(
      (valueElement) => valueElement.textContent?.trim(),
    );

    expect(renderedValues).toEqual(['7 million', '100 ms', '30%']);
    expect(renderedResults.querySelector('.impact-item-flagship')?.textContent).toContain(
      'Handled duplicate requests.',
    );
    expect(renderedResults.querySelector('.impact-comparison')?.textContent).toContain('400 ms');
  });

  it('stays out of the page when the resume cannot be read', async () => {
    const renderedResults = await renderWithResponse((httpTestingController) =>
      httpTestingController
        .expectOne(HIGHLIGHTS_ENDPOINT_URL)
        .flush(null, { status: 404, statusText: 'Not Found' }),
    );

    expect(renderedResults.querySelector('.impact-list')).toBeNull();
    expect(renderedResults.querySelector('[role="alert"]')).toBeNull();
  });
});
