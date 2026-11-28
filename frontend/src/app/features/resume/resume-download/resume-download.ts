import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { ChangeDetectionStrategy, Component, inject, signal } from '@angular/core';
import {
  AnalyticsService,
  RESUME_DOWNLOAD_EVENT_NAME,
} from '../../../core/analytics/analytics.service';
import { ResumeDownloadButton } from '../resume-download-button/resume-download-button';
import { ResumeDownloadService } from '../services/resume-download.service';

@Component({
  selector: 'app-resume-download',
  imports: [ResumeDownloadButton, TranslatePipe],
  templateUrl: './resume-download.html',
  styleUrl: './resume-download.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ResumeDownload {
  private readonly resumeDownloadService = inject(ResumeDownloadService);
  private readonly analyticsService = inject(AnalyticsService);

  protected readonly isResumeDownloadInProgress = signal(false);
  protected readonly hasResumeDownloadFailed = signal(false);

  protected async downloadResume(): Promise<void> {
    if (this.isResumeDownloadInProgress()) {
      return;
    }

    this.isResumeDownloadInProgress.set(true);
    this.hasResumeDownloadFailed.set(false);

    try {
      await this.resumeDownloadService.downloadResume();
      this.analyticsService.trackEvent(RESUME_DOWNLOAD_EVENT_NAME);
    } catch {
      this.hasResumeDownloadFailed.set(true);
    } finally {
      this.isResumeDownloadInProgress.set(false);
    }
  }
}
