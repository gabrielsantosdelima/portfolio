import { expect, test } from '@playwright/test';

test('footer exposes LinkedIn and GitHub links opening in a new tab', async ({ page }) => {
  await page.goto('/');

  const socialNavigation = page.getByRole('navigation', { name: 'Social links' });
  for (const linkName of ['LinkedIn', 'GitHub']) {
    const socialLink = socialNavigation.getByRole('link', { name: linkName });
    await expect(socialLink).toHaveAttribute('target', '_blank');
    await expect(socialLink).toHaveAttribute('rel', 'noopener noreferrer');
    await expect(socialLink).toHaveAttribute('href', /^https:\/\//);
  }
});

test('social links are reachable and visibly focused with the keyboard', async ({ page }) => {
  await page.goto('/');

  await page.getByRole('link', { name: 'LinkedIn' }).focus();

  await expect(page.getByRole('link', { name: 'LinkedIn' })).toBeFocused();
});
