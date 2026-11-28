import { RenderMode, ServerRoute } from '@angular/ssr';

export const serverRoutes: ServerRoute[] = [
  { path: 'projects/:repositoryName', renderMode: RenderMode.Client },
  { path: '**', renderMode: RenderMode.Prerender },
];
