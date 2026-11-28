import { ChangeDetectionStrategy, Component, input } from '@angular/core';
import { AboutProfile } from '../models/about-profile';

@Component({
  selector: 'app-about-profile-card',
  templateUrl: './about-profile-card.html',
  styleUrl: './about-profile-card.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class AboutProfileCard {
  readonly aboutProfile = input.required<AboutProfile>();
}
