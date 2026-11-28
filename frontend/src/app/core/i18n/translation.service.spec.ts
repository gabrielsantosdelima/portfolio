import { TestBed } from '@angular/core/testing';
import { LanguageService } from './language.service';
import { TranslationService } from './translation.service';
import { ENGLISH_TRANSLATIONS } from './translations/english-translations';
import { PORTUGUESE_TRANSLATIONS } from './translations/portuguese-translations';

describe('TranslationService', () => {
  afterEach(() => {
    window.localStorage.clear();
    document.documentElement.lang = 'en';
  });

  it('translates and interpolates parameters in the active language', () => {
    const translationService = TestBed.inject(TranslationService);
    const languageService = TestBed.inject(LanguageService);

    expect(translationService.translate('projects.manyStars', { count: 3 })).toBe('3 stars');

    languageService.selectLanguage('pt');

    expect(translationService.translate('projects.manyStars', { count: 3 })).toBe('3 estrelas');
  });

  it('provides a portuguese text for every english key', () => {
    expect(Object.keys(PORTUGUESE_TRANSLATIONS).sort()).toEqual(
      Object.keys(ENGLISH_TRANSLATIONS).sort(),
    );
  });

  it('keeps the same interpolation placeholders in both languages', () => {
    const extractPlaceholders = (text: string): string[] => text.match(/\{\w+\}/g) ?? [];

    for (const [translationKey, englishText] of Object.entries(ENGLISH_TRANSLATIONS)) {
      const portugueseText =
        PORTUGUESE_TRANSLATIONS[translationKey as keyof typeof ENGLISH_TRANSLATIONS];

      expect(extractPlaceholders(portugueseText).sort()).toEqual(
        extractPlaceholders(englishText).sort(),
      );
    }
  });
});
