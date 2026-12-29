import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  afterNextRender,
  computed,
  inject,
  input,
} from '@angular/core';
import gsap from 'gsap';
import { LocalizedDatePipe } from '../../../core/i18n/localized-date.pipe';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { TranslationKey } from '../../../core/i18n/translations/english-translations';
import { MotionService } from '../../../core/motion/motion.service';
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
  private readonly motionService = inject(MotionService);
  private readonly hostElement = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly destroyRef = inject(DestroyRef);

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

  constructor() {
    afterNextRender(() => this.drawTracksWhileScrolling());
  }

  private drawTracksWhileScrolling(): void {
    const revertAnimations = this.motionService.animateWithin(
      this.hostElement.nativeElement,
      () => {
        for (const experienceTrack of gsap.utils.toArray<HTMLElement>('.experience-track')) {
          gsap.from(experienceTrack.querySelector('.experience-track-progress'), {
            scaleY: 0,
            ease: 'none',
            scrollTrigger: {
              trigger: experienceTrack,
              start: 'top 70%',
              end: 'bottom 80%',
              scrub: 0.4,
            },
          });
        }
      },
    );
    this.destroyRef.onDestroy(revertAnimations);
  }
}
