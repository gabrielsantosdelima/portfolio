import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  afterRenderEffect,
  computed,
  inject,
} from '@angular/core';
import gsap from 'gsap';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { browserOnlyHttpResource } from '../../../core/http/browser-only-http-resource';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { MotionService, RevertAnimations } from '../../../core/motion/motion.service';
import { ResumeHighlight } from '../models/resume-highlight';
import { ResumeHighlights } from '../models/resume-highlights';

@Component({
  selector: 'app-impact-results',
  imports: [TranslatePipe],
  templateUrl: './impact-results.html',
  styleUrl: './impact-results.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ImpactResults {
  private readonly apiBaseUrl = inject(API_BASE_URL);
  private readonly motionService = inject(MotionService);
  private readonly hostElement = inject<ElementRef<HTMLElement>>(ElementRef);
  private revertAnimations: RevertAnimations | null = null;

  private readonly highlightsResource = browserOnlyHttpResource<ResumeHighlights>(
    () => `${this.apiBaseUrl}/resume/highlights`,
  );

  private readonly resumeHighlights = computed<ResumeHighlights | null>(() =>
    this.highlightsResource.hasValue() ? this.highlightsResource.value() : null,
  );

  protected readonly volumeHighlight = computed(
    () => this.resumeHighlights()?.volumeHighlight ?? null,
  );

  protected readonly improvementHighlights = computed<readonly ResumeHighlight[]>(
    () => this.resumeHighlights()?.improvementHighlights ?? [],
  );

  protected readonly hasHighlights = computed(
    () => this.volumeHighlight() !== null || this.improvementHighlights().length > 0,
  );

  constructor() {
    afterRenderEffect(() => {
      if (!this.hasHighlights() || this.revertAnimations !== null) {
        return;
      }
      this.revertAnimations = this.animateResultsWhenScrolledIntoView();
    });
    inject(DestroyRef).onDestroy(() => this.revertAnimations?.());
  }

  protected remainingShare(resumeHighlight: ResumeHighlight): number {
    return (100 - resumeHighlight.improvementPercentage) / 100;
  }

  private animateResultsWhenScrolledIntoView(): RevertAnimations {
    const hostElement = this.hostElement.nativeElement;
    return this.motionService.animateWithin(hostElement, () => {
      const revealTimeline = gsap.timeline({
        scrollTrigger: { trigger: hostElement, start: 'top 85%', once: true },
      });
      revealTimeline
        .from('.impact-item', {
          y: 90,
          rotate: 6,
          opacity: 0,
          duration: 0.8,
          ease: 'back.out(1.8)',
          stagger: 0.12,
        })
        .from('.impact-bar-after', { scaleX: 1, duration: 1.4, ease: 'expo.inOut', stagger: 0.12 }, 0.3);
    });
  }
}
