export interface ProjectFilterCriteria {
  readonly searchText: string;
  readonly language: string;
  readonly topic: string;
}

export const EMPTY_PROJECT_FILTER_CRITERIA: ProjectFilterCriteria = {
  searchText: '',
  language: '',
  topic: '',
};

export function hasActiveProjectFilter(criteria: ProjectFilterCriteria): boolean {
  return criteria.searchText.trim() !== '' || criteria.language !== '' || criteria.topic !== '';
}
