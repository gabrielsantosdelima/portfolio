import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { ExperienceTimeline } from '../experience-timeline/experience-timeline';
import { ExperienceEntry } from '../models/experience-entry';

@Component({
  selector: 'app-experience-page',
  imports: [ExperienceTimeline],
  templateUrl: './experience-page.html',
  styleUrl: './experience-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ExperiencePage {
  private readonly apiBaseUrl = inject(API_BASE_URL);

  protected readonly experienceResource = httpResource<readonly ExperienceEntry[]>(
    () => `${this.apiBaseUrl}/experience`,
  );

  protected readonly isExperienceRequestInProgress = computed(() =>
    this.experienceResource.isLoading(),
  );

  protected readonly hasExperienceRequestFailed = computed(
    () => this.experienceResource.status() === 'error',
  );

  protected readonly loadedExperienceEntries = computed<readonly ExperienceEntry[]>(() =>
    this.experienceResource.hasValue() ? this.experienceResource.value() : [],
  );

  protected retryLoadingExperience(): void {
    this.experienceResource.reload();
  }
}
