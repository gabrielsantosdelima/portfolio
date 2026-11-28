export type ExperienceKind = 'work' | 'education';

export interface ExperienceEntry {
  readonly kind: ExperienceKind;
  readonly title: string;
  readonly organization: string;
  readonly location: string | null;
  readonly startDate: string;
  readonly endDate: string | null;
  readonly isCurrent: boolean;
  readonly summary: string | null;
  readonly highlights: readonly string[];
}
