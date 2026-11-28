import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-skills-empty-state',
  imports: [TranslatePipe],
  templateUrl: './skills-empty-state.html',
  styleUrl: './skills-empty-state.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillsEmptyState {}
