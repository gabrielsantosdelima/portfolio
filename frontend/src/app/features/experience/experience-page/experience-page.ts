import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import {
  browserOnlyHttpResource,
  isResourceAwaitingResponse,
} from '../../../core/http/browser-only-http-resource';
import { LanguageService } from '../../../core/i18n/language.service';
import { ExperienceTimeline } from '../experience-timeline/experience-timeline';
import { ExperienceEntry } from '../models/experience-entry';

@Component({
  selector: 'app-experience-page',
  imports: [ExperienceTimeline, TranslatePipe],
  templateUrl: './experience-page.html',
  styleUrl: './experience-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ExperiencePage {
  private readonly apiBaseUrl = inject(API_BASE_URL);
  private readonly languageService = inject(LanguageService);

  protected readonly experienceResource = browserOnlyHttpResource<readonly ExperienceEntry[]>(() =>
    this.languageService.buildLocalizedContentUrl(`${this.apiBaseUrl}/experience`),
  );

  protected readonly isExperienceRequestInProgress = computed(() =>
    isResourceAwaitingResponse(this.experienceResource),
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
