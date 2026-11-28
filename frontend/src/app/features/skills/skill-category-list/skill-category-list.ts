import { ChangeDetectionStrategy, Component, computed, inject, input } from '@angular/core';
import { LanguageService } from '../../../core/i18n/language.service';
import { SkillCategory } from '../models/skill-category';
import { resolveSkillIconPath } from '../skill-icon-catalog';
import { sortSkillsWithIconsFirstThenByName } from '../skill-ordering';

@Component({
  selector: 'app-skill-category-list',
  templateUrl: './skill-category-list.html',
  styleUrl: './skill-category-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillCategoryList {
  private readonly languageService = inject(LanguageService);

  readonly skillCategories = input.required<readonly SkillCategory[]>();

  protected readonly orderedSkillCategories = computed<readonly SkillCategory[]>(() =>
    this.skillCategories().map((skillCategory) => ({
      ...skillCategory,
      skills: sortSkillsWithIconsFirstThenByName(
        skillCategory.skills,
        this.languageService.formattingLocale(),
      ),
    })),
  );

  protected resolveIconPath(iconIdentifier: string): string | null {
    return resolveSkillIconPath(iconIdentifier);
  }
}
