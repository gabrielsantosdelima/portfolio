import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  effect,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import gsap from 'gsap';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { MotionService } from '../../../core/motion/motion.service';
import { Magnetic } from '../../../shared/motion/magnetic.directive';

const CELEBRATION_DURATION_IN_MILLISECONDS = 1800;
const SPARK_COUNT = 18;

@Component({
  selector: 'app-resume-download-button',
  imports: [TranslatePipe, Magnetic],
  templateUrl: './resume-download-button.html',
  styleUrl: './resume-download-button.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResumeDownloadButton {
  private readonly motionService = inject(MotionService);
  private readonly hostElement = inject<ElementRef<HTMLElement>>(ElementRef);
  private wasDownloadInProgress = false;
  private celebrationTimeout: ReturnType<typeof setTimeout> | undefined;

  readonly isDownloadInProgress = input.required<boolean>();
  readonly hasDownloadFailed = input(false);
  readonly downloadRequested = output<void>();

  protected readonly isCelebrating = signal(false);
  protected readonly sparkIndexes = Array.from({ length: SPARK_COUNT }, (_, index) => index);

  constructor() {
    effect(() => {
      const isDownloadInProgress = this.isDownloadInProgress();
      if (this.wasDownloadInProgress && !isDownloadInProgress && !this.hasDownloadFailed()) {
        this.celebrateFinishedDownload();
      }
      this.wasDownloadInProgress = isDownloadInProgress;
    });
    inject(DestroyRef).onDestroy(() => clearTimeout(this.celebrationTimeout));
  }

  protected requestDownload(): void {
    this.downloadRequested.emit();
  }

  private celebrateFinishedDownload(): void {
    this.isCelebrating.set(true);
    clearTimeout(this.celebrationTimeout);
    this.celebrationTimeout = setTimeout(
      () => this.isCelebrating.set(false),
      CELEBRATION_DURATION_IN_MILLISECONDS,
    );
    this.throwSparks();
  }

  private throwSparks(): void {
    this.motionService.animateWithin(this.hostElement.nativeElement, () => {
      gsap.fromTo(
        '.resume-download-spark',
        { x: 0, y: 0, scale: 1, opacity: 1 },
        {
          x: (index: number) => Math.cos((index / SPARK_COUNT) * Math.PI * 2) * 170,
          y: (index: number) => Math.sin((index / SPARK_COUNT) * Math.PI * 2) * 90,
          scale: 0,
          opacity: 0,
          duration: 1,
          ease: 'power3.out',
        },
      );
    });
  }
}
