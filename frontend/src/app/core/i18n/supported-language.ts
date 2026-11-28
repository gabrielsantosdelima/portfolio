export const SUPPORTED_LANGUAGES = ['en', 'pt'] as const;

export type SupportedLanguage = (typeof SUPPORTED_LANGUAGES)[number];

export const DEFAULT_LANGUAGE: SupportedLanguage = 'en';

export const LANGUAGE_HTML_LANG_ATTRIBUTES: Record<SupportedLanguage, string> = {
  en: 'en',
  pt: 'pt-BR',
};

export const LANGUAGE_FORMATTING_LOCALES: Record<SupportedLanguage, string> = {
  en: 'en-US',
  pt: 'pt-BR',
};

export function isSupportedLanguage(candidate: string | null): candidate is SupportedLanguage {
  return SUPPORTED_LANGUAGES.some((supportedLanguage) => supportedLanguage === candidate);
}

export function resolveLanguageFromBrowserLanguages(
  browserLanguages: readonly string[],
): SupportedLanguage {
  for (const browserLanguage of browserLanguages) {
    const primarySubtag = browserLanguage.toLowerCase().split('-')[0];
    if (primarySubtag === 'pt') {
      return 'pt';
    }
    if (primarySubtag === 'en') {
      return 'en';
    }
  }

  return DEFAULT_LANGUAGE;
}
