import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { SkillCategory } from '../models/skill-category';
import { resolveSkillIconPath } from '../skill-icon-catalog';

@Component({
  selector: 'app-skill-category-list',
  templateUrl: './skill-category-list.html',
  styleUrl: './skill-category-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillCategoryList {
  readonly skillCategories = input.required<readonly SkillCategory[]>();

  protected resolveIconPath(iconIdentifier: string): string | null {
    return resolveSkillIconPath(iconIdentifier);
  }

  protected buildIconMonogram(skillName: string): string {
    const significantWords = skillName.split(/[\s\-/]+/).filter((word) => /^[A-Za-z0-9]/.test(word));
    if (significantWords.length > 1) {
      return significantWords
        .slice(0, 3)
        .map((word) => word[0].toUpperCase())
        .join('');
    }
    return skillName.replace(/[^A-Za-z0-9]/g, '').slice(0, 2);
  }
}
