import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { LocalizedDatePipe } from '../../../core/i18n/localized-date.pipe';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { Project } from '../models/project';

@Component({
  selector: 'app-project-card',
  imports: [LocalizedDatePipe, TranslatePipe],
  templateUrl: './project-card.html',
  styleUrl: './project-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectCard {
  readonly project = input.required<Project>();
}
