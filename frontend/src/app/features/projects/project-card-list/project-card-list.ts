import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, inject, input } from '@angular/core';
import { Router } from '@angular/router';
import { Project } from '../models/project';
import { ProjectCard } from '../project-card/project-card';

@Component({
  selector: 'app-project-card-list',
  imports: [ProjectCard, TranslatePipe],
  templateUrl: './project-card-list.html',
  styleUrl: './project-card-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectCardList {
  private readonly router = inject(Router);

  readonly projects = input.required<readonly Project[]>();

  protected buildProjectDetailPath(project: Project): string {
    return `/projects/${encodeURIComponent(project.name)}`;
  }

  protected openProjectDetail(clickEvent: MouseEvent, project: Project): void {
    const isPlainPrimaryClick =
      clickEvent.button === 0 &&
      !clickEvent.ctrlKey &&
      !clickEvent.metaKey &&
      !clickEvent.shiftKey &&
      !clickEvent.altKey;
    if (!isPlainPrimaryClick) {
      return;
    }
    clickEvent.preventDefault();
    void this.router.navigateByUrl(this.buildProjectDetailPath(project));
  }
}
