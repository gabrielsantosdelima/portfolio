import { Routes } from '@angular/router';
import { buildRouteSeoData } from './core/seo/route-seo-data';

export const routes: Routes = [
  { path: '', pathMatch: 'full', redirectTo: 'projects' },
  {
    path: 'projects',
    data: buildRouteSeoData('navigation.projects', 'seo.projectsDescription'),
    loadChildren: () =>
      import('./features/projects/routes').then(
        (projectsRoutesModule) => projectsRoutesModule.PROJECTS_ROUTES,
      ),
  },
  {
    path: 'experience',
    data: buildRouteSeoData('navigation.experience', 'seo.experienceDescription'),
    loadChildren: () =>
      import('./features/experience/routes').then(
        (experienceRoutesModule) => experienceRoutesModule.EXPERIENCE_ROUTES,
      ),
  },
  {
    path: 'certifications',
    data: buildRouteSeoData('navigation.certifications', 'seo.certificationsDescription'),
    loadChildren: () =>
      import('./features/certifications/routes').then(
        (certificationsRoutesModule) => certificationsRoutesModule.CERTIFICATIONS_ROUTES,
      ),
  },
  {
    path: 'about',
    data: buildRouteSeoData('navigation.about', 'seo.aboutDescription'),
    loadChildren: () =>
      import('./features/about/routes').then((aboutRoutesModule) => aboutRoutesModule.ABOUT_ROUTES),
  },
  {
    path: 'articles',
    data: buildRouteSeoData('navigation.articles', 'seo.articlesDescription'),
    loadChildren: () =>
      import('./features/articles/routes').then(
        (articlesRoutesModule) => articlesRoutesModule.ARTICLES_ROUTES,
      ),
  },
  {
    path: 'contact',
    data: buildRouteSeoData('navigation.contact', 'seo.contactDescription'),
    loadChildren: () =>
      import('./features/contact/routes').then(
        (contactRoutesModule) => contactRoutesModule.CONTACT_ROUTES,
      ),
  },
  {
    path: 'skills',
    data: buildRouteSeoData('navigation.skills', 'seo.skillsDescription'),
    loadChildren: () =>
      import('./features/skills/routes').then(
        (skillsRoutesModule) => skillsRoutesModule.SKILLS_ROUTES,
      ),
  },
];
