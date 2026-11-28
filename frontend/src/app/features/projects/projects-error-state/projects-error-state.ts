import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, output } from '@angular/core';

@Component({
  selector: 'app-projects-error-state',
  imports: [TranslatePipe],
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
