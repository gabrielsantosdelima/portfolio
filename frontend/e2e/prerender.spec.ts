import { readFileSync } from 'node:fs';
import { join } from 'node:path';
import { expect, test } from '@playwright/test';

const PRERENDERED_OUTPUT_DIRECTORY = join(process.cwd(), 'dist', 'portfolio', 'browser');

const PRERENDERED_ROUTES = [
  { path: 'projects', title: 'Projects | Gabriel Lima', heading: 'Projects' },
  { path: 'skills', title: 'Skills | Gabriel Lima', heading: 'Skills' },
  { path: 'experience', title: 'Experience | Gabriel Lima', heading: 'Experience' },
  { path: 'certifications', title: 'Certifications | Gabriel Lima', heading: 'Certifications' },
  { path: 'articles', title: 'Articles | Gabriel Lima', heading: 'Articles' },
  { path: 'about', title: 'About | Gabriel Lima', heading: 'About' },
  { path: 'contact', title: 'Contact | Gabriel Lima', heading: 'Contact' },
];

function readPrerenderedHtml(relativePath: string): string {
  return readFileSync(join(PRERENDERED_OUTPUT_DIRECTORY, relativePath), 'utf8');
}

function readMetaContent(
  html: string,
  attributeName: string,
  attributeValue: string,
): string | null {
  const metaTags = html.match(/<meta\b[^>]*>/g) ?? [];
  const matchingTag = metaTags.find((metaTag) =>
    metaTag.includes(`${attributeName}="${attributeValue}"`),
  );
  return matchingTag?.match(/content="([^"]*)"/)?.[1] ?? null;
}

test.describe('static prerender output', () => {
  for (const prerenderedRoute of PRERENDERED_ROUTES) {
    test(`/${prerenderedRoute.path} ships content and share tags in its html`, () => {
      const html = readPrerenderedHtml(join(prerenderedRoute.path, 'index.html'));

      expect(html).toContain('<html lang="en"');
      expect(html).toContain(`<title>${prerenderedRoute.title}</title>`);
      expect(html).toMatch(new RegExp(`<h1[^>]*>\\s*${prerenderedRoute.heading}\\s*</h1>`));
      expect(html).toContain('Gabriel Lima');
      expect(readMetaContent(html, 'name', 'description')).toBeTruthy();
      expect(readMetaContent(html, 'property', 'og:title')).toBe(prerenderedRoute.title);
      expect(readMetaContent(html, 'property', 'og:description')).toBeTruthy();
      expect(readMetaContent(html, 'property', 'og:type')).toBe('website');
      expect(readMetaContent(html, 'property', 'og:url')).toMatch(
        new RegExp(`^https://.+/${prerenderedRoute.path}$`),
      );
      expect(readMetaContent(html, 'property', 'og:image')).toMatch(
        /^https:\/\/.+\/og-image\.png$/,
      );
      expect(readMetaContent(html, 'name', 'twitter:card')).toBe('summary_large_image');
      expect(readMetaContent(html, 'name', 'twitter:image')).toMatch(/\/og-image\.png$/);
    });
  }

  test('prerendered pages show loading placeholders, never an error or empty state', () => {
    const html = readPrerenderedHtml(join('projects', 'index.html'));

    expect(html).toContain('aria-busy="true"');
    expect(html).not.toContain('role="alert"');
    expect(html).not.toContain('No projects yet');
  });

  test('the site root redirects to the projects page', () => {
    expect(readPrerenderedHtml('index.html')).toContain('url=/projects');
  });

  test('ships a client-rendered fallback for routes that cannot be prerendered', () => {
    const fallbackHtml = readPrerenderedHtml('index.csr.html');

    expect(fallbackHtml).toContain('<app-root');
    expect(fallbackHtml).not.toContain('og:title');
  });

  test('the social preview image is a 1200x630 png asset', () => {
    const imageBytes = readFileSync(join(PRERENDERED_OUTPUT_DIRECTORY, 'og-image.png'));

    expect(imageBytes.subarray(1, 4).toString('ascii')).toBe('PNG');
    expect(imageBytes.readUInt32BE(16)).toBe(1200);
    expect(imageBytes.readUInt32BE(20)).toBe(630);
  });
});

test.describe('hydrated prerendered pages', () => {
  test('a dynamic project route is served by the client fallback and still renders', async ({
    page,
  }) => {
    await page.route('**/api/projects/portfolio/readme', (route) =>
      route.fulfill({
        status: 200,
        contentType: 'application/json',
        body: JSON.stringify({
          name: 'portfolio',
          description: null,
          repositoryUrl: 'https://github.com/octocat/portfolio',
          homepageUrl: null,
          readmeHtml: '<p>Readme body</p>',
        }),
      }),
    );

    await page.goto('/projects/portfolio');

    await expect(page.getByRole('heading', { level: 1, name: 'portfolio' })).toBeVisible();
    await expect(page.getByText('Readme body')).toBeVisible();
  });
});
