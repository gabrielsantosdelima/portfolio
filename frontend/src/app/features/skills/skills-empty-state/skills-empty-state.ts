import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-skills-empty-state',
  templateUrl: './skills-empty-state.html',
  styleUrl: './skills-empty-state.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillsEmptyState {}
