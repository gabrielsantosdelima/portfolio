import { ChangeDetectionStrategy, Component, ViewEncapsulation, input } from '@angular/core';

@Component({
  selector: 'app-readme-content',
  templateUrl: './readme-content.html',
  styleUrl: './readme-content.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
  encapsulation: ViewEncapsulation.None,
})
export class ReadmeContent {
  readonly readmeHtml = input.required<string>();
}
