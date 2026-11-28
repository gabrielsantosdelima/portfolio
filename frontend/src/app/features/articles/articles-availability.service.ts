import { Injectable, computed, inject } from '@angular/core';
import { API_BASE_URL } from '../../core/config/api-base-url.token';
import { browserOnlyHttpResource } from '../../core/http/browser-only-http-resource';
import { Article } from './models/article';

@Injectable({ providedIn: 'root' })
export class ArticlesAvailabilityService {
  private readonly apiBaseUrl = inject(API_BASE_URL);

  private readonly articlesResource = browserOnlyHttpResource<readonly Article[]>(
    () => `${this.apiBaseUrl}/articles`,
  );

  readonly hasRequestSettled = computed(() => {
    const requestStatus = this.articlesResource.status();
    return requestStatus === 'resolved' || requestStatus === 'error';
  });

  readonly availableArticles = computed<readonly Article[]>(() =>
    this.articlesResource.hasValue() ? this.articlesResource.value() : [],
  );

  readonly areArticlesAvailable = computed(
    () => this.hasRequestSettled() && this.availableArticles().length > 0,
  );
}
