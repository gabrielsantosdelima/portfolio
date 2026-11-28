import { TestBed } from '@angular/core/testing';
import { SOCIAL_LINKS, SocialLink } from '../../core/config/social-links.token';
import { SiteFooter } from './site-footer';

describe('SiteFooter', () => {
  const configuredSocialLinks: readonly SocialLink[] = [
    { label: 'LinkedIn', url: 'https://linkedin.example/in/someone', icon: 'linkedin' },
    { label: 'GitHub', url: 'https://github.example/someone', icon: 'github' },
  ];

  async function renderFooterAnchors(): Promise<HTMLAnchorElement[]> {
    await TestBed.configureTestingModule({
      imports: [SiteFooter],
      providers: [{ provide: SOCIAL_LINKS, useValue: configuredSocialLinks }],
    }).compileComponents();
    const footerFixture = TestBed.createComponent(SiteFooter);
    await footerFixture.whenStable();
    return Array.from(
      (footerFixture.nativeElement as HTMLElement).querySelectorAll<HTMLAnchorElement>('a'),
    );
  }

  it('renders one link per configured social link using configured urls', async () => {
    const anchors = await renderFooterAnchors();

    expect(anchors.map((anchor) => anchor.getAttribute('href'))).toEqual([
      'https://linkedin.example/in/someone',
      'https://github.example/someone',
    ]);
  });

  it('labels icon-only links accessibly', async () => {
    const anchors = await renderFooterAnchors();

    expect(anchors.map((anchor) => anchor.getAttribute('aria-label'))).toEqual([
      'LinkedIn',
      'GitHub',
    ]);
  });

  it('opens links in a new tab with noopener noreferrer', async () => {
    const anchors = await renderFooterAnchors();

    for (const anchor of anchors) {
      expect(anchor.getAttribute('target')).toBe('_blank');
      expect(anchor.getAttribute('rel')).toBe('noopener noreferrer');
    }
  });
});
