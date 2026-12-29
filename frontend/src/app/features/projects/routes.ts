import { Routes } from '@angular/router';

export const PROJECTS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./projects-landing-page/projects-landing-page').then(
        (projectsLandingPageModule) => projectsLandingPageModule.ProjectsLandingPage,
      ),
  },
  {
    path: ':repositoryName',
    loadComponent: () =>
      import('./project-detail-page/project-detail-page').then(
        (projectDetailPageModule) => projectDetailPageModule.ProjectDetailPage,
      ),
  },
];
