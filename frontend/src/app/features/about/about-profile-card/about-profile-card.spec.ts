import { TestBed } from '@angular/core/testing';
import { AboutProfile } from '../models/about-profile';
import { createAboutProfileTestData } from '../testing/about-profile-test-data';
import { AboutProfileCard } from './about-profile-card';

describe('AboutProfileCard', () => {
  async function renderCard(aboutProfile: AboutProfile): Promise<HTMLElement> {
    await TestBed.configureTestingModule({ imports: [AboutProfileCard] }).compileComponents();
    const cardFixture = TestBed.createComponent(AboutProfileCard);
    cardFixture.componentRef.setInput('aboutProfile', aboutProfile);
    await cardFixture.whenStable();
    return cardFixture.nativeElement as HTMLElement;
  }

  it('renders the photo with its configured path and meaningful alt text', async () => {
    const renderedCard = await renderCard(createAboutProfileTestData());

    const photo = renderedCard.querySelector('img');

    expect(photo?.getAttribute('src')).toBe('/images/profile-placeholder.svg');
    expect(photo?.getAttribute('alt')).toBe('Gabriel at his desk');
  });

  it('renders name, headline, location and every bio paragraph', async () => {
    const renderedCard = await renderCard(createAboutProfileTestData());

    expect(renderedCard.querySelector('h2')?.textContent?.trim()).toBe('Gabriel Lima');
    expect(renderedCard.querySelector('.about-profile-headline')?.textContent).toContain(
      'Software developer',
    );
    expect(renderedCard.querySelector('.about-profile-location')?.textContent).toContain(
      'Lisbon, Portugal',
    );
    expect(
      Array.from(renderedCard.querySelectorAll('.about-profile-paragraph')).map((paragraph) =>
        paragraph.textContent?.trim(),
      ),
    ).toEqual(['First paragraph about me.', 'Second paragraph about my work.']);
  });

  it('omits the location when none is given', async () => {
    const renderedCard = await renderCard(createAboutProfileTestData({ location: null }));

    expect(renderedCard.querySelector('.about-profile-location')).toBeNull();
  });
});
