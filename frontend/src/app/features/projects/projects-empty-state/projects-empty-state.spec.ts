import { TestBed } from '@angular/core/testing';
import { ProjectsEmptyState } from './projects-empty-state';

describe('ProjectsEmptyState', () => {
  it('tells the visitor there are no projects to show', async () => {
    const emptyStateFixture = TestBed.createComponent(ProjectsEmptyState);
    await emptyStateFixture.whenStable();
    const renderedEmptyState = emptyStateFixture.nativeElement as HTMLElement;

    expect(renderedEmptyState.querySelector('[role="status"]')?.textContent).toContain(
      'No projects yet',
    );
  });
});
