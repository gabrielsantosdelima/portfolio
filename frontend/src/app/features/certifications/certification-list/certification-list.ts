import { LocalizedDatePipe } from '../../../core/i18n/localized-date.pipe';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Certification } from '../models/certification';

@Component({
  selector: 'app-certification-list',
  imports: [LocalizedDatePipe, TranslatePipe],
  templateUrl: './certification-list.html',
  styleUrl: './certification-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CertificationList {
  readonly certifications = input.required<readonly Certification[]>();

  protected buildIssuerMonogram(issuer: string): string {
    return issuer
      .split(/\s+/)
      .filter((word) => /^[A-Za-z0-9]/.test(word))
      .slice(0, 2)
      .map((word) => word[0].toUpperCase())
      .join('');
  }
}
