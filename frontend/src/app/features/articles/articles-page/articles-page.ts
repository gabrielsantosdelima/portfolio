import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import {
  browserOnlyHttpResource,
  isResourceAwaitingResponse,
} from '../../../core/http/browser-only-http-resource';
import { ArticleList } from '../article-list/article-list';
import { Article } from '../models/article';

@Component({
  selector: 'app-articles-page',
  imports: [ArticleList, TranslatePipe],
  templateUrl: './articles-page.html',
  styleUrl: './articles-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ArticlesPage {
  private readonly apiBaseUrl = inject(API_BASE_URL);

  protected readonly articlesResource = browserOnlyHttpResource<readonly Article[]>(
    () => `${this.apiBaseUrl}/articles`,
  );

  protected readonly isArticlesRequestInProgress = computed(() =>
    isResourceAwaitingResponse(this.articlesResource),
  );

  protected readonly hasArticlesRequestFailed = computed(
    () => this.articlesResource.status() === 'error',
  );

  protected readonly loadedArticles = computed<readonly Article[]>(() =>
    this.articlesResource.hasValue() ? this.articlesResource.value() : [],
  );

  protected retryLoadingArticles(): void {
    this.articlesResource.reload();
  }
}
