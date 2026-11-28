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
}
