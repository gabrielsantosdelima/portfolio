import { TestBed } from '@angular/core/testing';
import { LanguageService } from '../../core/i18n/language.service';
import { THEME_STORAGE_KEY } from '../../core/theme/theme.service';
import { ThemeToggle } from './theme-toggle';

describe('ThemeToggle', () => {
  afterEach(() => {
    window.localStorage.clear();
    document.documentElement.removeAttribute('data-theme');
    document.documentElement.lang = 'en';
  });

  async function renderToggle(): Promise<{
    button: HTMLButtonElement;
    settle: () => Promise<void>;
  }> {
    await TestBed.configureTestingModule({ imports: [ThemeToggle] }).compileComponents();
    const toggleFixture = TestBed.createComponent(ThemeToggle);
    await toggleFixture.whenStable();
    return {
      button: (toggleFixture.nativeElement as HTMLElement).querySelector(
        'button',
      ) as HTMLButtonElement,
      settle: () => toggleFixture.whenStable(),
    };
  }

  it('offers the opposite theme through an accessible name and flips it on click', async () => {
    const { button, settle } = await renderToggle();

    expect(button.getAttribute('aria-label')).toBe('Switch to dark theme');

    button.click();
    await settle();

    expect(button.getAttribute('aria-label')).toBe('Switch to light theme');
    expect(window.localStorage.getItem(THEME_STORAGE_KEY)).toBe('dark');
  });

  it('translates its accessible name', async () => {
    const { button, settle } = await renderToggle();

    TestBed.inject(LanguageService).selectLanguage('pt');
    await settle();

    expect(button.getAttribute('aria-label')).toBe('Mudar para o tema escuro');
  });
});
