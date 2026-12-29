import {
  ChangeDetectionStrategy,
  Component,
  DestroyRef,
  ElementRef,
  afterNextRender,
  computed,
  inject,
} from '@angular/core';
import { RouterLink } from '@angular/router';
import gsap from 'gsap';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { TranslationService } from '../../../core/i18n/translation.service';
import { MotionService } from '../../../core/motion/motion.service';
import { Magnetic } from '../../../shared/motion/magnetic.directive';
import { MigrationStage } from '../migration-stage/migration-stage';

@Component({
  selector: 'app-career-hero',
  imports: [RouterLink, TranslatePipe, MigrationStage, Magnetic],
  templateUrl: './career-hero.html',
  styleUrl: './career-hero.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class CareerHero {
  private readonly motionService = inject(MotionService);
  private readonly hostElement = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly destroyRef = inject(DestroyRef);
  private readonly translationService = inject(TranslationService);

  protected readonly statementWords = computed(() =>
    this.translationService.translate('intro.statement').split(' '),
  );

  constructor() {
    afterNextRender(() => this.revealStatement());
  }

  private revealStatement(): void {
    const revertAnimations = this.motionService.animateWithin(this.hostElement.nativeElement, () => {
      gsap.from('.career-hero-word', {
        yPercent: 120,
        duration: 1.1,
        ease: 'expo.out',
        stagger: 0.07,
      });
    });
    this.destroyRef.onDestroy(revertAnimations);
  }
}
