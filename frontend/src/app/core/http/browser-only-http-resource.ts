import { isPlatformBrowser } from '@angular/common';
import { HttpResourceRef, httpResource } from '@angular/common/http';
import { PLATFORM_ID, Resource, inject } from '@angular/core';

export function browserOnlyHttpResource<ResponseBody>(
  buildRequestUrl: () => string,
): HttpResourceRef<ResponseBody | undefined> {
  const isBrowserPlatform = isPlatformBrowser(inject(PLATFORM_ID));

  return httpResource<ResponseBody>(() => (isBrowserPlatform ? buildRequestUrl() : undefined));
}

export function isResourceAwaitingResponse(resource: Resource<unknown>): boolean {
  return resource.isLoading() || resource.status() === 'idle';
}
