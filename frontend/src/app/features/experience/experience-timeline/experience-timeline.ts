import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { LocalizedDatePipe } from '../../../core/i18n/localized-date.pipe';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { TranslationKey } from '../../../core/i18n/translations/english-translations';
import { ExperienceEntry } from '../models/experience-entry';

interface ExperienceGroup {
  readonly kind: ExperienceEntry['kind'];
  readonly headingKey: TranslationKey;
  readonly periodDateFormat: string;
  readonly entries: readonly ExperienceEntry[];
}

@Component({
  selector: 'app-experience-timeline',
  imports: [LocalizedDatePipe, TranslatePipe],
  templateUrl: './experience-timeline.html',
  styleUrl: './experience-timeline.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ExperienceTimeline {
  readonly experienceEntries = input.required<readonly ExperienceEntry[]>();

  protected readonly experienceGroups = computed<readonly ExperienceGroup[]>(() => {
    const groups: readonly ExperienceGroup[] = [
      {
        kind: 'work',
        headingKey: 'experience.workHeading',
        periodDateFormat: 'MMM y',
        entries: this.experienceEntries().filter((entry) => entry.kind === 'work'),
      },
      {
        kind: 'education',
        headingKey: 'experience.educationHeading',
        periodDateFormat: 'y',
        entries: this.experienceEntries().filter((entry) => entry.kind === 'education'),
      },
    ];
    return groups.filter((group) => group.entries.length > 0);
  });
}
