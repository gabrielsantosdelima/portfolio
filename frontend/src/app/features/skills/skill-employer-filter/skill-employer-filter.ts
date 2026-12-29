import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';

@Component({
  selector: 'app-skill-employer-filter',
  imports: [TranslatePipe],
  templateUrl: './skill-employer-filter.html',
  styleUrl: './skill-employer-filter.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillEmployerFilter {
  readonly organizations = input.required<readonly string[]>();
  readonly selectedOrganization = input.required<string | null>();
  readonly organizationSelected = output<string | null>();
}
