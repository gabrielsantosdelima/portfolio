import { LocalizedNumberPipe } from '../../../core/i18n/localized-number.pipe';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { LanguageUsage } from '../models/language-usage';

@Component({
  selector: 'app-language-usage-list',
  imports: [LocalizedNumberPipe],
  templateUrl: './language-usage-list.html',
  styleUrl: './language-usage-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LanguageUsageList {
  readonly languageUsages = input.required<readonly LanguageUsage[]>();
}
