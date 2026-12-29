import { DOCUMENT } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { MotionService } from './motion.service';

describe('MotionService', () => {
  function createMotionService(defaultView: unknown): MotionService {
    TestBed.configureTestingModule({
      providers: [MotionService, { provide: DOCUMENT, useValue: { defaultView } }],
    });
    return TestBed.inject(MotionService);
  }

  it('disallows motion when the environment cannot report the preference', () => {
    expect(createMotionService({}).isMotionAllowed()).toBe(false);
  });

  it('disallows motion when the visitor prefers it reduced', () => {
    const motionService = createMotionService({ matchMedia: () => ({ matches: true }) });

    expect(motionService.isMotionAllowed()).toBe(false);
  });

  it('allows motion without a reduced motion preference', () => {
    const motionService = createMotionService({ matchMedia: () => ({ matches: false }) });

    expect(motionService.isMotionAllowed()).toBe(true);
  });

  it('never builds animations when motion is not allowed', () => {
    const buildAnimations = vi.fn();

    createMotionService({}).animateWithin({} as Element, buildAnimations);

    expect(buildAnimations).not.toHaveBeenCalled();
  });
});
