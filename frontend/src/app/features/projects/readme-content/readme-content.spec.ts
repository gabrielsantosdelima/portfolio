import { TestBed } from '@angular/core/testing';
import { ReadmeContent } from './readme-content';

describe('ReadmeContent', () => {
  async function renderReadme(readmeHtml: string): Promise<HTMLElement> {
    await TestBed.configureTestingModule({ imports: [ReadmeContent] }).compileComponents();
    const readmeFixture = TestBed.createComponent(ReadmeContent);
    readmeFixture.componentRef.setInput('readmeHtml', readmeHtml);
    await readmeFixture.whenStable();
    return readmeFixture.nativeElement as HTMLElement;
  }

  it('renders the provided readme html', async () => {
    const renderedReadme = await renderReadme('<h1>Title</h1><p>Some <strong>text</strong></p>');

    expect(renderedReadme.querySelector('h1')?.textContent).toBe('Title');
    expect(renderedReadme.querySelector('strong')?.textContent).toBe('text');
  });

  it('strips scripts, event handlers and javascript urls even if the backend let them through', async () => {
    const renderedReadme = await renderReadme(
      '<p>safe</p><script>window.hacked = true</script>' +
        '<img src="x" onerror="window.hacked = true">' +
        '<a href="javascript:window.hacked = true">click</a>',
    );

    expect(renderedReadme.querySelector('script')).toBeNull();
    expect(renderedReadme.querySelector('img')?.hasAttribute('onerror')).toBe(false);
    const renderedHref = renderedReadme.querySelector('a')?.getAttribute('href') ?? '';
    expect(renderedHref === '' || renderedHref.startsWith('unsafe:')).toBe(true);
    expect((window as unknown as { hacked?: boolean }).hacked).toBeUndefined();
  });
});
