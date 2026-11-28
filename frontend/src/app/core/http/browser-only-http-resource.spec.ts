import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { PLATFORM_ID } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { browserOnlyHttpResource, isResourceAwaitingResponse } from './browser-only-http-resource';

describe('browserOnlyHttpResource', () => {
  function configure(platformId: string): HttpTestingController {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: PLATFORM_ID, useValue: platformId },
      ],
    });
    return TestBed.inject(HttpTestingController);
  }

  it('requests the url in the browser and awaits the response while loading', () => {
    const httpTestingController = configure('browser');
    const resource = TestBed.runInInjectionContext(() =>
      browserOnlyHttpResource<string>(() => '/api/sample'),
    );

    TestBed.tick();

    expect(isResourceAwaitingResponse(resource)).toBe(true);
    httpTestingController.expectOne('/api/sample').flush('ready');
    httpTestingController.verify();
  });

  it('sends no request on the server and reports the resource as awaiting a response', () => {
    const httpTestingController = configure('server');
    const resource = TestBed.runInInjectionContext(() =>
      browserOnlyHttpResource<string>(() => '/api/sample'),
    );

    TestBed.tick();

    httpTestingController.expectNone('/api/sample');
    expect(resource.status()).toBe('idle');
    expect(isResourceAwaitingResponse(resource)).toBe(true);
  });
});
