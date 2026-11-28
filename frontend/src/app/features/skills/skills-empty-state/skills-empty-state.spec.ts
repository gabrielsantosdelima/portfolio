import { TestBed } from '@angular/core/testing';
import { SkillsEmptyState } from './skills-empty-state';

describe('SkillsEmptyState', () => {
  it('tells the visitor there are no skills to show', async () => {
    const emptyStateFixture = TestBed.createComponent(SkillsEmptyState);
    await emptyStateFixture.whenStable();
    const renderedEmptyState = emptyStateFixture.nativeElement as HTMLElement;

    expect(renderedEmptyState.querySelector('[role="status"]')?.textContent).toContain(
      'No skills yet',
    );
  });
});
