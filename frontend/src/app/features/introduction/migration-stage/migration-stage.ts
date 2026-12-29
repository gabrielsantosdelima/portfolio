import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  afterNextRender,
  computed,
  inject,
  signal,
} from '@angular/core';
import gsap from 'gsap';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { MotionService } from '../../../core/motion/motion.service';
import { MIGRATION_LINES } from './migration-lines';

const LEGACY_PERCENTAGE = 0;
const FULLY_MIGRATED_PERCENTAGE = 100;

@Component({
  selector: 'app-migration-stage',
  imports: [TranslatePipe],
  templateUrl: './migration-stage.html',
  styleUrl: './migration-stage.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class MigrationStage {
  private readonly motionService = inject(MotionService);
  private readonly hostElement = inject<ElementRef<HTMLElement>>(ElementRef);
  private migration: gsap.core.Tween | null = null;

  protected readonly migrationLines = MIGRATION_LINES;
  protected readonly legacyPercentage = LEGACY_PERCENTAGE;
  protected readonly fullyMigratedPercentage = FULLY_MIGRATED_PERCENTAGE;
  protected readonly migratedPercentage = signal(LEGACY_PERCENTAGE);
  protected readonly migratedLineCount = computed(() =>
    Math.round((this.migratedPercentage() / FULLY_MIGRATED_PERCENTAGE) * MIGRATION_LINES.length),
  );

  constructor() {
    afterNextRender(() => this.migrateTo(FULLY_MIGRATED_PERCENTAGE, 1.2, 3.2));
    inject(DestroyRef).onDestroy(() => this.migration?.kill());
  }

  protected migrateManually(inputEvent: Event): void {
    this.migration?.kill();
    this.migratedPercentage.set((inputEvent.target as HTMLInputElement).valueAsNumber);
  }

  protected migrateTo(targetPercentage: number, delayInSeconds = 0, durationInSeconds = 1.1): void {
    this.migration?.kill();
    if (!this.motionService.isMotionAllowed()) {
      this.migratedPercentage.set(targetPercentage);
      return;
    }
    this.motionService.animateWithin(this.hostElement.nativeElement, () => {
      const migrationProgress = { percentage: this.migratedPercentage() };
      this.migration = gsap.to(migrationProgress, {
        percentage: targetPercentage,
        delay: delayInSeconds,
        duration: durationInSeconds,
        ease: 'power1.inOut',
        onUpdate: () => this.migratedPercentage.set(Math.round(migrationProgress.percentage)),
      });
    });
  }
}
