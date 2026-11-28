import { InjectionToken } from '@angular/core';

export type SocialLinkIcon = 'linkedin' | 'github';

export interface SocialLink {
  readonly label: string;
  readonly url: string;
  readonly icon: SocialLinkIcon;
}

export const SOCIAL_LINKS = new InjectionToken<readonly SocialLink[]>('SOCIAL_LINKS', {
  providedIn: 'root',
  factory: () => [
    { label: 'LinkedIn', url: 'https://www.linkedin.com/in/gabriel-santos-de-lima/', icon: 'linkedin' },
    { label: 'GitHub', url: 'https://github.com/gabrielsantosdelima', icon: 'github' },
  ],
});
