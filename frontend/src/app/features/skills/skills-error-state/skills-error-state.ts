import { ChangeDetectionStrategy, Component, output } from '@angular/core';

@Component({
  selector: 'app-skills-error-state',
  templateUrl: './skills-error-state.html',
  styleUrl: './skills-error-state.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillsErrorState {
  readonly retryRequested = output<void>();

  protected requestRetry(): void {
    this.retryRequested.emit();
  }
}
