import { DOCUMENT } from '@angular/common';
import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { toSignal } from '@angular/core/rxjs-interop';
import { NavigationEnd, Router, RouterOutlet } from '@angular/router';
import { filter, map } from 'rxjs';
import { SiteHeader } from './layout/site-header/site-header';
import { SiteFooter } from './layout/site-footer/site-footer';

const LANDING_SECTION = 'projects';

@Component({
  selector: 'app-root',
  imports: [RouterOutlet, SiteHeader, SiteFooter],
  templateUrl: './app.html',
  styleUrl: './app.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  host: {
    '[attr.data-section]': 'activeSection()',
    '(document:pointerdown)': 'rememberRevealOrigin($event)',
  },
})
export class App {
  private readonly document = inject(DOCUMENT);
  private readonly router = inject(Router);

  protected readonly activeSection = toSignal(
    this.router.events.pipe(
      filter((routerEvent) => routerEvent instanceof NavigationEnd),
      map((navigationEnd) => navigationEnd.urlAfterRedirects.split(/[/?#]/)[1] || LANDING_SECTION),
    ),
    { initialValue: LANDING_SECTION },
  );

  protected rememberRevealOrigin(pointerEvent: PointerEvent): void {
    const rootStyle = this.document.documentElement.style;
    rootStyle.setProperty('--reveal-x', `${pointerEvent.clientX}px`);
    rootStyle.setProperty('--reveal-y', `${pointerEvent.clientY}px`);
  }
}
