import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { Project } from '../models/project';
import { ProjectCardList } from '../project-card-list/project-card-list';
import { ProjectCardSkeletonList } from '../project-card-skeleton-list/project-card-skeleton-list';
import { ProjectsEmptyState } from '../projects-empty-state/projects-empty-state';
import { ProjectsErrorState } from '../projects-error-state/projects-error-state';

@Component({
  selector: 'app-projects-page',
  imports: [ProjectCardList, ProjectCardSkeletonList, ProjectsEmptyState, ProjectsErrorState],
  templateUrl: './projects-page.html',
  styleUrl: './projects-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectsPage {
  private readonly apiBaseUrl = inject(API_BASE_URL);

  protected readonly projectsResource = httpResource<readonly Project[]>(
    () => `${this.apiBaseUrl}/projects`,
  );

  protected readonly isProjectsRequestInProgress = computed(() =>
    this.projectsResource.isLoading(),
  );

  protected readonly hasProjectsRequestFailed = computed(
    () => this.projectsResource.status() === 'error',
  );

  protected readonly loadedProjects = computed<readonly Project[]>(() =>
    this.projectsResource.hasValue() ? this.projectsResource.value() : [],
  );

  protected retryLoadingProjects(): void {
    this.projectsResource.reload();
  }
}
