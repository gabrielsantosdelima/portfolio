import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { SkillCategory } from '../models/skill-category';

@Component({
  selector: 'app-skill-category-list',
  templateUrl: './skill-category-list.html',
  styleUrl: './skill-category-list.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillCategoryList {
  readonly skillCategories = input.required<readonly SkillCategory[]>();

  protected buildIconMonogram(skillName: string): string {
    return skillName.replace(/[^A-Za-z0-9]/g, '').slice(0, 2);
  }
}
