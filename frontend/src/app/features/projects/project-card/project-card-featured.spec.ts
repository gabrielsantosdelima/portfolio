import { TestBed } from '@angular/core/testing';
import { createProjectTestData } from '../testing/project-test-data';
import { ProjectCard } from './project-card';

describe('ProjectCard featured marker', () => {
  async function renderCard(isFeatured: boolean): Promise<HTMLElement> {
    await TestBed.configureTestingModule({ imports: [ProjectCard] }).compileComponents();
    const cardFixture = TestBed.createComponent(ProjectCard);
    cardFixture.componentRef.setInput('project', createProjectTestData({ isFeatured }));
    await cardFixture.whenStable();
    return cardFixture.nativeElement as HTMLElement;
  }

  it('labels a featured project as featured', async () => {
    const renderedCard = await renderCard(true);

    expect(renderedCard.querySelector('.project-card-featured-label')?.textContent?.trim()).toBe(
      'Featured',
    );
  });

  it('shows no featured label for a regular project', async () => {
    const renderedCard = await renderCard(false);

    expect(renderedCard.querySelector('.project-card-featured-label')).toBeNull();
  });
});
