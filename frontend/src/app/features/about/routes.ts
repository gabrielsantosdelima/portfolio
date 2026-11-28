import { Routes } from '@angular/router';

export const ABOUT_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./about-page/about-page').then((aboutPageModule) => aboutPageModule.AboutPage),
  },
];
