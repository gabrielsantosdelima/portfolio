import { ExperienceEntry } from '../models/experience-entry';

export function createExperienceEntryTestData(
  experienceEntryOverrides: Partial<ExperienceEntry> = {},
): ExperienceEntry {
  return {
    kind: 'work',
    title: 'Software Engineer',
    organization: 'Acme',
    location: 'Lisbon',
    startDate: '2022-05-01',
    endDate: null,
    isCurrent: true,
    summary: 'Built internal tools',
    highlights: ['Shipped the billing rewrite'],
    ...experienceEntryOverrides,
  };
}
