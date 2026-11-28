import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { LanguageService } from '../../core/i18n/language.service';
import { SUPPORTED_LANGUAGES, SupportedLanguage } from '../../core/i18n/supported-language';
import { TranslatePipe } from '../../core/i18n/translate.pipe';
import { TranslationKey } from '../../core/i18n/translations/english-translations';

interface LanguageOption {
  readonly language: SupportedLanguage;
  readonly shortLabel: string;
  readonly accessibleLabelKey: TranslationKey;
  readonly htmlLang: string;
}

const LANGUAGE_OPTION_DETAILS: Record<SupportedLanguage, Omit<LanguageOption, 'language'>> = {
  en: { shortLabel: 'EN', accessibleLabelKey: 'language.englishLabel', htmlLang: 'en' },
  pt: { shortLabel: 'PT', accessibleLabelKey: 'language.portugueseLabel', htmlLang: 'pt-BR' },
};

@Component({
  selector: 'app-language-switcher',
  imports: [TranslatePipe],
  templateUrl: './language-switcher.html',
  styleUrl: './language-switcher.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LanguageSwitcher {
  protected readonly languageService = inject(LanguageService);

  protected readonly languageOptions: readonly LanguageOption[] = SUPPORTED_LANGUAGES.map(
    (language) => ({ language, ...LANGUAGE_OPTION_DETAILS[language] }),
  );

  protected selectLanguage(language: SupportedLanguage): void {
    this.languageService.selectLanguage(language);
  }
}
