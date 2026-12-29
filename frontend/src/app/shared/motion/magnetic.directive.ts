import { Directive, ElementRef, inject } from '@angular/core';
import gsap from 'gsap';
import { MotionService } from '../../core/motion/motion.service';

const HORIZONTAL_PULL_STRENGTH = 0.28;
const VERTICAL_PULL_STRENGTH = 0.42;

@Directive({
  selector: '[appMagnetic]',
  host: {
    '(pointermove)': 'pullTowardsPointer($event)',
    '(pointerleave)': 'releaseBackToRest()',
  },
})
export class Magnetic {
  private readonly motionService = inject(MotionService);
  private readonly hostElement = inject<ElementRef<HTMLElement>>(ElementRef);
  private readonly pull = { horizontal: 0, vertical: 0 };

  protected pullTowardsPointer(pointerEvent: PointerEvent): void {
    if (pointerEvent.pointerType !== 'mouse' || !this.motionService.isMotionAllowed()) {
      return;
    }
    const bounds = this.hostElement.nativeElement.getBoundingClientRect();
    const offsetFromRestX = bounds.left - this.pull.horizontal + bounds.width / 2;
    const offsetFromRestY = bounds.top - this.pull.vertical + bounds.height / 2;
    this.movePullTo(
      (pointerEvent.clientX - offsetFromRestX) * HORIZONTAL_PULL_STRENGTH,
      (pointerEvent.clientY - offsetFromRestY) * VERTICAL_PULL_STRENGTH,
      0.4,
      'power3.out',
    );
  }

  protected releaseBackToRest(): void {
    if (!this.motionService.isMotionAllowed()) {
      return;
    }
    this.movePullTo(0, 0, 0.9, 'elastic.out(1, 0.35)');
  }

  private movePullTo(
    horizontal: number,
    vertical: number,
    durationInSeconds: number,
    ease: string,
  ): void {
    gsap.to(this.pull, {
      horizontal,
      vertical,
      duration: durationInSeconds,
      ease,
      overwrite: true,
      onUpdate: () => {
        this.hostElement.nativeElement.style.translate = `${this.pull.horizontal}px ${this.pull.vertical}px`;
      },
    });
  }
}
