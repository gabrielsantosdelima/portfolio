import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { ComponentFixture, TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { createSkillCategoryTestData } from '../testing/skill-category-test-data';
import { SkillsPage } from './skills-page';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const SKILLS_ENDPOINT_URL = `${TEST_API_BASE_URL}/skills`;

describe('SkillsPage', () => {
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [SkillsPage],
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

  function renderSkillsPage(): ComponentFixture<SkillsPage> {
    const skillsPageFixture = TestBed.createComponent(SkillsPage);
    TestBed.tick();
    httpTestingController.expectOne(`${TEST_API_BASE_URL}/resume/employer-skills`).flush([]);
    return skillsPageFixture;
  }

  async function settle(skillsPageFixture: ComponentFixture<SkillsPage>): Promise<HTMLElement> {
    await skillsPageFixture.whenStable();
    return skillsPageFixture.nativeElement as HTMLElement;
  }

  it('requests skills from the configured API base URL', () => {
    renderSkillsPage();

    const skillsRequest = httpTestingController.expectOne(SKILLS_ENDPOINT_URL);

    expect(skillsRequest.request.method).toBe('GET');
    skillsRequest.flush([]);
  });

  it('shows loading skeletons while the skills request is in progress', () => {
    const skillsPageFixture = renderSkillsPage();
    skillsPageFixture.detectChanges();
    const renderedPage = skillsPageFixture.nativeElement as HTMLElement;

    expect(renderedPage.querySelectorAll('[data-testid="skill-skeleton"]').length).toBeGreaterThan(
      0,
    );
    expect(renderedPage.querySelector('[role="status"]')?.getAttribute('aria-busy')).toBe('true');

    httpTestingController.expectOne(SKILLS_ENDPOINT_URL).flush([]);
  });

  it('renders skills grouped by category once loaded', async () => {
    const skillsPageFixture = renderSkillsPage();
    httpTestingController.expectOne(SKILLS_ENDPOINT_URL).flush([
      createSkillCategoryTestData({ category: 'Backend' }),
      createSkillCategoryTestData({
        category: 'Frontend',
        skills: [{ name: 'Angular', iconIdentifier: 'angular' }],
      }),
    ]);

    const renderedPage = await settle(skillsPageFixture);
    const renderedCategoryTitles = Array.from(renderedPage.querySelectorAll('h2')).map(
      (titleElement) => titleElement.textContent?.trim(),
    );

    expect(renderedCategoryTitles).toEqual(['Backend', 'Frontend']);
    expect(renderedPage.querySelector('[data-testid="skill-skeleton"]')).toBeNull();
  });

  it('shows the empty state when there are no skills', async () => {
    const skillsPageFixture = renderSkillsPage();
    httpTestingController.expectOne(SKILLS_ENDPOINT_URL).flush([]);

    const renderedPage = await settle(skillsPageFixture);

    expect(renderedPage.querySelector('app-skills-empty-state')).not.toBeNull();
    expect(renderedPage.querySelector('app-skill-category-list')).toBeNull();
  });

  it('shows the error state when the API responds with a problem', async () => {
    const skillsPageFixture = renderSkillsPage();
    httpTestingController
      .expectOne(SKILLS_ENDPOINT_URL)
      .flush(null, { status: 503, statusText: 'Service Unavailable' });

    const renderedPage = await settle(skillsPageFixture);

    expect(renderedPage.querySelector('[role="alert"]')?.textContent).toContain(
      'Skills are unavailable',
    );
    expect(renderedPage.querySelector('app-skill-category-list')).toBeNull();
  });

  it('requests skills again when retry is clicked after a failure', async () => {
    const skillsPageFixture = renderSkillsPage();
    httpTestingController
      .expectOne(SKILLS_ENDPOINT_URL)
      .flush(null, { status: 503, statusText: 'Service Unavailable' });
    const renderedPageAfterFailure = await settle(skillsPageFixture);

    renderedPageAfterFailure.querySelector<HTMLButtonElement>('[role="alert"] button')?.click();
    TestBed.tick();
    httpTestingController
      .expectOne(SKILLS_ENDPOINT_URL)
      .flush([createSkillCategoryTestData({ category: 'Recovered' })]);
    const renderedPageAfterRetry = await settle(skillsPageFixture);

    expect(renderedPageAfterRetry.querySelector('[role="alert"]')).toBeNull();
    expect(renderedPageAfterRetry.querySelector('h2')?.textContent?.trim()).toBe('Recovered');
  });
});
