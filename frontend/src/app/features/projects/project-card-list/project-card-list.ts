import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Project } from '../models/project';
import { ProjectCard } from '../project-card/project-card';

@Component({
  selector: 'app-project-card-list',
  imports: [ProjectCard],
  templateUrl: './project-card-list.html',
  styleUrl: './project-card-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectCardList {
  readonly projects = input.required<readonly Project[]>();
}
