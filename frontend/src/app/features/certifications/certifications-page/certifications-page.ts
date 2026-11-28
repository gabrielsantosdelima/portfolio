import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import {
  browserOnlyHttpResource,
  isResourceAwaitingResponse,
} from '../../../core/http/browser-only-http-resource';
import { LanguageService } from '../../../core/i18n/language.service';
import { CertificationList } from '../certification-list/certification-list';
import { Certification } from '../models/certification';

@Component({
  selector: 'app-certifications-page',
  imports: [CertificationList, TranslatePipe],
  templateUrl: './certifications-page.html',
  styleUrl: './certifications-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CertificationsPage {
  private readonly apiBaseUrl = inject(API_BASE_URL);
  private readonly languageService = inject(LanguageService);

  protected readonly certificationsResource = browserOnlyHttpResource<readonly Certification[]>(
    () => this.languageService.buildLocalizedContentUrl(`${this.apiBaseUrl}/certifications`),
  );

  protected readonly isCertificationsRequestInProgress = computed(() =>
    isResourceAwaitingResponse(this.certificationsResource),
  );

  protected readonly hasCertificationsRequestFailed = computed(
    () => this.certificationsResource.status() === 'error',
  );

  protected readonly loadedCertifications = computed<readonly Certification[]>(() =>
    this.certificationsResource.hasValue() ? this.certificationsResource.value() : [],
  );

  protected retryLoadingCertifications(): void {
    this.certificationsResource.reload();
  }
}
