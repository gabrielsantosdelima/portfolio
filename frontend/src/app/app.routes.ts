import { Routes } from '@angular/router';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'projects' },
  {
    path: 'projects',
    loadChildren: () =>
      import('./features/projects/routes').then(
        (projectsRoutesModule) => projectsRoutesModule.PROJECTS_ROUTES,
      ),
  },
  {
    path: 'experience',
    loadChildren: () =>
      import('./features/experience/routes').then(
        (experienceRoutesModule) => experienceRoutesModule.EXPERIENCE_ROUTES,
      ),
  },
  {
    path: 'certifications',
    loadChildren: () =>
      import('./features/certifications/routes').then(
        (certificationsRoutesModule) => certificationsRoutesModule.CERTIFICATIONS_ROUTES,
      ),
  },
  {
    path: 'about',
    loadChildren: () =>
      import('./features/about/routes').then((aboutRoutesModule) => aboutRoutesModule.ABOUT_ROUTES),
  },
  {
    path: 'articles',
    loadChildren: () =>
      import('./features/articles/routes').then(
        (articlesRoutesModule) => articlesRoutesModule.ARTICLES_ROUTES,
      ),
  },
  {
    path: 'skills',
    loadChildren: () =>
      import('./features/skills/routes').then(
        (skillsRoutesModule) => skillsRoutesModule.SKILLS_ROUTES,
      ),
  },
];
