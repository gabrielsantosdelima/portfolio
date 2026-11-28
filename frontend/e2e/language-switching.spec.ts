import { expect, test } from '@playwright/test';

const ENGLISH_ABOUT = {
  name: 'Gabriel Lima',
  headline: 'Software developer',
  location: null,
  bioParagraphs: ['English biography.'],
  photoPath: '/images/profile-placeholder.svg',
  photoAltText: 'Portrait',
};

const PORTUGUESE_ABOUT = {
  ...ENGLISH_ABOUT,
  headline: 'Desenvolvedor de software',
  bioParagraphs: ['Biografia em português.'],
};

test.describe('language switching', () => {
  test('defaults to english for an english browser and sets the document language', async ({
    page,
  }) => {
    await page.route('**/api/projects', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );

    await page.goto('/projects');

    await expect(page.locator('html')).toHaveAttribute('lang', 'en');
    await expect(page.getByRole('heading', { level: 1, name: 'Projects' })).toBeVisible();
  });

  test('switches the interface and the backend content to portuguese without reloading and remembers the choice', async ({
    page,
  }) => {
    await page.route(/\/api\/about(\?.*)?$/, (route) => {
      const isPortugueseRequest = new URL(route.request().url()).searchParams.get('lang') === 'pt';
      return route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify(isPortugueseRequest ? PORTUGUESE_ABOUT : ENGLISH_ABOUT),
      });
    });
    await page.goto('/about');
    await expect(page.getByText('English biography.')).toBeVisible();
    await page.evaluate(() => {
      (window as unknown as { marker: string }).marker = 'same-document';
    });

    await page.getByRole('button', { name: 'Português (Brasil)' }).click();

    await expect(page.getByRole('heading', { level: 1, name: 'Sobre' })).toBeVisible();
    await expect(page.getByText('Biografia em português.')).toBeVisible();
    await expect(page.locator('html')).toHaveAttribute('lang', 'pt-BR');
    await expect(page.getByRole('navigation', { name: 'Principal' })).toBeVisible();
    expect(await page.evaluate(() => (window as unknown as { marker: string }).marker)).toBe(
      'same-document',
    );

    await page.reload();

    await expect(page.getByRole('heading', { level: 1, name: 'Sobre' })).toBeVisible();
    await expect(page.getByRole('button', { name: 'Português (Brasil)' })).toHaveAttribute(
      'aria-pressed',
      'true',
    );
  });

  test('picks portuguese by default for a portuguese browser', async ({ browser }) => {
    const portugueseContext = await browser.newContext({ locale: 'pt-BR' });
    const portuguesePage = await portugueseContext.newPage();
    await portuguesePage.route('**/api/projects', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );

    await portuguesePage.goto('/projects');

    await expect(portuguesePage.locator('html')).toHaveAttribute('lang', 'pt-BR');
    await expect(portuguesePage.getByRole('heading', { level: 1, name: 'Projetos' })).toBeVisible();
    await portugueseContext.close();
  });
});
