import { ChangeDetectionStrategy, Component } from '@angular/core';
import { CareerHero } from '../../introduction/career-hero/career-hero';
import { ImpactResults } from '../../introduction/impact-results/impact-results';
import { ProjectsPage } from '../projects-page/projects-page';

@Component({
  selector: 'app-projects-landing-page',
  imports: [CareerHero, ImpactResults, ProjectsPage],
  template: `
    <div class="page-section">
      <app-career-hero />
      <app-impact-results />
    </div>
    <app-projects-page />
  `,
  styles: `
    app-impact-results {
      display: block;
      margin-top: var(--space-16);
    }
  `,
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ProjectsLandingPage {}
