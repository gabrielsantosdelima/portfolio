import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Certification } from '../models/certification';

@Component({
  selector: 'app-certification-list',
  imports: [DatePipe],
  templateUrl: './certification-list.html',
  styleUrl: './certification-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CertificationList {
  readonly certifications = input.required<readonly Certification[]>();

  protected buildIssuerMonogram(issuer: string): string {
    return issuer
      .split(/\s+/)
      .filter((word) => word.length > 0)
      .slice(0, 2)
      .map((word) => word[0].toUpperCase())
      .join('');
  }
}
