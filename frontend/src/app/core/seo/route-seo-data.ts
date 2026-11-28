import { TranslationKey } from '../i18n/translations/english-translations';

export interface RouteSeoData {
  readonly titleKey: TranslationKey;
  readonly descriptionKey: TranslationKey;
}

export const ROUTE_SEO_DATA_KEY = 'seo';

export function buildRouteSeoData(
  titleKey: TranslationKey,
  descriptionKey: TranslationKey,
): Record<typeof ROUTE_SEO_DATA_KEY, RouteSeoData> {
  return { [ROUTE_SEO_DATA_KEY]: { titleKey, descriptionKey } };
}
