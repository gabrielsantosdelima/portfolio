import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, computed, inject } from '@angular/core';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import {
  browserOnlyHttpResource,
  isResourceAwaitingResponse,
} from '../../../core/http/browser-only-http-resource';
import { EmployerSkills } from '../models/employer-skills';
import { SkillCategory } from '../models/skill-category';
import { SkillCategoryList } from '../skill-category-list/skill-category-list';
import { SkillsEmptyState } from '../skills-empty-state/skills-empty-state';
import { SkillsErrorState } from '../skills-error-state/skills-error-state';
import { SkillsSkeleton } from '../skills-skeleton/skills-skeleton';

@Component({
  selector: 'app-skills-page',
  imports: [SkillCategoryList, SkillsSkeleton, SkillsEmptyState, SkillsErrorState, TranslatePipe],
  templateUrl: './skills-page.html',
  styleUrl: './skills-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillsPage {
  private readonly apiBaseUrl = inject(API_BASE_URL);

  protected readonly skillsResource = browserOnlyHttpResource<readonly SkillCategory[]>(
    () => `${this.apiBaseUrl}/skills`,
  );

  private readonly employerSkillsResource = browserOnlyHttpResource<readonly EmployerSkills[]>(
    () => `${this.apiBaseUrl}/resume/employer-skills`,
  );

  protected readonly employerSkills = computed<readonly EmployerSkills[]>(() =>
    this.employerSkillsResource.hasValue() ? this.employerSkillsResource.value() : [],
  );

  protected readonly isSkillsRequestInProgress = computed(() =>
    isResourceAwaitingResponse(this.skillsResource),
  );

  protected readonly hasSkillsRequestFailed = computed(
    () => this.skillsResource.status() === 'error',
  );

  protected readonly loadedSkillCategories = computed<readonly SkillCategory[]>(() =>
    this.skillsResource.hasValue() ? this.skillsResource.value() : [],
  );

  protected retryLoadingSkills(): void {
    this.skillsResource.reload();
  }
}
