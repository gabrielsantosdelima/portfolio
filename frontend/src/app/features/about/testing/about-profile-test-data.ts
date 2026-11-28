import { AboutProfile } from '../models/about-profile';

export function createAboutProfileTestData(
  aboutProfileOverrides: Partial<AboutProfile> = {},
): AboutProfile {
  return {
    name: 'Gabriel Lima',
    headline: 'Software developer',
    location: 'Lisbon, Portugal',
    bioParagraphs: ['First paragraph about me.', 'Second paragraph about my work.'],
    photoPath: '/images/profile-placeholder.svg',
    photoAltText: 'Gabriel at his desk',
    ...aboutProfileOverrides,
  };
}
