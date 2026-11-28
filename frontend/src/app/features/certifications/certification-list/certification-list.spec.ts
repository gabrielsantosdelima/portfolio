import { TestBed } from '@angular/core/testing';
import { Certification } from '../models/certification';
import { createCertificationTestData } from '../testing/certification-test-data';
import { CertificationList } from './certification-list';

describe('CertificationList', () => {
  async function renderList(certifications: readonly Certification[]): Promise<HTMLElement> {
    await TestBed.configureTestingModule({ imports: [CertificationList] }).compileComponents();
    const listFixture = TestBed.createComponent(CertificationList);
    listFixture.componentRef.setInput('certifications', certifications);
    await listFixture.whenStable();
    return listFixture.nativeElement as HTMLElement;
  }

  it('renders name, issuer, issue date and credential id', async () => {
    const renderedList = await renderList([createCertificationTestData()]);

    expect(renderedList.querySelector('h2')?.textContent?.trim()).toBe('Cloud Fundamentals');
    expect(renderedList.querySelector('.certification-issuer')?.textContent).toBe('Cloud Org');
    expect(renderedList.querySelector('time')?.getAttribute('datetime')).toBe('2024-06-01');
    expect(renderedList.querySelector('.certification-dates')?.textContent).toContain('Jun 2024');
    expect(renderedList.querySelector('.certification-credential')?.textContent).toContain(
      'ABC-123',
    );
  });

  it('opens the verification link in a new tab with noopener noreferrer', async () => {
    const renderedList = await renderList([createCertificationTestData()]);

    const verificationLink = renderedList.querySelector<HTMLAnchorElement>(
      '.certification-verification-link',
    );

    expect(verificationLink?.getAttribute('href')).toBe('https://verify.example.com/abc-123');
    expect(verificationLink?.getAttribute('target')).toBe('_blank');
    expect(verificationLink?.getAttribute('rel')).toBe('noopener noreferrer');
    expect(verificationLink?.textContent).toContain('for Cloud Fundamentals');
  });

  it('shows the badge image with meaningful alt text when provided', async () => {
    const renderedList = await renderList([
      createCertificationTestData({ badgeImageUrl: 'https://img.example.com/badge.png' }),
    ]);

    const badgeImage = renderedList.querySelector('img');

    expect(badgeImage?.getAttribute('src')).toBe('https://img.example.com/badge.png');
    expect(badgeImage?.getAttribute('alt')).toBe('Cloud Fundamentals badge');
  });

  it('falls back to an issuer monogram badge without an image', async () => {
    const renderedList = await renderList([createCertificationTestData({ issuer: 'Cloud Org' })]);

    expect(renderedList.querySelector('img')).toBeNull();
    expect(renderedList.querySelector('.certification-badge-monogram')?.textContent?.trim()).toBe(
      'CO',
    );
  });

  it('shows the credential id as plain text and no link when there is no verification url', async () => {
    const renderedList = await renderList([
      createCertificationTestData({ credentialId: 'BR45113082003', verificationUrl: null }),
    ]);

    expect(renderedList.querySelector('.certification-credential')?.textContent).toContain(
      'Credential ID BR45113082003',
    );
    expect(renderedList.querySelector('a')).toBeNull();
  });

  it('shows only the year when the issue month is unknown', async () => {
    const renderedList = await renderList([
      createCertificationTestData({ issuedOn: '2024-01-01', isIssuedOnYearOnly: true }),
    ]);

    const dateLine = renderedList.querySelector('.certification-dates')?.textContent;

    expect(dateLine).toContain('2024');
    expect(dateLine).not.toContain('Jan');
  });

  it('builds the issuer monogram from words and ignores symbols', async () => {
    const renderedList = await renderList([createCertificationTestData({ issuer: 'UniBB & Alura' })]);

    expect(renderedList.querySelector('.certification-badge-monogram')?.textContent?.trim()).toBe(
      'UA',
    );
  });

  it('labels an expired certification as expired and a valid one as expiring', async () => {
    const renderedList = await renderList([
      createCertificationTestData({ expiresOn: '2022-01-01', isExpired: true }),
      createCertificationTestData({
        verificationUrl: 'https://verify.example.com/other',
        expiresOn: '2030-01-01',
        isExpired: false,
      }),
    ]);

    const dateLines = Array.from(renderedList.querySelectorAll('.certification-dates')).map(
      (dateLine) => dateLine.textContent,
    );

    expect(dateLines[0]).toContain('Expired');
    expect(dateLines[1]).toContain('Expires');
  });
});
