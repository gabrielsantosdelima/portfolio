import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { ProjectFilterCriteria } from '../filtering/project-filter-criteria';

@Component({
  selector: 'app-projects-filter-bar',
  imports: [TranslatePipe],
  templateUrl: './projects-filter-bar.html',
  styleUrl: './projects-filter-bar.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectsFilterBar {
  readonly criteria = input.required<ProjectFilterCriteria>();
  readonly availableLanguages = input.required<readonly string[]>();
  readonly availableTopics = input.required<readonly string[]>();
  readonly resultCount = input.required<number>();

  readonly criteriaChanged = output<ProjectFilterCriteria>();

  protected updateSearchText(event: Event): void {
    this.criteriaChanged.emit({
      ...this.criteria(),
      searchText: (event.target as HTMLInputElement).value,
    });
  }

  protected updateLanguage(event: Event): void {
    this.criteriaChanged.emit({
      ...this.criteria(),
      language: (event.target as HTMLSelectElement).value,
    });
  }

  protected updateTopic(event: Event): void {
    this.criteriaChanged.emit({
      ...this.criteria(),
      topic: (event.target as HTMLSelectElement).value,
    });
  }
}
