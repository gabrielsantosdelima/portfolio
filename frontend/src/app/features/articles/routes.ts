import { Routes } from '@angular/router';

export const ARTICLES_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./articles-page/articles-page').then(
        (articlesPageModule) => articlesPageModule.ArticlesPage,
      ),
  },
];
