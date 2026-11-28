import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-projects-empty-state',
  imports: [TranslatePipe],
  templateUrl: './projects-empty-state.html',
  styleUrl: './projects-empty-state.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectsEmptyState {}
