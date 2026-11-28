import { InjectionToken } from '@angular/core';

export const SITE_ORIGIN = new InjectionToken<string>('SITE_ORIGIN', {
  providedIn: 'root',
  factory: () => 'https://portfolio.example',
});
