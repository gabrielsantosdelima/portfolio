import { DatePipe } from '@angular/common';
import { ChangeDetectionStrategy, Component, computed, input } from '@angular/core';
import { ExperienceEntry } from '../models/experience-entry';

interface ExperienceGroup {
  readonly heading: string;
  readonly entries: readonly ExperienceEntry[];
}

@Component({
  selector: 'app-experience-timeline',
  imports: [DatePipe],
  templateUrl: './experience-timeline.html',
  styleUrl: './experience-timeline.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ExperienceTimeline {
  readonly experienceEntries = input.required<readonly ExperienceEntry[]>();

  protected readonly experienceGroups = computed<readonly ExperienceGroup[]>(() => {
    const groups: readonly ExperienceGroup[] = [
      {
        heading: 'Work',
        entries: this.experienceEntries().filter((entry) => entry.kind === 'work'),
      },
      {
        heading: 'Education',
        entries: this.experienceEntries().filter((entry) => entry.kind === 'education'),
      },
    ];
    return groups.filter((group) => group.entries.length > 0);
  });
}
