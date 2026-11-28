import { formatNumber } from '@angular/common';
import { Pipe, PipeTransform, inject } from '@angular/core';
import { LanguageService } from './language.service';

@Pipe({ name: 'localizedNumber', pure: false })
export class LocalizedNumberPipe implements PipeTransform {
  private readonly languageService = inject(LanguageService);

  transform(numberValue: number, digitsInfo: string): string {
    return formatNumber(numberValue, this.languageService.formattingLocale(), digitsInfo);
  }
}
