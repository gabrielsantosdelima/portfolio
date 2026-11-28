import { InjectionToken } from '@angular/core';

export interface AnalyticsConfiguration {
  readonly scriptUrl: string;
  readonly domain: string;
}

export const ANALYTICS_CONFIGURATION = new InjectionToken<AnalyticsConfiguration>(
  'ANALYTICS_CONFIGURATION',
  {
    providedIn: 'root',
    factory: () => ({ scriptUrl: '', domain: '' }),
  },
);
