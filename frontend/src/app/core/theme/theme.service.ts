import { DOCUMENT, isPlatformBrowser } from '@angular/common';
import { Injectable, PLATFORM_ID, computed, effect, inject, signal } from '@angular/core';
import { BrowserLocalStorage } from '../storage/browser-local-storage';
import { ColorTheme, isColorTheme } from './color-theme';

export const THEME_STORAGE_KEY = 'portfolio.theme';

const DARK_COLOR_SCHEME_QUERY = '(prefers-color-scheme: dark)';

@Injectable({ providedIn: 'root' })
export class ThemeService {
  private readonly browserLocalStorage = inject(BrowserLocalStorage);
  private readonly document = inject(DOCUMENT);
  private readonly isBrowserPlatform = isPlatformBrowser(inject(PLATFORM_ID));

  private readonly explicitTheme = signal<ColorTheme | null>(this.readStoredTheme());
  private readonly isSystemPreferenceDark = signal(this.readSystemPreferenceIsDark());

  readonly effectiveTheme = computed<ColorTheme>(
    () => this.explicitTheme() ?? (this.isSystemPreferenceDark() ? 'dark' : 'light'),
  );

  constructor() {
    effect(() => {
      const explicitTheme = this.explicitTheme();
      const rootElement = this.document.documentElement;
      if (explicitTheme === null) {
        rootElement.removeAttribute('data-theme');
        return;
      }
      rootElement.setAttribute('data-theme', explicitTheme);
    });

    this.followSystemPreferenceChanges();
  }

  toggleTheme(): void {
    const nextTheme: ColorTheme = this.effectiveTheme() === 'dark' ? 'light' : 'dark';
    this.explicitTheme.set(nextTheme);
    this.browserLocalStorage.writeItem(THEME_STORAGE_KEY, nextTheme);
  }

  private readStoredTheme(): ColorTheme | null {
    const storedTheme = this.browserLocalStorage.readItem(THEME_STORAGE_KEY);
    return isColorTheme(storedTheme) ? storedTheme : null;
  }

  private readSystemPreferenceIsDark(): boolean {
    return this.findDarkColorSchemeQuery()?.matches ?? false;
  }

  private followSystemPreferenceChanges(): void {
    this.findDarkColorSchemeQuery()?.addEventListener('change', (changeEvent) => {
      this.isSystemPreferenceDark.set(changeEvent.matches);
    });
  }

  private findDarkColorSchemeQuery(): MediaQueryList | null {
    if (!this.isBrowserPlatform || typeof window.matchMedia !== 'function') {
      return null;
    }

    return window.matchMedia(DARK_COLOR_SCHEME_QUERY);
  }
}
