import { ChangeDetectionStrategy, Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';
import { TranslatePipe } from '../../core/i18n/translate.pipe';
import { TranslationKey } from '../../core/i18n/translations/english-translations';
import { LanguageSwitcher } from '../language-switcher/language-switcher';

interface NavigationEntry {
  readonly labelKey: TranslationKey;
  readonly path: string;
}

@Component({
  selector: 'app-site-header',
  imports: [RouterLink, RouterLinkActive, TranslatePipe, LanguageSwitcher],
  templateUrl: './site-header.html',
  styleUrl: './site-header.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SiteHeader {
  protected readonly navigationEntries: readonly NavigationEntry[] = [
    { labelKey: 'navigation.projects', path: '/projects' },
    { labelKey: 'navigation.skills', path: '/skills' },
    { labelKey: 'navigation.experience', path: '/experience' },
    { labelKey: 'navigation.certifications', path: '/certifications' },
    { labelKey: 'navigation.articles', path: '/articles' },
    { labelKey: 'navigation.about', path: '/about' },
  ];
}
