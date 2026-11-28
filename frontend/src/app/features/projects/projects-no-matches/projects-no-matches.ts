import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, output } from '@angular/core';

@Component({
  selector: 'app-projects-no-matches',
  imports: [TranslatePipe],
  templateUrl: './projects-no-matches.html',
  styleUrl: './projects-no-matches.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectsNoMatches {
  readonly clearFiltersRequested = output<void>();

  protected requestClearFilters(): void {
    this.clearFiltersRequested.emit();
  }
}
