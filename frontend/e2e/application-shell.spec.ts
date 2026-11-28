import { expect, test } from '@playwright/test';

test('application shell loads with the portfolio title and main landmark', async ({ page }) => {
  await page.goto('/');

  await expect(page).toHaveTitle('Gabriel Lima | Portfolio');
  await expect(page.getByRole('main')).toBeAttached();
});
