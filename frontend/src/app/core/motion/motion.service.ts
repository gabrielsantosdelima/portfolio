import { DOCUMENT, Injectable, inject } from '@angular/core';
import gsap from 'gsap';
import { ScrollTrigger } from 'gsap/ScrollTrigger';

const REDUCED_MOTION_QUERY = '(prefers-reduced-motion: reduce)';

export type RevertAnimations = () => void;

@Injectable({ providedIn: 'root' })
export class MotionService {
  private readonly document = inject(DOCUMENT);

  isMotionAllowed(): boolean {
    const browserWindow = this.document.defaultView;
    if (typeof browserWindow?.matchMedia !== 'function') {
      return false;
    }
    return !browserWindow.matchMedia(REDUCED_MOTION_QUERY).matches;
  }

  animateWithin(scopeElement: Element, buildAnimations: () => void): RevertAnimations {
    if (!this.isMotionAllowed()) {
      return () => undefined;
    }
    gsap.registerPlugin(ScrollTrigger);
    const animationContext = gsap.context(buildAnimations, scopeElement);
    return () => animationContext.revert();
  }
}
