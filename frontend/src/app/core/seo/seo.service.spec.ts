import { Component } from '@angular/core';
import { TestBed } from '@angular/core/testing';
import { Router, provideRouter } from '@angular/router';
import { SITE_ORIGIN } from '../config/site-origin.token';
import { LanguageService } from '../i18n/language.service';
import { buildRouteSeoData } from './route-seo-data';
import { SeoService } from './seo.service';

@Component({ template: '' })
class BlankPage {}

const TEST_SITE_ORIGIN = 'https://site.test';

function readMetaContent(
  attributeName: 'name' | 'property',
  attributeValue: string,
): string | null {
  return (
    document.head
      .querySelector(`meta[${attributeName}='${attributeValue}']`)
      ?.getAttribute('content') ?? null
  );
}

describe('SeoService', () => {
  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        { provide: SITE_ORIGIN, useValue: TEST_SITE_ORIGIN },
        provideRouter([
          {
            path: 'about',
            component: BlankPage,
            data: buildRouteSeoData('navigation.about', 'seo.aboutDescription'),
          },
          {
            path: 'projects',
            data: buildRouteSeoData('navigation.projects', 'seo.projectsDescription'),
            children: [{ path: ':repositoryName', component: BlankPage }],
          },
          { path: 'plain', component: BlankPage },
        ]),
      ],
    });
    TestBed.inject(SeoService);
  });

  afterEach(() => {
    window.localStorage.clear();
    document.documentElement.lang = 'en';
    document.head.querySelectorAll('meta[name], meta[property]').forEach((tag) => tag.remove());
  });

  async function navigateTo(path: string): Promise<void> {
    await TestBed.inject(Router).navigateByUrl(path);
    TestBed.tick();
  }

  it('sets the title, description, open graph and twitter tags for the route', async () => {
    await navigateTo('/about?utm=x#top');

    expect(document.title).toBe('About | Gabriel Lima');
    expect(readMetaContent('name', 'description')).toContain('About Gabriel Lima');
    expect(readMetaContent('property', 'og:title')).toBe('About | Gabriel Lima');
    expect(readMetaContent('property', 'og:description')).toContain('About Gabriel Lima');
    expect(readMetaContent('property', 'og:type')).toBe('website');
    expect(readMetaContent('property', 'og:url')).toBe(`${TEST_SITE_ORIGIN}/about`);
    expect(readMetaContent('property', 'og:image')).toBe(`${TEST_SITE_ORIGIN}/og-image.png`);
    expect(readMetaContent('property', 'og:locale')).toBe('en_US');
    expect(readMetaContent('name', 'twitter:card')).toBe('summary_large_image');
    expect(readMetaContent('name', 'twitter:title')).toBe('About | Gabriel Lima');
    expect(readMetaContent('name', 'twitter:image')).toBe(`${TEST_SITE_ORIGIN}/og-image.png`);
  });

  it('keeps the parent route tags for a child route without its own', async () => {
    await navigateTo('/projects/portfolio');

    expect(document.title).toBe('Projects | Gabriel Lima');
    expect(readMetaContent('property', 'og:url')).toBe(`${TEST_SITE_ORIGIN}/projects/portfolio`);
  });

  it('replaces the tags on navigation instead of duplicating them', async () => {
    await navigateTo('/about');
    await navigateTo('/projects');

    expect(document.head.querySelectorAll("meta[property='og:title']")).toHaveLength(1);
    expect(readMetaContent('property', 'og:title')).toBe('Projects | Gabriel Lima');
  });

  it('retranslates the tags when the language changes', async () => {
    await navigateTo('/about');

    TestBed.inject(LanguageService).selectLanguage('pt');
    TestBed.tick();

    expect(document.title).toBe('Sobre | Gabriel Lima');
    expect(readMetaContent('property', 'og:locale')).toBe('pt_BR');
    expect(readMetaContent('name', 'description')).toContain('Sobre Gabriel Lima');
  });

  it('leaves the tags alone for a route without seo data', async () => {
    await navigateTo('/plain');

    expect(readMetaContent('property', 'og:title')).toBeNull();
  });
});
