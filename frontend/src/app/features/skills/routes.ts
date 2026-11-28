import { Routes } from '@angular/router';

export const SKILLS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./skills-page/skills-page').then((skillsPageModule) => skillsPageModule.SkillsPage),
  },
];
