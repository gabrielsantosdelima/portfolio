import { ChangeDetectionStrategy, Component, input, output } from '@angular/core';

@Component({
  selector: 'app-resume-download-button',
  templateUrl: './resume-download-button.html',
  styleUrl: './resume-download-button.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResumeDownloadButton {
  readonly isDownloadInProgress = input.required<boolean>();
  readonly downloadRequested = output<void>();

  protected requestDownload(): void {
    this.downloadRequested.emit();
  }
}
