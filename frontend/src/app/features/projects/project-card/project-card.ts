import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { Project } from '../models/project';

@Component({
  selector: 'app-project-card',
  imports: [DatePipe],
  templateUrl: './project-card.html',
  styleUrl: './project-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectCard {
  readonly project = input.required<Project>();

  protected readonly starCountAccessibleLabel = computed(() => {
    const starCount = this.project().starCount;
    return starCount === 1 ? '1 star' : `${starCount} stars`;
  });
}
