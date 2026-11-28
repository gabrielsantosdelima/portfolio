import { DOCUMENT, registerLocaleData } from '@angular/common';
import localePortugueseBrazil from '@angular/common/locales/pt';
import { Injectable, computed, effect, inject, signal } from '@angular/core';
import { BrowserLocalStorage } from '../storage/browser-local-storage';
import {
  DEFAULT_LANGUAGE,
  LANGUAGE_FORMATTING_LOCALES,
  LANGUAGE_HTML_LANG_ATTRIBUTES,
  SupportedLanguage,
  isSupportedLanguage,
  resolveLanguageFromBrowserLanguages,
} from './supported-language';

registerLocaleData(localePortugueseBrazil, 'pt-BR');

export const LANGUAGE_STORAGE_KEY = 'portfolio.language';

@Injectable({ providedIn: 'root' })
export class LanguageService {
  private readonly browserLocalStorage = inject(BrowserLocalStorage);
  private readonly document = inject(DOCUMENT);

  private readonly selectedLanguage = signal<SupportedLanguage>(this.resolveInitialLanguage());

  readonly currentLanguage = this.selectedLanguage.asReadonly();
  readonly formattingLocale = computed(() => LANGUAGE_FORMATTING_LOCALES[this.selectedLanguage()]);

  constructor() {
    effect(() => {
      this.document.documentElement.lang = LANGUAGE_HTML_LANG_ATTRIBUTES[this.selectedLanguage()];
    });
  }

  selectLanguage(language: SupportedLanguage): void {
    this.selectedLanguage.set(language);
    this.browserLocalStorage.writeItem(LANGUAGE_STORAGE_KEY, language);
  }

  buildLocalizedContentUrl(contentUrl: string): string {
    return this.selectedLanguage() === DEFAULT_LANGUAGE
      ? contentUrl
      : `${contentUrl}?lang=${this.selectedLanguage()}`;
  }

  private resolveInitialLanguage(): SupportedLanguage {
    const storedLanguage = this.browserLocalStorage.readItem(LANGUAGE_STORAGE_KEY);
    if (isSupportedLanguage(storedLanguage)) {
      return storedLanguage;
    }

    const browserLanguages = this.document.defaultView?.navigator?.languages ?? [];
    return resolveLanguageFromBrowserLanguages(browserLanguages);
  }
}
