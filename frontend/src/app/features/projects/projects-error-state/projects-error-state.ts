import { ChangeDetectionStrategy, Component, output } from '@angular/core';

@Component({
  selector: 'app-projects-error-state',
  templateUrl: './projects-error-state.html',
  styleUrl: './projects-error-state.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectsErrorState {
  readonly retryRequested = output<void>();

  protected requestRetry(): void {
    this.retryRequested.emit();
  }
}
