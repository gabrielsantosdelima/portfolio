import { DOCUMENT, isPlatformBrowser } from '@angular/common';
import { Injectable, PLATFORM_ID, inject } from '@angular/core';
import { ANALYTICS_CONFIGURATION, AnalyticsConfiguration } from './analytics-configuration.token';

export const RESUME_DOWNLOAD_EVENT_NAME = 'Resume Download';

type AnalyticsEventProperties = Readonly<Record<string, string | number | boolean>>;

interface AnalyticsEventQueue {
  (eventName: string, options?: { props: AnalyticsEventProperties }): void;
  q?: unknown[];
}

interface AnalyticsWindow extends Window {
  plausible?: AnalyticsEventQueue;
}

export function hasDoNotTrackEnabled(browserWindow: Window): boolean {
  const legacyNavigator = browserWindow.navigator as Navigator & { msDoNotTrack?: string };
  const legacyWindow = browserWindow as Window & { doNotTrack?: string };
  const doNotTrackSignals = [
    legacyNavigator.doNotTrack,
    legacyWindow.doNotTrack,
    legacyNavigator.msDoNotTrack,
  ];

  return doNotTrackSignals.some((signal) => signal === '1' || signal === 'yes');
}

function isUsableConfiguration(configuration: AnalyticsConfiguration): boolean {
  return (
    configuration.domain.trim() !== '' && configuration.scriptUrl.trim().startsWith('https://')
  );
}

@Injectable({ providedIn: 'root' })
export class AnalyticsService {
  private readonly document = inject(DOCUMENT);
  private readonly configuration = inject(ANALYTICS_CONFIGURATION);
  private readonly isBrowserPlatform = isPlatformBrowser(inject(PLATFORM_ID));

  private isTrackingActive = false;

  startTrackingWhenConfiguredAndAllowed(): void {
    const browserWindow = this.document.defaultView as AnalyticsWindow | null;
    if (
      !this.isBrowserPlatform ||
      browserWindow === null ||
      this.isTrackingActive ||
      !isUsableConfiguration(this.configuration) ||
      hasDoNotTrackEnabled(browserWindow)
    ) {
      return;
    }

    browserWindow.plausible ??= this.createEventQueue(browserWindow);
    this.document.head.appendChild(this.createAnalyticsScript());
    this.isTrackingActive = true;
  }

  trackEvent(eventName: string, eventProperties?: AnalyticsEventProperties): void {
    if (!this.isTrackingActive) {
      return;
    }

    const browserWindow = this.document.defaultView as AnalyticsWindow | null;
    browserWindow?.plausible?.(
      eventName,
      eventProperties === undefined ? undefined : { props: eventProperties },
    );
  }

  private createEventQueue(browserWindow: AnalyticsWindow): AnalyticsEventQueue {
    const eventQueue: AnalyticsEventQueue = (...queuedArguments) => {
      (browserWindow.plausible!.q ??= []).push(queuedArguments);
    };

    return eventQueue;
  }

  private createAnalyticsScript(): HTMLScriptElement {
    const analyticsScript = this.document.createElement('script');
    analyticsScript.defer = true;
    analyticsScript.src = this.configuration.scriptUrl.trim();
    analyticsScript.setAttribute('data-domain', this.configuration.domain.trim());

    return analyticsScript;
  }
}
