import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import {
  browserOnlyHttpResource,
  isResourceAwaitingResponse,
} from '../../../core/http/browser-only-http-resource';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import {
  collectDistinctLanguages,
  collectDistinctTopics,
  filterProjects,
} from '../filtering/filter-projects';
import {
  EMPTY_PROJECT_FILTER_CRITERIA,
  ProjectFilterCriteria,
} from '../filtering/project-filter-criteria';
import { Project } from '../models/project';
import { ProjectCardList } from '../project-card-list/project-card-list';
import { ProjectCardSkeletonList } from '../project-card-skeleton-list/project-card-skeleton-list';
import { ProjectsEmptyState } from '../projects-empty-state/projects-empty-state';
import { ProjectsErrorState } from '../projects-error-state/projects-error-state';
import { ProjectsFilterBar } from '../projects-filter-bar/projects-filter-bar';
import { ProjectsNoMatches } from '../projects-no-matches/projects-no-matches';

@Component({
  selector: 'app-projects-page',
  imports: [
    ProjectCardList,
    ProjectCardSkeletonList,
    ProjectsEmptyState,
    ProjectsErrorState,
    ProjectsFilterBar,
    ProjectsNoMatches,
    TranslatePipe,
  ],
  templateUrl: './projects-page.html',
  styleUrl: './projects-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectsPage {
  private readonly apiBaseUrl = inject(API_BASE_URL);

  protected readonly projectsResource = browserOnlyHttpResource<readonly Project[]>(
    () => `${this.apiBaseUrl}/projects`,
  );

  protected readonly filterCriteria = signal<ProjectFilterCriteria>(EMPTY_PROJECT_FILTER_CRITERIA);

  protected readonly isProjectsRequestInProgress = computed(() =>
    isResourceAwaitingResponse(this.projectsResource),
  );

  protected readonly hasProjectsRequestFailed = computed(
    () => this.projectsResource.status() === 'error',
  );

  protected readonly loadedProjects = computed<readonly Project[]>(() =>
    this.projectsResource.hasValue() ? this.projectsResource.value() : [],
  );

  protected readonly availableLanguages = computed(() =>
    collectDistinctLanguages(this.loadedProjects()),
  );

  protected readonly availableTopics = computed(() => collectDistinctTopics(this.loadedProjects()));

  protected readonly visibleProjects = computed(() =>
    filterProjects(this.loadedProjects(), this.filterCriteria()),
  );

  protected retryLoadingProjects(): void {
    this.projectsResource.reload();
  }

  protected applyFilterCriteria(criteria: ProjectFilterCriteria): void {
    this.filterCriteria.set(criteria);
  }

  protected clearFilters(): void {
    this.filterCriteria.set(EMPTY_PROJECT_FILTER_CRITERIA);
  }
}
