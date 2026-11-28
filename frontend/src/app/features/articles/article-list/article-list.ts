import { LocalizedDatePipe } from '../../../core/i18n/localized-date.pipe';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { Article } from '../models/article';

@Component({
  selector: 'app-article-list',
  imports: [LocalizedDatePipe, TranslatePipe],
  templateUrl: './article-list.html',
  styleUrl: './article-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ArticleList {
  readonly articles = input.required<readonly Article[]>();
}
