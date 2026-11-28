import { Injectable, inject } from '@angular/core';
import { LanguageService } from './language.service';
import { SupportedLanguage } from './supported-language';
import { ENGLISH_TRANSLATIONS, TranslationKey } from './translations/english-translations';
import { PORTUGUESE_TRANSLATIONS } from './translations/portuguese-translations';

export type TranslationParameters = Readonly<Record<string, string | number>>;

const TRANSLATIONS_BY_LANGUAGE: Record<
  SupportedLanguage,
  Readonly<Record<TranslationKey, string>>
> = {
  en: ENGLISH_TRANSLATIONS,
  pt: PORTUGUESE_TRANSLATIONS,
};

@Injectable({ providedIn: 'root' })
export class TranslationService {
  private readonly languageService = inject(LanguageService);

  translate(translationKey: TranslationKey, parameters: TranslationParameters = {}): string {
    const translationTemplate =
      TRANSLATIONS_BY_LANGUAGE[this.languageService.currentLanguage()][translationKey];

    return Object.entries(parameters).reduce(
      (interpolatedText, [parameterName, parameterValue]) =>
        interpolatedText.replaceAll(`{${parameterName}}`, String(parameterValue)),
      translationTemplate,
    );
  }
}
