import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TranslatePipe } from '../../core/i18n/translate.pipe';
import { TranslationKey } from '../../core/i18n/translations/english-translations';
import { ArticlesAvailabilityService } from '../../features/articles/articles-availability.service';
import { LanguageSwitcher } from '../language-switcher/language-switcher';
import { ThemeToggle } from '../theme-toggle/theme-toggle';

interface NavigationEntry {
  readonly labelKey: TranslationKey;
  readonly path: string;
  readonly requiresArticles?: boolean;
}

function withSectionColor(navigationEntry: NavigationEntry) {
  return { ...navigationEntry, color: `var(--color-section-${navigationEntry.path.slice(1)})` };
}

const ALL_NAVIGATION_ENTRIES: readonly NavigationEntry[] = [
  { labelKey: 'navigation.projects', path: '/projects' },
  { labelKey: 'navigation.skills', path: '/skills' },
  { labelKey: 'navigation.experience', path: '/experience' },
  { labelKey: 'navigation.certifications', path: '/certifications' },
  { labelKey: 'navigation.articles', path: '/articles', requiresArticles: true },
  { labelKey: 'navigation.about', path: '/about' },
  { labelKey: 'navigation.contact', path: '/contact' },
];

@Component({
  selector: 'app-site-header',
  imports: [RouterLink, RouterLinkActive, TranslatePipe, LanguageSwitcher, ThemeToggle],
  templateUrl: './site-header.html',
  styleUrl: './site-header.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SiteHeader {
  private readonly articlesAvailability = inject(ArticlesAvailabilityService);

  protected readonly navigationEntries = computed(() =>
    ALL_NAVIGATION_ENTRIES.filter(
      (navigationEntry) =>
        !navigationEntry.requiresArticles || this.articlesAvailability.areArticlesAvailable(),
    ).map(withSectionColor),
  );
}
