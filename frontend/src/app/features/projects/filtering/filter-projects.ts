import { Project } from '../models/project';
import { ProjectFilterCriteria } from './project-filter-criteria';

function matchesSearchText(project: Project, searchText: string): boolean {
  const normalizedSearchText = searchText.trim().toLowerCase();
  if (normalizedSearchText === '') {
    return true;
  }
  const searchableText = `${project.name} ${project.description ?? ''}`.toLowerCase();
  return searchableText.includes(normalizedSearchText);
}

function matchesLanguage(project: Project, language: string): boolean {
  return language === '' || project.primaryLanguage === language;
}

function matchesTopic(project: Project, topic: string): boolean {
  return topic === '' || project.topics.includes(topic);
}

export function filterProjects(
  projects: readonly Project[],
  criteria: ProjectFilterCriteria,
): readonly Project[] {
  return projects.filter(
    (project) =>
      matchesSearchText(project, criteria.searchText) &&
      matchesLanguage(project, criteria.language) &&
      matchesTopic(project, criteria.topic),
  );
}

export function collectDistinctLanguages(projects: readonly Project[]): readonly string[] {
  const languages = projects
    .map((project) => project.primaryLanguage)
    .filter((language): language is string => language !== null);
  return [...new Set(languages)].sort((first, second) => first.localeCompare(second));
}

export function collectDistinctTopics(projects: readonly Project[]): readonly string[] {
  const topics = projects.flatMap((project) => project.topics);
  return [...new Set(topics)].sort((first, second) => first.localeCompare(second));
}
