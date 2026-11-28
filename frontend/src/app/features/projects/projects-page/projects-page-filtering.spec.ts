import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { createProjectTestData } from '../testing/project-test-data';
import { ProjectsPage } from './projects-page';

const TEST_API_BASE_URL = 'https://api.portfolio.test';

describe('ProjectsPage filtering', () => {
  let httpTestingController: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [ProjectsPage],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: TEST_API_BASE_URL },
      ],
    });
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  async function renderLoadedPage(): Promise<HTMLElement> {
    const pageFixture = TestBed.createComponent(ProjectsPage);
    TestBed.tick();
    httpTestingController.expectOne(`${TEST_API_BASE_URL}/projects`).flush([
      createProjectTestData({
        name: 'alpha-api',
        description: 'Backend service',
        primaryLanguage: 'C#',
        topics: ['dotnet'],
        repositoryUrl: 'https://github.com/octocat/alpha-api',
      }),
      createProjectTestData({
        name: 'beta-site',
        description: 'Website',
        primaryLanguage: 'TypeScript',
        topics: ['angular'],
        repositoryUrl: 'https://github.com/octocat/beta-site',
      }),
    ]);
    await pageFixture.whenStable();
    return pageFixture.nativeElement as HTMLElement;
  }

  function renderedProjectNames(renderedPage: HTMLElement): (string | undefined)[] {
    return Array.from(renderedPage.querySelectorAll('app-project-card h2')).map((heading) =>
      heading.textContent?.trim(),
    );
  }

  async function typeSearchText(renderedPage: HTMLElement, searchText: string): Promise<void> {
    const searchInput = renderedPage.querySelector<HTMLInputElement>('input[type="search"]')!;
    searchInput.value = searchText;
    searchInput.dispatchEvent(new Event('input'));
    TestBed.tick();
    await Promise.resolve();
  }

  it('narrows the list as the visitor types in the search field', async () => {
    const renderedPage = await renderLoadedPage();

    await typeSearchText(renderedPage, 'beta');

    expect(renderedProjectNames(renderedPage)).toEqual(['beta-site']);
    expect(renderedPage.querySelector('[role="status"]')?.textContent).toContain('1 project');
  });

  it('filters by the selected language', async () => {
    const renderedPage = await renderLoadedPage();
    const languageSelect = renderedPage.querySelector<HTMLSelectElement>(
      '#projects-language-select',
    )!;

    languageSelect.value = 'C#';
    languageSelect.dispatchEvent(new Event('change'));
    TestBed.tick();

    expect(renderedProjectNames(renderedPage)).toEqual(['alpha-api']);
  });

  it('offers only languages and topics present in the projects', async () => {
    const renderedPage = await renderLoadedPage();

    const optionLabels = Array.from(renderedPage.querySelectorAll('select option')).map((option) =>
      option.textContent?.trim(),
    );

    expect(optionLabels).toEqual([
      'All languages',
      'C#',
      'TypeScript',
      'All topics',
      'angular',
      'dotnet',
    ]);
  });

  it('shows a no-matches state and restores the list when filters are cleared', async () => {
    const renderedPage = await renderLoadedPage();

    await typeSearchText(renderedPage, 'zzz');
    expect(renderedPage.querySelector('app-projects-no-matches')).not.toBeNull();
    expect(renderedProjectNames(renderedPage)).toEqual([]);

    renderedPage.querySelector<HTMLButtonElement>('app-projects-no-matches button')!.click();
    TestBed.tick();

    expect(renderedProjectNames(renderedPage)).toEqual(['alpha-api', 'beta-site']);
  });
});
