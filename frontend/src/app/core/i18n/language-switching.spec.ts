import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../config/api-base-url.token';
import { AboutPage } from '../../features/about/about-page/about-page';
import { createAboutProfileTestData } from '../../features/about/testing/about-profile-test-data';
import { ExperienceTimeline } from '../../features/experience/experience-timeline/experience-timeline';
import { createExperienceEntryTestData } from '../../features/experience/testing/experience-entry-test-data';
import { ProjectCard } from '../../features/projects/project-card/project-card';
import { createProjectTestData } from '../../features/projects/testing/project-test-data';
import { LanguageService } from './language.service';

const TEST_API_BASE_URL = 'https://api.portfolio.test';

describe('language switching', () => {
  afterEach(() => {
    window.localStorage.clear();
    document.documentElement.lang = 'en';
  });

  it('re-renders translated labels and localized dates without a reload', async () => {
    await TestBed.configureTestingModule({ imports: [ProjectCard] }).compileComponents();
    const cardFixture = TestBed.createComponent(ProjectCard);
    cardFixture.componentRef.setInput(
      'project',
      createProjectTestData({ starCount: 3, lastPushedAt: '2026-11-20T10:00:00Z' }),
    );
    await cardFixture.whenStable();
    const renderedCard = cardFixture.nativeElement as HTMLElement;

    expect(renderedCard.textContent).toContain('Updated');
    expect(renderedCard.querySelector('.project-card-stars')?.getAttribute('aria-label')).toBe(
      '3 stars',
    );

    TestBed.inject(LanguageService).selectLanguage('pt');
    await cardFixture.whenStable();

    expect(renderedCard.textContent).toContain('Atualizado');
    expect(renderedCard.querySelector('.project-card-stars')?.getAttribute('aria-label')).toBe(
      '3 estrelas',
    );
    expect(renderedCard.querySelector('time')?.textContent).toContain('nov');
  });

  it('translates the experience group headings and present marker', async () => {
    await TestBed.configureTestingModule({ imports: [ExperienceTimeline] }).compileComponents();
    TestBed.inject(LanguageService).selectLanguage('pt');
    const timelineFixture = TestBed.createComponent(ExperienceTimeline);
    timelineFixture.componentRef.setInput('experienceEntries', [createExperienceEntryTestData()]);
    await timelineFixture.whenStable();
    const renderedTimeline = timelineFixture.nativeElement as HTMLElement;

    expect(renderedTimeline.querySelector('h2')?.textContent?.trim()).toBe('Trabalho');
    expect(renderedTimeline.querySelector('.experience-entry-period')?.textContent).toContain(
      'Atual',
    );
  });

  it('requests localized content again when the language changes', async () => {
    await TestBed.configureTestingModule({
      imports: [AboutPage],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: TEST_API_BASE_URL },
      ],
    }).compileComponents();
    const httpTestingController = TestBed.inject(HttpTestingController);
    const pageFixture = TestBed.createComponent(AboutPage);
    TestBed.tick();
    httpTestingController
      .expectOne(`${TEST_API_BASE_URL}/about`)
      .flush(createAboutProfileTestData());
    await pageFixture.whenStable();

    TestBed.inject(LanguageService).selectLanguage('pt');
    TestBed.tick();

    httpTestingController
      .expectOne(`${TEST_API_BASE_URL}/about?lang=pt`)
      .flush(createAboutProfileTestData({ headline: 'Desenvolvedor de software' }));
    await pageFixture.whenStable();

    expect((pageFixture.nativeElement as HTMLElement).textContent).toContain(
      'Desenvolvedor de software',
    );
    httpTestingController.verify();
  });
});
