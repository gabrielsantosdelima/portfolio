import { TestBed } from '@angular/core/testing';
import { Router } from '@angular/router';
import { createProjectTestData } from '../testing/project-test-data';
import { ProjectCardList } from './project-card-list';

describe('ProjectCardList detail links', () => {
  async function renderDetailLink(): Promise<{ detailLink: HTMLAnchorElement; router: Router }> {
    await TestBed.configureTestingModule({ imports: [ProjectCardList] }).compileComponents();
    const router = TestBed.inject(Router);
    vi.spyOn(router, 'navigateByUrl').mockResolvedValue(true);
    const listFixture = TestBed.createComponent(ProjectCardList);
    listFixture.componentRef.setInput('projects', [createProjectTestData({ name: 'my project' })]);
    await listFixture.whenStable();
    const detailLink = (listFixture.nativeElement as HTMLElement).querySelector<HTMLAnchorElement>(
      '.project-card-detail-link',
    )!;
    return { detailLink, router };
  }

  it('links each project to its encoded detail path', async () => {
    const { detailLink } = await renderDetailLink();

    expect(detailLink.getAttribute('href')).toBe('/projects/my%20project');
    expect(detailLink.textContent).toContain('README');
  });

  it('navigates inside the app on a plain click', async () => {
    const { detailLink, router } = await renderDetailLink();

    detailLink.dispatchEvent(new MouseEvent('click', { bubbles: true, cancelable: true, button: 0 }));

    expect(router.navigateByUrl).toHaveBeenCalledWith('/projects/my%20project');
  });

  it('leaves modified clicks to the browser', async () => {
    const { detailLink, router } = await renderDetailLink();

    detailLink.dispatchEvent(
      new MouseEvent('click', { bubbles: true, cancelable: true, button: 0, ctrlKey: true }),
    );

    expect(router.navigateByUrl).not.toHaveBeenCalled();
  });
});
