import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { SOCIAL_LINKS } from '../../core/config/social-links.token';
import { ResumeDownload } from '../../features/resume/resume-download/resume-download';

@Component({
  selector: 'app-site-footer',
  imports: [ResumeDownload],
  templateUrl: './site-footer.html',
  styleUrl: './site-footer.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SiteFooter {
  protected readonly socialLinks = inject(SOCIAL_LINKS);
}
