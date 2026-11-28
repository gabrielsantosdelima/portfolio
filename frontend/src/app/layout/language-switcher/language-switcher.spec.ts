import { TestBed } from '@angular/core/testing';
import { LANGUAGE_STORAGE_KEY, LanguageService } from '../../core/i18n/language.service';
import { LanguageSwitcher } from './language-switcher';

describe('LanguageSwitcher', () => {
  afterEach(() => {
    window.localStorage.clear();
    document.documentElement.lang = 'en';
  });

  async function renderSwitcher(): Promise<{
    element: HTMLElement;
    fixtureStable: () => Promise<void>;
  }> {
    await TestBed.configureTestingModule({ imports: [LanguageSwitcher] }).compileComponents();
    const switcherFixture = TestBed.createComponent(LanguageSwitcher);
    await switcherFixture.whenStable();
    return {
      element: switcherFixture.nativeElement as HTMLElement,
      fixtureStable: () => switcherFixture.whenStable(),
    };
  }

  it('marks the active language as pressed', async () => {
    const { element } = await renderSwitcher();

    const pressedStates = Array.from(element.querySelectorAll('button')).map((button) =>
      button.getAttribute('aria-pressed'),
    );

    expect(pressedStates).toEqual(['true', 'false']);
  });

  it('switches language, persists the choice and updates the document language', async () => {
    const { element, fixtureStable } = await renderSwitcher();
    const portugueseButton = element.querySelectorAll('button')[1];

    portugueseButton.click();
    await fixtureStable();

    expect(TestBed.inject(LanguageService).currentLanguage()).toBe('pt');
    expect(window.localStorage.getItem(LANGUAGE_STORAGE_KEY)).toBe('pt');
    expect(document.documentElement.lang).toBe('pt-BR');
    expect(portugueseButton.getAttribute('aria-pressed')).toBe('true');
  });
});
