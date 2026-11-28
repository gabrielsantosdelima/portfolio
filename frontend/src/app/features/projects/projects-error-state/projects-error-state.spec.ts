import { TestBed } from '@angular/core/testing';
import { ProjectsErrorState } from './projects-error-state';

describe('ProjectsErrorState', () => {
  it('announces the failure as an alert with a friendly message', async () => {
    const errorStateFixture = TestBed.createComponent(ProjectsErrorState);
    await errorStateFixture.whenStable();
    const renderedErrorState = errorStateFixture.nativeElement as HTMLElement;

    expect(renderedErrorState.querySelector('[role="alert"]')?.textContent).toContain(
      "We couldn't load the projects right now",
    );
  });

  it('emits a retry request when the retry button is clicked', async () => {
    const errorStateFixture = TestBed.createComponent(ProjectsErrorState);
    const retryRequestListener = vi.fn();
    errorStateFixture.componentInstance.retryRequested.subscribe(retryRequestListener);
    await errorStateFixture.whenStable();

    (errorStateFixture.nativeElement as HTMLElement).querySelector('button')?.click();

    expect(retryRequestListener).toHaveBeenCalledTimes(1);
  });
});
