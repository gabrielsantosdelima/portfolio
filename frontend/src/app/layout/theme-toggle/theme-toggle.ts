import { DOCUMENT } from '@angular/common';
import { ApplicationRef, ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { TranslatePipe } from '../../core/i18n/translate.pipe';
import { MotionService } from '../../core/motion/motion.service';
import { ThemeService } from '../../core/theme/theme.service';
import { Magnetic } from '../../shared/motion/magnetic.directive';

const THEME_CHANGING_CLASS = 'theme-changing';

@Component({
  selector: 'app-theme-toggle',
  imports: [TranslatePipe, Magnetic],
  templateUrl: './theme-toggle.html',
  styleUrl: './theme-toggle.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ThemeToggle {
  protected readonly themeService = inject(ThemeService);
  private readonly motionService = inject(MotionService);
  private readonly applicationRef = inject(ApplicationRef);
  private readonly document = inject(DOCUMENT);

  protected toggleThemeFrom(clickEvent: Event): void {
    if (
      !this.motionService.isMotionAllowed() ||
      typeof this.document.startViewTransition !== 'function'
    ) {
      this.themeService.toggleTheme();
      return;
    }
    this.revealFrom(clickEvent.currentTarget as HTMLElement);
  }

  private revealFrom(toggleButton: HTMLElement): void {
    const rootElement = this.document.documentElement;
    const bounds = toggleButton.getBoundingClientRect();
    rootElement.style.setProperty('--reveal-x', `${bounds.left + bounds.width / 2}px`);
    rootElement.style.setProperty('--reveal-y', `${bounds.top + bounds.height / 2}px`);
    rootElement.classList.add(THEME_CHANGING_CLASS);
    const themeTransition = this.document.startViewTransition(() => {
      this.themeService.toggleTheme();
      this.applicationRef.tick();
    });
    void themeTransition.finished.finally(() => rootElement.classList.remove(THEME_CHANGING_CLASS));
  }
}
