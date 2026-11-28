import { TestBed } from '@angular/core/testing';
import { LANGUAGE_STORAGE_KEY, LanguageService } from './language.service';
import { resolveLanguageFromBrowserLanguages } from './supported-language';

describe('LanguageService', () => {
  afterEach(() => {
    vi.restoreAllMocks();
    window.localStorage.clear();
    document.documentElement.lang = 'en';
  });

  it('prefers a stored language over the browser language', () => {
    window.localStorage.setItem(LANGUAGE_STORAGE_KEY, 'pt');

    expect(TestBed.inject(LanguageService).currentLanguage()).toBe('pt');
  });

  it('ignores a stored value that is not a supported language', () => {
    window.localStorage.setItem(LANGUAGE_STORAGE_KEY, 'fr');

    expect(TestBed.inject(LanguageService).currentLanguage()).toBe('en');
  });

  it('falls back to the browser language when nothing is stored', () => {
    vi.spyOn(window.navigator, 'languages', 'get').mockReturnValue(['pt-BR', 'en']);

    expect(TestBed.inject(LanguageService).currentLanguage()).toBe('pt');
  });

  it('sets the document language attribute for the selected language', async () => {
    const languageService = TestBed.inject(LanguageService);

    languageService.selectLanguage('pt');
    TestBed.tick();

    expect(document.documentElement.lang).toBe('pt-BR');
  });

  it('appends the language query only for non-default languages', () => {
    const languageService = TestBed.inject(LanguageService);

    expect(languageService.buildLocalizedContentUrl('/api/about')).toBe('/api/about');

    languageService.selectLanguage('pt');

    expect(languageService.buildLocalizedContentUrl('/api/about')).toBe('/api/about?lang=pt');
  });

  it('keeps the language working when storage is unavailable', () => {
    vi.spyOn(Storage.prototype, 'setItem').mockImplementation(() => {
      throw new DOMException('blocked', 'SecurityError');
    });
    const languageService = TestBed.inject(LanguageService);

    expect(() => languageService.selectLanguage('pt')).not.toThrow();
    expect(languageService.currentLanguage()).toBe('pt');
  });
});

describe('resolveLanguageFromBrowserLanguages', () => {
  it('picks the first supported language in preference order', () => {
    expect(resolveLanguageFromBrowserLanguages(['fr-FR', 'pt-PT', 'en-US'])).toBe('pt');
  });

  it('defaults to english when no browser language is supported', () => {
    expect(resolveLanguageFromBrowserLanguages(['fr-FR', 'de'])).toBe('en');
  });
});
