import { createProjectTestData } from '../testing/project-test-data';
import { collectDistinctLanguages, collectDistinctTopics, filterProjects } from './filter-projects';
import { EMPTY_PROJECT_FILTER_CRITERIA } from './project-filter-criteria';

describe('filterProjects', () => {
  const portfolioProject = createProjectTestData({
    name: 'portfolio',
    description: 'Personal site',
    primaryLanguage: 'TypeScript',
    topics: ['angular', 'dotnet'],
  });
  const trackerProject = createProjectTestData({
    name: 'task-tracker',
    description: null,
    primaryLanguage: 'C#',
    topics: ['dotnet'],
  });
  const allProjects = [portfolioProject, trackerProject];

  it('returns every project when no criteria are active', () => {
    expect(filterProjects(allProjects, EMPTY_PROJECT_FILTER_CRITERIA)).toEqual(allProjects);
  });

  it('matches search text against the name ignoring case', () => {
    const matches = filterProjects(allProjects, {
      ...EMPTY_PROJECT_FILTER_CRITERIA,
      searchText: 'TRACKER',
    });

    expect(matches).toEqual([trackerProject]);
  });

  it('matches search text against the description', () => {
    const matches = filterProjects(allProjects, {
      ...EMPTY_PROJECT_FILTER_CRITERIA,
      searchText: 'personal',
    });

    expect(matches).toEqual([portfolioProject]);
  });

  it('ignores surrounding whitespace in the search text', () => {
    const matches = filterProjects(allProjects, {
      ...EMPTY_PROJECT_FILTER_CRITERIA,
      searchText: '  tracker ',
    });

    expect(matches).toEqual([trackerProject]);
  });

  it('filters by language', () => {
    const matches = filterProjects(allProjects, {
      ...EMPTY_PROJECT_FILTER_CRITERIA,
      language: 'C#',
    });

    expect(matches).toEqual([trackerProject]);
  });

  it('filters by topic', () => {
    const matches = filterProjects(allProjects, {
      ...EMPTY_PROJECT_FILTER_CRITERIA,
      topic: 'angular',
    });

    expect(matches).toEqual([portfolioProject]);
  });

  it('combines every criterion', () => {
    const matches = filterProjects(allProjects, {
      searchText: 'port',
      language: 'C#',
      topic: 'dotnet',
    });

    expect(matches).toEqual([]);
  });

  it('collects sorted distinct languages without nulls', () => {
    const languages = collectDistinctLanguages([
      portfolioProject,
      trackerProject,
      createProjectTestData({ primaryLanguage: null }),
      createProjectTestData({ primaryLanguage: 'C#' }),
    ]);

    expect(languages).toEqual(['C#', 'TypeScript']);
  });

  it('collects sorted distinct topics', () => {
    expect(collectDistinctTopics(allProjects)).toEqual(['angular', 'dotnet']);
  });
});
