import { ChangeDetectionStrategy, Component, inject } from '@angular/core';
import { SOCIAL_LINKS } from '../../core/config/social-links.token';

@Component({
  selector: 'app-site-footer',
  templateUrl: './site-footer.html',
  styleUrl: './site-footer.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class SiteFooter {
  protected readonly socialLinks = inject(SOCIAL_LINKS);
}
