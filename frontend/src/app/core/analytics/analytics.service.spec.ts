import { PLATFORM_ID } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { ANALYTICS_CONFIGURATION, AnalyticsConfiguration } from './analytics-configuration.token';
import { AnalyticsService, hasDoNotTrackEnabled } from './analytics.service';

const ENABLED_CONFIGURATION: AnalyticsConfiguration = {
  scriptUrl: 'https://analytics.example/js/script.js',
  domain: 'portfolio.example',
};

type PlausibleWindow = Window & { plausible?: unknown };

describe('AnalyticsService', () => {
  afterEach(() => {
    vi.restoreAllMocks();
    document.head.querySelectorAll('script[data-domain]').forEach((script) => script.remove());
    Reflect.deleteProperty(window as PlausibleWindow, 'plausible');
    Reflect.deleteProperty(window.navigator, 'doNotTrack');
  });

  function configure(
    configuration: AnalyticsConfiguration,
    platformId = 'browser',
  ): AnalyticsService {
    TestBed.configureTestingModule({
      providers: [
        { provide: ANALYTICS_CONFIGURATION, useValue: configuration },
        { provide: PLATFORM_ID, useValue: platformId },
      ],
    });
    return TestBed.inject(AnalyticsService);
  }

  function findAnalyticsScripts(): NodeListOf<HTMLScriptElement> {
    return document.head.querySelectorAll('script[data-domain]');
  }

  it('injects nothing by default, so development and tests send no analytics', () => {
    TestBed.inject(AnalyticsService).startTrackingWhenConfiguredAndAllowed();

    expect(findAnalyticsScripts()).toHaveLength(0);
    expect((window as PlausibleWindow).plausible).toBeUndefined();
  });

  it.each([
    [{ scriptUrl: ENABLED_CONFIGURATION.scriptUrl, domain: '' }],
    [{ scriptUrl: '', domain: ENABLED_CONFIGURATION.domain }],
    [{ scriptUrl: 'http://analytics.example/script.js', domain: ENABLED_CONFIGURATION.domain }],
    [{ scriptUrl: 'javascript:alert(1)', domain: ENABLED_CONFIGURATION.domain }],
  ])('refuses an incomplete or insecure configuration %j', (configuration) => {
    configure(configuration).startTrackingWhenConfiguredAndAllowed();

    expect(findAnalyticsScripts()).toHaveLength(0);
  });

  it('injects a deferred cookieless script with the configured domain exactly once', () => {
    const analyticsService = configure(ENABLED_CONFIGURATION);

    analyticsService.startTrackingWhenConfiguredAndAllowed();
    analyticsService.startTrackingWhenConfiguredAndAllowed();

    const scripts = findAnalyticsScripts();
    expect(scripts).toHaveLength(1);
    expect(scripts[0].src).toBe(ENABLED_CONFIGURATION.scriptUrl);
    expect(scripts[0].defer).toBe(true);
    expect(scripts[0].getAttribute('data-domain')).toBe(ENABLED_CONFIGURATION.domain);
  });

  it('injects nothing when the visitor sends Do Not Track', () => {
    Object.defineProperty(window.navigator, 'doNotTrack', { value: '1', configurable: true });

    configure(ENABLED_CONFIGURATION).startTrackingWhenConfiguredAndAllowed();

    expect(findAnalyticsScripts()).toHaveLength(0);
  });

  it('injects nothing outside the browser', () => {
    configure(ENABLED_CONFIGURATION, 'server').startTrackingWhenConfiguredAndAllowed();

    expect(findAnalyticsScripts()).toHaveLength(0);
  });

  it('queues custom events until the script loads, with optional properties', () => {
    const analyticsService = configure(ENABLED_CONFIGURATION);
    analyticsService.startTrackingWhenConfiguredAndAllowed();

    analyticsService.trackEvent('Resume Download');
    analyticsService.trackEvent('Other', { source: 'footer' });

    const queuedCalls = (window as unknown as { plausible: { q: unknown[][] } }).plausible.q;
    expect(queuedCalls).toEqual([
      ['Resume Download', undefined],
      ['Other', { props: { source: 'footer' } }],
    ]);
  });

  it('ignores events while tracking is inactive', () => {
    const analyticsService = TestBed.inject(AnalyticsService);

    expect(() => analyticsService.trackEvent('Resume Download')).not.toThrow();
    expect((window as PlausibleWindow).plausible).toBeUndefined();
  });
});

describe('hasDoNotTrackEnabled', () => {
  it.each([
    [{ navigator: { doNotTrack: '1' } }, true],
    [{ navigator: { doNotTrack: 'yes' } }, true],
    [{ navigator: { msDoNotTrack: '1' } }, true],
    [{ navigator: {}, doNotTrack: '1' }, true],
    [{ navigator: { doNotTrack: '0' } }, false],
    [{ navigator: { doNotTrack: null } }, false],
    [{ navigator: {} }, false],
  ])('reads %j as %s', (fakeWindow, expectedResult) => {
    expect(hasDoNotTrackEnabled(fakeWindow as unknown as Window)).toBe(expectedResult);
  });
});
