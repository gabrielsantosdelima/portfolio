import { isPlatformBrowser } from '@angular/common';
import { Injectable, PLATFORM_ID, inject } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class BrowserLocalStorage {
  private readonly isBrowserPlatform = isPlatformBrowser(inject(PLATFORM_ID));

  readItem(storageKey: string): string | null {
    if (!this.isBrowserPlatform) {
      return null;
    }

    try {
      return window.localStorage.getItem(storageKey);
    } catch {
      return null;
    }
  }

  writeItem(storageKey: string, storageValue: string): void {
    if (!this.isBrowserPlatform) {
      return;
    }

    try {
      window.localStorage.setItem(storageKey, storageValue);
    } catch {
      return;
    }
  }
}
