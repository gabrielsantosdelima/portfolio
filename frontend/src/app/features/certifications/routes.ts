import { Routes } from '@angular/router';

export const CERTIFICATIONS_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () =>
      import('./certifications-page/certifications-page').then(
        (certificationsPageModule) => certificationsPageModule.CertificationsPage,
      ),
  },
];
