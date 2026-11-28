import { formatDate } from '@angular/common';
import { Pipe, PipeTransform, inject } from '@angular/core';
import { LanguageService } from './language.service';

@Pipe({ name: 'localizedDate', pure: false })
export class LocalizedDatePipe implements PipeTransform {
  private readonly languageService = inject(LanguageService);

  transform(dateValue: string | Date, dateFormat: string): string {
    return formatDate(dateValue, dateFormat, this.languageService.formattingLocale());
  }
}
