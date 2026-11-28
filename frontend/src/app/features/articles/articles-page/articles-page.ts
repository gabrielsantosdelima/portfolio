import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ArticlesAvailabilityService } from '../articles-availability.service';
import { ArticleList } from '../article-list/article-list';

@Component({
  selector: 'app-articles-page',
  imports: [ArticleList, TranslatePipe],
  templateUrl: './articles-page.html',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ArticlesPage {
  protected readonly articlesAvailability = inject(ArticlesAvailabilityService);
}
