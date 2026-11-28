import { expect, Page, test } from '@playwright/test';

const RESUME_API_ROUTE_PATTERN = '**/api/resume';
const FIXTURE_PDF_BYTES = Buffer.from('%PDF-1.4\n1 0 obj\n<< /Type /Catalog >>\nendobj\n%%EOF\n');

async function openHomePage(page: Page): Promise<void> {
  await page.route('**/api/projects', (route) =>
    route.fulfill({ status: 200, contentType: 'application/json', body: '[]' }),
  );
  await page.goto('/');
}

test.describe('resume download', () => {
  test('downloads the resume with the descriptive file name', async ({ page }) => {
    await page.route(RESUME_API_ROUTE_PATTERN, (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/pdf',
        headers: { 'Content-Disposition': 'attachment; filename=Gabriel-Lima-Resume.pdf' },
        body: FIXTURE_PDF_BYTES,
      }),
    );
    await openHomePage(page);

    const downloadPromise = page.waitForEvent('download');
    await page.getByRole('button', { name: 'Download resume' }).click();
    const download = await downloadPromise;

    expect(download.suggestedFilename()).toBe('Gabriel-Lima-Resume.pdf');
  });

  test('disables the button while the resume is downloading', async ({ page }) => {
    let releaseResumeResponse: () => void = () => undefined;
    const resumeResponseReleased = new Promise<void>((resolve) => {
      releaseResumeResponse = resolve;
    });
    await page.route(RESUME_API_ROUTE_PATTERN, async (route) => {
      await resumeResponseReleased;
      await route.fulfill({
        status: 200,
        contentType: 'application/pdf',
        headers: { 'Content-Disposition': 'attachment; filename=Gabriel-Lima-Resume.pdf' },
        body: FIXTURE_PDF_BYTES,
      });
    });
    await openHomePage(page);

    await page.getByRole('button', { name: 'Download resume' }).click();

    const busyButton = page.getByRole('button', { name: 'Preparing resume' });
    await expect(busyButton).toBeDisabled();

    releaseResumeResponse();

    await expect(page.getByRole('button', { name: 'Download resume' })).toBeEnabled();
  });

  test('shows a friendly error and allows trying again when the resume is missing', async ({
    page,
  }) => {
    await page.route(RESUME_API_ROUTE_PATTERN, (route) =>
      route.fulfill({
        status: 404,
        contentType: 'application/problem+json',
        body: JSON.stringify({ title: 'Not found', status: 404 }),
      }),
    );
    await openHomePage(page);

    await page.getByRole('button', { name: 'Download resume' }).click();

    await expect(page.getByRole('alert')).toContainText('The resume could not be downloaded');
    await expect(page.getByRole('button', { name: 'Download resume' })).toBeEnabled();
  });
});
