import { DecimalPipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { LanguageUsage } from '../models/language-usage';

@Component({
  selector: 'app-language-usage-list',
  imports: [DecimalPipe],
  templateUrl: './language-usage-list.html',
  styleUrl: './language-usage-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class LanguageUsageList {
  readonly languageUsages = input.required<readonly LanguageUsage[]>();
}
