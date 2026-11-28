import { PLATFORM_ID } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { THEME_STORAGE_KEY, ThemeService } from './theme.service';

type SystemPreferenceListener = (changeEvent: { matches: boolean }) => void;

function stubSystemPreference(isDark: boolean): { emitChange: (isDarkNow: boolean) => void } {
  let registeredListener: SystemPreferenceListener | null = null;
  window.matchMedia = (() => ({
    matches: isDark,
    addEventListener: (_eventName: string, listener: SystemPreferenceListener) => {
      registeredListener = listener;
    },
  })) as unknown as typeof window.matchMedia;
  return { emitChange: (isDarkNow) => registeredListener?.({ matches: isDarkNow }) };
}

describe('ThemeService', () => {
  afterEach(() => {
    vi.restoreAllMocks();
    Reflect.deleteProperty(window, 'matchMedia');
    window.localStorage.clear();
    document.documentElement.removeAttribute('data-theme');
  });

  it('follows the system preference when nothing is stored', () => {
    stubSystemPreference(true);

    expect(TestBed.inject(ThemeService).effectiveTheme()).toBe('dark');
  });

  it('defaults to light when the platform cannot report a preference', () => {
    expect(TestBed.inject(ThemeService).effectiveTheme()).toBe('light');
  });

  it('prefers a stored theme over the system preference', () => {
    stubSystemPreference(true);
    window.localStorage.setItem(THEME_STORAGE_KEY, 'light');

    expect(TestBed.inject(ThemeService).effectiveTheme()).toBe('light');
  });

  it('ignores an invalid stored value', () => {
    window.localStorage.setItem(THEME_STORAGE_KEY, 'sepia');

    expect(TestBed.inject(ThemeService).effectiveTheme()).toBe('light');
  });

  it('toggles, persists the choice and marks the document', () => {
    stubSystemPreference(false);
    const themeService = TestBed.inject(ThemeService);

    themeService.toggleTheme();
    TestBed.tick();

    expect(themeService.effectiveTheme()).toBe('dark');
    expect(window.localStorage.getItem(THEME_STORAGE_KEY)).toBe('dark');
    expect(document.documentElement.getAttribute('data-theme')).toBe('dark');
  });

  it('reacts to system preference changes until the user picks a theme', () => {
    const systemPreference = stubSystemPreference(false);
    const themeService = TestBed.inject(ThemeService);

    systemPreference.emitChange(true);

    expect(themeService.effectiveTheme()).toBe('dark');

    themeService.toggleTheme();
    systemPreference.emitChange(true);

    expect(themeService.effectiveTheme()).toBe('light');
  });

  it('keeps working when storage is blocked', () => {
    vi.spyOn(Storage.prototype, 'setItem').mockImplementation(() => {
      throw new DOMException('blocked', 'SecurityError');
    });
    const themeService = TestBed.inject(ThemeService);

    expect(() => themeService.toggleTheme()).not.toThrow();
    expect(themeService.effectiveTheme()).toBe('dark');
  });

  it('touches no browser api on the server', () => {
    TestBed.configureTestingModule({ providers: [{ provide: PLATFORM_ID, useValue: 'server' }] });

    expect(TestBed.inject(ThemeService).effectiveTheme()).toBe('light');
  });
});
