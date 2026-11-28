import { Project } from '../models/project';

export function createProjectTestData(projectOverrides: Partial<Project> = {}): Project {
  return {
    name: 'portfolio',
    description: 'Personal portfolio built with ASP.NET Core and Angular',
    primaryLanguage: 'TypeScript',
    topics: ['angular', 'dotnet'],
    starCount: 12,
    lastPushedAt: '2026-11-20T10:00:00Z',
    repositoryUrl: 'https://github.com/octocat/portfolio',
    homepageUrl: 'https://octocat.dev',
    isFeatured: false,
    ...projectOverrides,
  };
}
