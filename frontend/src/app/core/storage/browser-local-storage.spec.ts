import { PLATFORM_ID } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { BrowserLocalStorage } from './browser-local-storage';

describe('BrowserLocalStorage', () => {
  afterEach(() => {
    vi.restoreAllMocks();
    window.localStorage.clear();
  });

  it('writes and reads an item in the browser', () => {
    const browserLocalStorage = TestBed.inject(BrowserLocalStorage);

    browserLocalStorage.writeItem('sample-key', 'sample-value');

    expect(browserLocalStorage.readItem('sample-key')).toBe('sample-value');
  });

  it('returns null and does not throw when storage access is blocked', () => {
    vi.spyOn(Storage.prototype, 'getItem').mockImplementation(() => {
      throw new DOMException('blocked', 'SecurityError');
    });
    vi.spyOn(Storage.prototype, 'setItem').mockImplementation(() => {
      throw new DOMException('blocked', 'SecurityError');
    });
    const browserLocalStorage = TestBed.inject(BrowserLocalStorage);

    expect(() => browserLocalStorage.writeItem('sample-key', 'sample-value')).not.toThrow();
    expect(browserLocalStorage.readItem('sample-key')).toBeNull();
  });

  it('does nothing outside the browser platform', () => {
    TestBed.configureTestingModule({ providers: [{ provide: PLATFORM_ID, useValue: 'server' }] });
    const browserLocalStorage = TestBed.inject(BrowserLocalStorage);

    browserLocalStorage.writeItem('sample-key', 'sample-value');

    expect(browserLocalStorage.readItem('sample-key')).toBeNull();
    expect(window.localStorage.getItem('sample-key')).toBeNull();
  });
});
