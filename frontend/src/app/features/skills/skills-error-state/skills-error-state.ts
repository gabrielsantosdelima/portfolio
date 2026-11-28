import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, output } from '@angular/core';

@Component({
  selector: 'app-skills-error-state',
  imports: [TranslatePipe],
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
