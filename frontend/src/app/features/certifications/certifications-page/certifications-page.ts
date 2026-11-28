import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { CertificationList } from '../certification-list/certification-list';
import { Certification } from '../models/certification';

@Component({
  selector: 'app-certifications-page',
  imports: [CertificationList],
  templateUrl: './certifications-page.html',
  styleUrl: './certifications-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CertificationsPage {
  private readonly apiBaseUrl = inject(API_BASE_URL);

  protected readonly certificationsResource = httpResource<readonly Certification[]>(
    () => `${this.apiBaseUrl}/certifications`,
  );

  protected readonly isCertificationsRequestInProgress = computed(() =>
    this.certificationsResource.isLoading(),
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
