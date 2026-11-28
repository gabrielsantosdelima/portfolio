import { isPlatformServer } from '@angular/common';
import { PLATFORM_ID, inject } from '@angular/core';
import { toObservable } from '@angular/core/rxjs-interop';
import { CanActivateFn, Router } from '@angular/router';
import { filter, map, take } from 'rxjs';
import { ArticlesAvailabilityService } from './articles-availability.service';

export const allowArticlesRouteOnlyWhenArticlesExist: CanActivateFn = () => {
  if (isPlatformServer(inject(PLATFORM_ID))) {
    return true;
  }

  const articlesAvailability = inject(ArticlesAvailabilityService);
  const router = inject(Router);

  return toObservable(articlesAvailability.hasRequestSettled).pipe(
    filter((hasRequestSettled) => hasRequestSettled),
    take(1),
    map(() => (articlesAvailability.areArticlesAvailable() ? true : router.parseUrl('/'))),
  );
};
