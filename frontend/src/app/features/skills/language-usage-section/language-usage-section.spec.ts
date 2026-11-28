import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { LanguageUsageSection } from './language-usage-section';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const LANGUAGE_USAGE_ENDPOINT_URL = `${TEST_API_BASE_URL}/skills/languages`;

describe('LanguageUsageSection', () => {
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [LanguageUsageSection],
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

  function renderSection(): ComponentFixture<LanguageUsageSection> {
    const sectionFixture = TestBed.createComponent(LanguageUsageSection);
    TestBed.tick();
    return sectionFixture;
  }

  async function settle(sectionFixture: ComponentFixture<LanguageUsageSection>): Promise<HTMLElement> {
    await sectionFixture.whenStable();
    return sectionFixture.nativeElement as HTMLElement;
  }

  it('requests the language usage from the configured API base URL', () => {
    renderSection();

    const usageRequest = httpTestingController.expectOne(LANGUAGE_USAGE_ENDPOINT_URL);

    expect(usageRequest.request.method).toBe('GET');
    usageRequest.flush([]);
  });

  it('shows a loading status while the request is in progress', () => {
    const sectionFixture = renderSection();
    sectionFixture.detectChanges();

    expect(
      (sectionFixture.nativeElement as HTMLElement)
        .querySelector('[role="status"]')
        ?.getAttribute('aria-busy'),
    ).toBe('true');

    httpTestingController.expectOne(LANGUAGE_USAGE_ENDPOINT_URL).flush([]);
  });

  it('renders each language with its percentage', async () => {
    const sectionFixture = renderSection();
    httpTestingController.expectOne(LANGUAGE_USAGE_ENDPOINT_URL).flush([
      { language: 'C#', percentage: 70 },
      { language: 'TypeScript', percentage: 24.5 },
    ]);

    const renderedSection = await settle(sectionFixture);
    const renderedItems = Array.from(renderedSection.querySelectorAll('.language-usage-item')).map(
      (item) => [
        item.querySelector('.language-usage-name')?.textContent?.trim(),
        item.querySelector('.language-usage-percentage')?.textContent?.trim(),
      ],
    );

    expect(renderedItems).toEqual([
      ['C#', '70.0%'],
      ['TypeScript', '24.5%'],
    ]);
  });

  it('shows only the eight most used languages', async () => {
    const sectionFixture = renderSection();
    httpTestingController
      .expectOne(LANGUAGE_USAGE_ENDPOINT_URL)
      .flush(Array.from({ length: 12 }, (_, index) => ({ language: `Lang${index}`, percentage: 1 })));

    const renderedSection = await settle(sectionFixture);

    expect(renderedSection.querySelectorAll('.language-usage-item').length).toBe(8);
  });

  it('shows a quiet unavailable note and recovers on retry', async () => {
    const sectionFixture = renderSection();
    httpTestingController
      .expectOne(LANGUAGE_USAGE_ENDPOINT_URL)
      .flush(null, { status: 503, statusText: 'Service Unavailable' });
    const renderedSectionAfterFailure = await settle(sectionFixture);

    expect(renderedSectionAfterFailure.textContent).toContain('Language usage is unavailable');
    expect(renderedSectionAfterFailure.querySelector('[role="alert"]')).toBeNull();

    renderedSectionAfterFailure.querySelector<HTMLButtonElement>('button')?.click();
    TestBed.tick();
    httpTestingController
      .expectOne(LANGUAGE_USAGE_ENDPOINT_URL)
      .flush([{ language: 'C#', percentage: 100 }]);
    const renderedSectionAfterRetry = await settle(sectionFixture);

    expect(renderedSectionAfterRetry.querySelector('.language-usage-name')?.textContent).toBe('C#');
  });

  it('shows a note when there is no language data', async () => {
    const sectionFixture = renderSection();
    httpTestingController.expectOne(LANGUAGE_USAGE_ENDPOINT_URL).flush([]);

    const renderedSection = await settle(sectionFixture);

    expect(renderedSection.textContent).toContain('No language data yet');
  });
});
