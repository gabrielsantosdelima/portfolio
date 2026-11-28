import { Routes } from '@angular/router';

export const SKILLS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./skills-overview-page/skills-overview-page').then(
        (skillsOverviewPageModule) => skillsOverviewPageModule.SkillsOverviewPage,
      ),
  },
];
