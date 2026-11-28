import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { HttpErrorResponse, httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { RouterLink } from '@angular/router';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { ProjectReadme } from '../models/project-readme';
import { ReadmeContent } from '../readme-content/readme-content';

const NOT_FOUND_STATUS_CODE = 404;

@Component({
  selector: 'app-project-detail-page',
  imports: [ReadmeContent, RouterLink, TranslatePipe],
  templateUrl: './project-detail-page.html',
  styleUrl: './project-detail-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectDetailPage {
  private readonly apiBaseUrl = inject(API_BASE_URL);

  readonly repositoryName = input.required<string>();

  protected readonly readmeResource = httpResource<ProjectReadme>(
    () => `${this.apiBaseUrl}/projects/${encodeURIComponent(this.repositoryName())}/readme`,
  );

  protected readonly isReadmeRequestInProgress = computed(() => this.readmeResource.isLoading());

  protected readonly isProjectMissing = computed(() => {
    const requestError = this.readmeResource.error();
    return (
      requestError instanceof HttpErrorResponse && requestError.status === NOT_FOUND_STATUS_CODE
    );
  });

  protected readonly hasReadmeRequestFailed = computed(
    () => this.readmeResource.status() === 'error' && !this.isProjectMissing(),
  );

  protected readonly loadedProjectReadme = computed<ProjectReadme | null>(() =>
    this.readmeResource.hasValue() ? this.readmeResource.value() : null,
  );

  protected retryLoadingReadme(): void {
    this.readmeResource.reload();
  }
}
