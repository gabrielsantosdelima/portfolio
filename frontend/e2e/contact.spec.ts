import { expect, test } from '@playwright/test';

async function fillValidMessage(page: import('@playwright/test').Page): Promise<void> {
  await page.getByLabel('Name').fill('Ada Lovelace');
  await page.getByLabel('Email').fill('ada@example.com');
  await page.getByLabel('Message').fill('Hello, I would like to talk about a project.');
}

test.describe('contact form', () => {
  test('is reachable from the header and sends a message', async ({ page }) => {
    await page.route('**/api/projects', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );
    let sentBody: Record<string, string> | null = null;
    await page.route('**/api/contact', (route) => {
      sentBody = route.request().postDataJSON() as Record<string, string>;
      return route.fulfill({ status: 202 });
    });
    await page.goto('/');

    await page
      .getByRole('navigation', { name: 'Main' })
      .getByRole('link', { name: 'Contact' })
      .click();
    await expect(page).toHaveURL(/\/contact$/);
    await expect(page.getByRole('heading', { level: 1, name: 'Contact' })).toBeVisible();
    await fillValidMessage(page);
    await page.getByRole('button', { name: 'Send message' }).click();

    await expect(page.getByRole('status')).toContainText('Message sent');
    expect(sentBody).toEqual({
      name: 'Ada Lovelace',
      email: 'ada@example.com',
      message: 'Hello, I would like to talk about a project.',
      website: '',
    });
  });

  test('validates on the client before sending anything', async ({ page }) => {
    let requestCount = 0;
    await page.route('**/api/contact', (route) => {
      requestCount += 1;
      return route.fulfill({ status: 202 });
    });
    await page.goto('/contact');

    await page.getByRole('button', { name: 'Send message' }).click();

    await expect(page.getByText('Enter your name.')).toBeVisible();
    await expect(page.getByText('Enter your email address.')).toBeVisible();
    await expect(page.getByText('Write a message.')).toBeVisible();
    await expect(page.getByLabel('Name')).toBeFocused();
    await expect(page.getByLabel('Name')).toHaveAttribute('aria-invalid', 'true');
    expect(requestCount).toBe(0);
  });

  test('shows a sending state, then an error that keeps the text so it can be retried', async ({
    page,
  }) => {
    let attempt = 0;
    await page.route('**/api/contact', async (route) => {
      attempt += 1;
      await new Promise((resolve) => setTimeout(resolve, 300));
      return attempt === 1
        ? route.fulfill({ status: 503, contentType: 'application/problem+json', body: '{}' })
        : route.fulfill({ status: 202 });
    });
    await page.goto('/contact');
    await fillValidMessage(page);

    await page.getByRole('button', { name: 'Send message' }).click();
    await expect(page.getByRole('button', { name: 'Sending…' })).toBeDisabled();

    await expect(page.getByRole('alert')).toContainText('Sending is not working right now');
    await expect(page.getByLabel('Name')).toHaveValue('Ada Lovelace');

    await page.getByRole('button', { name: 'Send message' }).click();
    await expect(page.getByRole('status')).toContainText('Message sent');
  });

  test('explains when the rate limit is reached', async ({ page }) => {
    await page.route('**/api/contact', (route) =>
      route.fulfill({ status: 429, contentType: 'application/problem+json', body: '{}' }),
    );
    await page.goto('/contact');
    await fillValidMessage(page);

    await page.getByRole('button', { name: 'Send message' }).click();

    await expect(page.getByRole('alert')).toContainText('You have sent several messages already');
  });

  test('is available in portuguese', async ({ page }) => {
    await page.goto('/contact');

    await page.getByRole('button', { name: 'Português (Brasil)' }).click();

    await expect(page.getByRole('heading', { level: 1, name: 'Contato' })).toBeVisible();
    await expect(page.getByLabel('Mensagem')).toBeVisible();
    await expect(page.getByRole('button', { name: 'Enviar mensagem' })).toBeVisible();
  });

  test('never exposes the honeypot to keyboard users', async ({ page }) => {
    await page.goto('/contact');

    await page.getByLabel('Name').focus();
    await page.keyboard.press('Tab');
    await expect(page.getByLabel('Email')).toBeFocused();
    await page.keyboard.press('Tab');
    await expect(page.getByLabel('Message')).toBeFocused();
    await page.keyboard.press('Tab');
    await expect(page.getByRole('button', { name: 'Send message' })).toBeFocused();
  });
});
