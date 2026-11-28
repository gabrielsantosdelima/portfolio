import { ChangeDetectionStrategy, Component } from '@angular/core';

@Component({
  selector: 'app-projects-empty-state',
  templateUrl: './projects-empty-state.html',
  styleUrl: './projects-empty-state.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectsEmptyState {}
