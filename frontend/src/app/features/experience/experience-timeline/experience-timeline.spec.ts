import { TestBed } from '@angular/core/testing';
import { ExperienceEntry } from '../models/experience-entry';
import { createExperienceEntryTestData } from '../testing/experience-entry-test-data';
import { ExperienceTimeline } from './experience-timeline';

describe('ExperienceTimeline', () => {
  async function renderTimeline(entries: readonly ExperienceEntry[]): Promise<HTMLElement> {
    await TestBed.configureTestingModule({ imports: [ExperienceTimeline] }).compileComponents();
    const timelineFixture = TestBed.createComponent(ExperienceTimeline);
    timelineFixture.componentRef.setInput('experienceEntries', entries);
    await timelineFixture.whenStable();
    return timelineFixture.nativeElement as HTMLElement;
  }

  it('groups entries under work and education headings in the given order', async () => {
    const renderedTimeline = await renderTimeline([
      createExperienceEntryTestData({ title: 'Engineer' }),
      createExperienceEntryTestData({ kind: 'education', title: 'BSc' }),
      createExperienceEntryTestData({ title: 'Intern', endDate: '2021-01-01', isCurrent: false }),
    ]);

    const headings = Array.from(renderedTimeline.querySelectorAll('h2')).map((heading) =>
      heading.textContent?.trim(),
    );
    const workTitles = Array.from(
      renderedTimeline.querySelectorAll('section:first-child .experience-entry-title'),
    ).map((title) => title.textContent?.trim());

    expect(headings).toEqual(['Work', 'Education']);
    expect(workTitles).toEqual(['Engineer', 'Intern']);
  });

  it('omits a group that has no entries', async () => {
    const renderedTimeline = await renderTimeline([createExperienceEntryTestData()]);

    expect(
      Array.from(renderedTimeline.querySelectorAll('h2')).map((heading) => heading.textContent?.trim()),
    ).toEqual(['Work']);
  });

  it('shows the period with Present for a current entry', async () => {
    const renderedTimeline = await renderTimeline([createExperienceEntryTestData()]);

    const period = renderedTimeline.querySelector('.experience-entry-period');

    expect(period?.textContent).toContain('May 2022');
    expect(period?.textContent).toContain('Present');
  });

  it('shows only the years for education entries', async () => {
    const renderedTimeline = await renderTimeline([
      createExperienceEntryTestData({
        kind: 'education',
        startDate: '2022-01-01',
        endDate: '2026-01-01',
        isCurrent: false,
      }),
    ]);

    const periodText = renderedTimeline.querySelector('.experience-entry-period')?.textContent;

    expect(periodText).toContain('2022');
    expect(periodText).toContain('2026');
    expect(periodText).not.toContain('Jan');
  });

  it('shows start and end dates as machine-readable time elements for a finished entry', async () => {
    const renderedTimeline = await renderTimeline([
      createExperienceEntryTestData({ endDate: '2023-12-01', isCurrent: false }),
    ]);

    const times = Array.from(renderedTimeline.querySelectorAll('time')).map((time) =>
      time.getAttribute('datetime'),
    );

    expect(times).toEqual(['2022-05-01', '2023-12-01']);
  });

  it('renders organization, location, summary and highlights, skipping empty ones', async () => {
    const renderedTimeline = await renderTimeline([
      createExperienceEntryTestData({ location: null, summary: null, highlights: [] }),
      createExperienceEntryTestData({ title: 'Second' }),
    ]);

    const entries = renderedTimeline.querySelectorAll('.experience-entry');

    expect(entries[0].querySelector('.experience-entry-location')).toBeNull();
    expect(entries[0].querySelector('.experience-entry-summary')).toBeNull();
    expect(entries[0].querySelector('.experience-entry-highlights')).toBeNull();
    expect(entries[1].querySelector('.experience-entry-organization')?.textContent).toContain(
      'Acme, Lisbon',
    );
    expect(entries[1].querySelector('.experience-entry-highlights li')?.textContent).toBe(
      'Shipped the billing rewrite',
    );
  });
});
