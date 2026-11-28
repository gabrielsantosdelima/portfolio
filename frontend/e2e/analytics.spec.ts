import { expect, test } from '@playwright/test';

test.describe('privacy-friendly analytics', () => {
  test('sends nothing, sets no cookies and loads no third-party script by default, even when downloading the resume', async ({
    page,
    context,
  }) => {
    const externalRequests: string[] = [];
    page.on('request', (request) => {
      const requestUrl = new URL(request.url());
      if (requestUrl.hostname !== 'localhost' && requestUrl.protocol.startsWith('http')) {
        externalRequests.push(request.url());
      }
    });
    await page.route('**/api/projects', (route) =>
      route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
    );
    await page.route('**/api/resume', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/pdf',
        headers: { 'Content-Disposition': 'attachment; filename="Gabriel-Lima-Resume.pdf"' },
        body: '%PDF-1.4 test',
      }),
    );
    await page.goto('/projects');

    const downloadPromise = page.waitForEvent('download');
    await page.getByRole('button', { name: 'Download resume' }).click();
    await downloadPromise;

    await expect(page.locator('script[data-domain]')).toHaveCount(0);
    expect(await page.evaluate(() => 'plausible' in window)).toBe(false);
    expect(await context.cookies()).toEqual([]);
    expect(externalRequests).toEqual([]);
  });
});
