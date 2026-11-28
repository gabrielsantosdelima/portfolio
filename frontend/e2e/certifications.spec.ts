import { expect, test } from '@playwright/test';

const STUBBED_CERTIFICATIONS = [
  {
    name: 'Cloud Fundamentals',
    issuer: 'Cloud Org',
    issuedOn: '2024-06-01',
    expiresOn: null,
    isExpired: false,
    credentialId: 'ABC-123',
    verificationUrl: 'https://verify.example.com/abc-123',
    badgeImageUrl: null,
  },
  {
    name: 'Old Exam',
    issuer: 'Exam Board',
    issuedOn: '2020-01-01',
    expiresOn: '2022-01-01',
    isExpired: true,
    credentialId: null,
    verificationUrl: 'https://verify.example.com/old',
    badgeImageUrl: null,
  },
];

test.describe('certifications', () => {
  test('is reachable from the header and lists certifications with verification links', async ({
    page,
  }) => {
    await page.route('**/api/projects', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );
    await page.route('**/api/certifications', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(STUBBED_CERTIFICATIONS),
      }),
    );
    await page.goto('/');

    await page
      .getByRole('navigation', { name: 'Main' })
      .getByRole('link', { name: 'Certifications' })
      .click();

    await expect(page).toHaveURL(/\/certifications$/);
    await expect(page.getByRole('heading', { level: 1, name: 'Certifications' })).toBeVisible();
    const certificationCards = page.getByRole('list', { name: 'Certifications' }).getByRole('article');
    await expect(certificationCards.getByRole('heading', { level: 2 })).toHaveText([
      'Cloud Fundamentals',
      'Old Exam',
    ]);
    const verificationLink = certificationCards
      .first()
      .getByRole('link', { name: /Verify credential/ });
    await expect(verificationLink).toHaveAttribute('href', 'https://verify.example.com/abc-123');
    await expect(verificationLink).toHaveAttribute('target', '_blank');
    await expect(verificationLink).toHaveAttribute('rel', 'noopener noreferrer');
    await expect(certificationCards.last()).toContainText('Expired');
  });

  test('shows a credential id as text without a link, and year-only dates', async ({ page }) => {
    await page.route('**/api/certifications', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify([
          {
            name: 'Cambridge English Proficiency - C1 Level',
            issuer: 'Exchange Solucoes em Idiomas',
            issuedOn: '2025-09-01',
            isIssuedOnYearOnly: false,
            expiresOn: null,
            isExpired: false,
            credentialId: 'BR45113082003',
            verificationUrl: null,
            badgeImageUrl: null,
          },
          {
            name: 'Microservices Certification',
            issuer: 'UniBB & Alura',
            issuedOn: '2024-01-01',
            isIssuedOnYearOnly: true,
            expiresOn: null,
            isExpired: false,
            credentialId: null,
            verificationUrl: 'https://unibb.alura.com.br/certificate/50dd9d6e-7dc8-4229-b59c-c2be494fbbc3',
            badgeImageUrl: null,
          },
        ]),
      }),
    );

    await page.goto('/certifications');

    const certificationCards = page.getByRole('list', { name: 'Certifications' }).getByRole('article');
    await expect(certificationCards.first()).toContainText('Credential ID BR45113082003');
    await expect(certificationCards.first()).toContainText('Sep 2025');
    await expect(certificationCards.first().getByRole('link')).toHaveCount(0);
    await expect(certificationCards.last()).toContainText('Issued 2024');
    await expect(certificationCards.last()).not.toContainText('Jan');
    const verificationLink = certificationCards.last().getByRole('link', { name: /Verify credential/ });
    await expect(verificationLink).toHaveAttribute('target', '_blank');
    await expect(verificationLink).toHaveAttribute('rel', 'noopener noreferrer');
  });

  test('shows a friendly error state and recovers after retrying', async ({ page }) => {
    let numberOfRequests = 0;
    await page.route('**/api/certifications', (route) => {
      numberOfRequests += 1;
      return numberOfRequests === 1
        ? route.fulfill({ status: 503, contentType: 'application/problem+json', body: '{}' })
        : route.fulfill({
            status: 200,
            contentType: 'application/json',
            body: JSON.stringify(STUBBED_CERTIFICATIONS),
          });
    });

    await page.goto('/certifications');

    const errorAlert = page.getByRole('alert');
    await expect(errorAlert).toContainText('Certifications are unavailable');
    await errorAlert.getByRole('button', { name: 'Try again' }).click();
    await expect(page.getByRole('alert')).toHaveCount(0);
    await expect(page.getByRole('article')).toHaveCount(2);
  });

  test('shows the empty state when there are no certifications', async ({ page }) => {
    await page.route('**/api/certifications', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );

    await page.goto('/certifications');

    await expect(page.getByRole('heading', { name: 'No certifications yet' })).toBeVisible();
  });
});
