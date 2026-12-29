import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { LanguageService } from '../../../core/i18n/language.service';
import { CareerHero } from './career-hero';

describe('CareerHero', () => {
  afterEach(() => localStorage.clear());

  it('follows the selected language in the headline', async () => {
    await TestBed.configureTestingModule({
      imports: [CareerHero],
      providers: [provideRouter([])],
    }).compileComponents();
    const heroFixture = TestBed.createComponent(CareerHero);
    await heroFixture.whenStable();
    const statement = (heroFixture.nativeElement as HTMLElement).querySelector(
      '.career-hero-statement',
    )!;

    TestBed.inject(LanguageService).selectLanguage('pt');
    await heroFixture.whenStable();

    expect(statement.textContent?.replace(/\s+/g, ' ').trim()).toBe(
      'Levo sistemas legados para o .NET moderno.',
    );
  });
});
