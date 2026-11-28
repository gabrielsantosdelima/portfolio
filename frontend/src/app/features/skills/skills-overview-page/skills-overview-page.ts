import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component } from '@angular/core';
import { LanguageUsageSection } from '../language-usage-section/language-usage-section';
import { SkillsPage } from '../skills-page/skills-page';

@Component({
  selector: 'app-skills-overview-page',
  imports: [SkillsPage, LanguageUsageSection, TranslatePipe],
  templateUrl: './skills-overview-page.html',
  styleUrl: './skills-overview-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SkillsOverviewPage {}
