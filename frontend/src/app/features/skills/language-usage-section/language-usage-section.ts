import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import {
  browserOnlyHttpResource,
  isResourceAwaitingResponse,
} from '../../../core/http/browser-only-http-resource';
import { LanguageUsageList } from '../language-usage-list/language-usage-list';
import { LanguageUsage } from '../models/language-usage';

const MAXIMUM_LANGUAGES_SHOWN = 8;

@Component({
  selector: 'app-language-usage-section',
  imports: [LanguageUsageList, TranslatePipe],
  templateUrl: './language-usage-section.html',
  styleUrl: './language-usage-section.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LanguageUsageSection {
  private readonly apiBaseUrl = inject(API_BASE_URL);

  protected readonly languageUsageResource = browserOnlyHttpResource<readonly LanguageUsage[]>(
    () => `${this.apiBaseUrl}/skills/languages`,
  );

  protected readonly isLanguageUsageRequestInProgress = computed(() =>
    isResourceAwaitingResponse(this.languageUsageResource),
  );

  protected readonly hasLanguageUsageRequestFailed = computed(
    () => this.languageUsageResource.status() === 'error',
  );

  protected readonly topLanguageUsages = computed<readonly LanguageUsage[]>(() =>
    this.languageUsageResource.hasValue()
      ? this.languageUsageResource.value().slice(0, MAXIMUM_LANGUAGES_SHOWN)
      : [],
  );

  protected retryLoadingLanguageUsage(): void {
    this.languageUsageResource.reload();
  }
}
