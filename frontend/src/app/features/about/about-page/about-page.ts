import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { httpResource } from '@angular/common/http';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { LanguageService } from '../../../core/i18n/language.service';
import { AboutProfileCard } from '../about-profile-card/about-profile-card';
import { AboutProfile } from '../models/about-profile';

@Component({
  selector: 'app-about-page',
  imports: [AboutProfileCard, TranslatePipe],
  templateUrl: './about-page.html',
  styleUrl: './about-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AboutPage {
  private readonly apiBaseUrl = inject(API_BASE_URL);
  private readonly languageService = inject(LanguageService);

  protected readonly aboutResource = httpResource<AboutProfile>(() =>
    this.languageService.buildLocalizedContentUrl(`${this.apiBaseUrl}/about`),
  );

  protected readonly isAboutRequestInProgress = computed(() => this.aboutResource.isLoading());

  protected readonly hasAboutRequestFailed = computed(
    () => this.aboutResource.status() === 'error',
  );

  protected readonly loadedAboutProfile = computed<AboutProfile | null>(() =>
    this.aboutResource.hasValue() ? this.aboutResource.value() : null,
  );

  protected retryLoadingAbout(): void {
    this.aboutResource.reload();
  }
}
