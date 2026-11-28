import { Routes } from '@angular/router';

export const EXPERIENCE_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./experience-page/experience-page').then(
        (experiencePageModule) => experiencePageModule.ExperiencePage,
      ),
  },
];
