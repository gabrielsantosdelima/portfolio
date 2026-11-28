import { Injectable, effect, inject, signal } from '@angular/core';
import { Meta, Title } from '@angular/platform-browser';
import { ActivatedRouteSnapshot, NavigationEnd, Router } from '@angular/router';
import { filter } from 'rxjs';
import { SITE_ORIGIN } from '../config/site-origin.token';
import { LanguageService } from '../i18n/language.service';
import { TranslationService } from '../i18n/translation.service';
import { ROUTE_SEO_DATA_KEY, RouteSeoData } from './route-seo-data';

export const SOCIAL_PREVIEW_IMAGE_PATH = '/og-image.png';

const OPEN_GRAPH_LOCALES = { en: 'en_US', pt: 'pt_BR' } as const;

interface ActiveSeoPage {
  readonly seoData: RouteSeoData;
  readonly path: string;
}

@Injectable({ providedIn: 'root' })
export class SeoService {
  private readonly router = inject(Router);
  private readonly titleService = inject(Title);
  private readonly metaService = inject(Meta);
  private readonly siteOrigin = inject(SITE_ORIGIN);
  private readonly languageService = inject(LanguageService);
  private readonly translationService = inject(TranslationService);

  private readonly activeSeoPage = signal<ActiveSeoPage | null>(null);

  constructor() {
    this.router.events
      .pipe(
        filter((routerEvent): routerEvent is NavigationEnd => routerEvent instanceof NavigationEnd),
      )
      .subscribe((navigationEnd) => {
        const seoData = this.findDeepestSeoData(this.router.routerState.snapshot.root);
        this.activeSeoPage.set(
          seoData === null
            ? null
            : { seoData, path: navigationEnd.urlAfterRedirects.split(/[?#]/)[0] },
        );
      });

    effect(() => {
      const activeSeoPage = this.activeSeoPage();
      if (activeSeoPage !== null) {
        this.applyTags(activeSeoPage);
      }
    });
  }

  private applyTags(activeSeoPage: ActiveSeoPage): void {
    const siteName = 'Gabriel Lima';
    const pageTitle = `${this.translationService.translate(activeSeoPage.seoData.titleKey)} | ${siteName}`;
    const pageDescription = this.translationService.translate(activeSeoPage.seoData.descriptionKey);
    const pageUrl = `${this.siteOrigin}${activeSeoPage.path}`;
    const imageUrl = `${this.siteOrigin}${SOCIAL_PREVIEW_IMAGE_PATH}`;
    const imageAlt = this.translationService.translate('seo.imageAlt');

    this.titleService.setTitle(pageTitle);
    this.setNameTag('description', pageDescription);
    this.setPropertyTag('og:type', 'website');
    this.setPropertyTag('og:site_name', siteName);
    this.setPropertyTag('og:title', pageTitle);
    this.setPropertyTag('og:description', pageDescription);
    this.setPropertyTag('og:url', pageUrl);
    this.setPropertyTag('og:image', imageUrl);
    this.setPropertyTag('og:image:width', '1200');
    this.setPropertyTag('og:image:height', '630');
    this.setPropertyTag('og:image:alt', imageAlt);
    this.setPropertyTag('og:locale', OPEN_GRAPH_LOCALES[this.languageService.currentLanguage()]);
    this.setNameTag('twitter:card', 'summary_large_image');
    this.setNameTag('twitter:title', pageTitle);
    this.setNameTag('twitter:description', pageDescription);
    this.setNameTag('twitter:image', imageUrl);
    this.setNameTag('twitter:image:alt', imageAlt);
  }

  private setNameTag(tagName: string, tagContent: string): void {
    this.metaService.updateTag({ name: tagName, content: tagContent });
  }

  private setPropertyTag(tagProperty: string, tagContent: string): void {
    this.metaService.updateTag(
      { property: tagProperty, content: tagContent },
      `property='${tagProperty}'`,
    );
  }

  private findDeepestSeoData(routeSnapshot: ActivatedRouteSnapshot): RouteSeoData | null {
    const childSeoData = routeSnapshot.firstChild
      ? this.findDeepestSeoData(routeSnapshot.firstChild)
      : null;

    return (
      childSeoData ?? (routeSnapshot.data[ROUTE_SEO_DATA_KEY] as RouteSeoData | undefined) ?? null
    );
  }
}
