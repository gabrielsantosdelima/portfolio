import { Pipe, PipeTransform, inject } from '@angular/core';
import { TranslationParameters, TranslationService } from './translation.service';
import { TranslationKey } from './translations/english-translations';

@Pipe({ name: 'translate', pure: false })
export class TranslatePipe implements PipeTransform {
  private readonly translationService = inject(TranslationService);

  transform(translationKey: TranslationKey, parameters?: TranslationParameters): string {
    return this.translationService.translate(translationKey, parameters);
  }
}
