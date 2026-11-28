import { Article } from '../models/article';

export function createArticleTestData(articleOverrides: Partial<Article> = {}): Article {
  return {
    title: 'Building a portfolio with .NET and Angular',
    url: 'https://dev.to/octocat/building-a-portfolio',
    publishedAt: '2026-11-20T10:00:00+00:00',
    summary: 'A short introduction to the stack.',
    tags: ['dotnet', 'angular'],
    ...articleOverrides,
  };
}
