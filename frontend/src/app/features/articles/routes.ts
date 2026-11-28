import { Routes } from '@angular/router';
import { allowArticlesRouteOnlyWhenArticlesExist } from './articles-route.guard';

export const ARTICLES_ROUTES: Routes = [
  {
    path: '',
    canActivate: [allowArticlesRouteOnlyWhenArticlesExist],
    loadComponent: () =>
      import('./articles-page/articles-page').then(
        (articlesPageModule) => articlesPageModule.ArticlesPage,
      ),
  },
];
