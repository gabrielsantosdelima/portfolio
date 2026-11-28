import { ComponentFixture, TestBed } from '@angular/core/testing';
import { Project } from '../models/project';
import { createProjectTestData } from '../testing/project-test-data';
import { ProjectCard } from './project-card';

describe('ProjectCard', () => {
  async function renderProjectCard(project: Project): Promise<HTMLElement> {
    const projectCardFixture: ComponentFixture<ProjectCard> = TestBed.createComponent(ProjectCard);
    projectCardFixture.componentRef.setInput('project', project);
    await projectCardFixture.whenStable();
    return projectCardFixture.nativeElement as HTMLElement;
  }

  it('renders the project name, description, language, topics and star count', async () => {
    const renderedCard = await renderProjectCard(createProjectTestData());

    expect(renderedCard.querySelector('h2')?.textContent?.trim()).toBe('portfolio');
    expect(renderedCard.textContent).toContain(
      'Personal portfolio built with ASP.NET Core and Angular',
    );
    expect(renderedCard.querySelector('.project-card-language')?.textContent?.trim()).toBe(
      'TypeScript',
    );
    const renderedTopics = Array.from(renderedCard.querySelectorAll('.project-card-topic')).map(
      (topicElement) => topicElement.textContent?.trim(),
    );
    expect(renderedTopics).toEqual(['angular', 'dotnet']);
    expect(renderedCard.querySelector('.project-card-stars')?.getAttribute('aria-label')).toBe(
      '12 stars',
    );
  });

  it('uses the singular star label for exactly one star', async () => {
    const renderedCard = await renderProjectCard(createProjectTestData({ starCount: 1 }));

    expect(renderedCard.querySelector('.project-card-stars')?.getAttribute('aria-label')).toBe(
      '1 star',
    );
  });

  it('renders the last update as a machine-readable time element', async () => {
    const renderedCard = await renderProjectCard(
      createProjectTestData({ lastPushedAt: '2026-11-20T10:00:00Z' }),
    );

    const lastUpdateElement = renderedCard.querySelector('time');
    expect(lastUpdateElement?.getAttribute('datetime')).toBe('2026-11-20T10:00:00Z');
    expect(lastUpdateElement?.textContent).toContain('2026');
  });

  it('links to the repository and live demo in a new tab with safe rel attributes', async () => {
    const renderedCard = await renderProjectCard(createProjectTestData());

    const renderedLinks = Array.from(renderedCard.querySelectorAll<HTMLAnchorElement>('a'));

    expect(renderedLinks.map((link) => link.getAttribute('href'))).toEqual([
      'https://github.com/octocat/portfolio',
      'https://octocat.dev',
    ]);
    for (const renderedLink of renderedLinks) {
      expect(renderedLink.getAttribute('target')).toBe('_blank');
      expect(renderedLink.getAttribute('rel')).toBe('noopener noreferrer');
    }
  });

  it('omits the live demo link, description, language and topics when absent', async () => {
    const renderedCard = await renderProjectCard(
      createProjectTestData({
        homepageUrl: null,
        description: null,
        primaryLanguage: null,
        topics: [],
      }),
    );

    expect(renderedCard.querySelectorAll('a').length).toBe(1);
    expect(renderedCard.querySelector('.project-card-description')).toBeNull();
    expect(renderedCard.querySelector('.project-card-language')).toBeNull();
    expect(renderedCard.querySelector('.project-card-topics')).toBeNull();
  });
});
