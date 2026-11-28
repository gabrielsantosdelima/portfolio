import { TestBed } from '@angular/core/testing';
import { Article } from '../models/article';
import { createArticleTestData } from '../testing/article-test-data';
import { ArticleList } from './article-list';

describe('ArticleList', () => {
  async function renderList(articles: readonly Article[]): Promise<HTMLElement> {
    await TestBed.configureTestingModule({ imports: [ArticleList] }).compileComponents();
    const listFixture = TestBed.createComponent(ArticleList);
    listFixture.componentRef.setInput('articles', articles);
    await listFixture.whenStable();
    return listFixture.nativeElement as HTMLElement;
  }

  it('renders title, publication date, summary and tags', async () => {
    const renderedList = await renderList([createArticleTestData()]);

    expect(renderedList.querySelector('h2')?.textContent).toContain(
      'Building a portfolio with .NET and Angular',
    );
    expect(renderedList.querySelector('time')?.getAttribute('datetime')).toBe(
      '2026-11-20T10:00:00+00:00',
    );
    expect(renderedList.querySelector('.article-summary')?.textContent).toBe(
      'A short introduction to the stack.',
    );
    expect(
      Array.from(renderedList.querySelectorAll('.article-tag')).map((tag) => tag.textContent),
    ).toEqual(['dotnet', 'angular']);
  });

  it('opens the article in a new tab with noopener noreferrer', async () => {
    const renderedList = await renderList([createArticleTestData()]);

    const articleLink = renderedList.querySelector<HTMLAnchorElement>('.article-link');

    expect(articleLink?.getAttribute('href')).toBe('https://dev.to/octocat/building-a-portfolio');
    expect(articleLink?.getAttribute('target')).toBe('_blank');
    expect(articleLink?.getAttribute('rel')).toBe('noopener noreferrer');
  });

  it('omits the summary and tags when there are none', async () => {
    const renderedList = await renderList([createArticleTestData({ summary: null, tags: [] })]);

    expect(renderedList.querySelector('.article-summary')).toBeNull();
    expect(renderedList.querySelector('.article-tags')).toBeNull();
  });

  it('keeps the given order', async () => {
    const renderedList = await renderList([
      createArticleTestData({ title: 'First', url: 'https://dev.to/a/first' }),
      createArticleTestData({ title: 'Second', url: 'https://dev.to/a/second' }),
    ]);

    expect(
      Array.from(renderedList.querySelectorAll('h2')).map((heading) => heading.textContent?.trim()),
    ).toEqual(['First (opens in a new tab)', 'Second (opens in a new tab)']);
  });
});
