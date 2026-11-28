import { TestBed } from '@angular/core/testing';
import { AnalyticsService } from '../../../core/analytics/analytics.service';
import { ResumeDownloadService } from '../services/resume-download.service';
import { ResumeDownload } from './resume-download';

describe('ResumeDownload analytics', () => {
  const downloadResume = vi.fn<() => Promise<void>>();
  const trackEvent = vi.fn<AnalyticsService['trackEvent']>();

  beforeEach(() => {
    downloadResume.mockReset();
    trackEvent.mockReset();
    TestBed.configureTestingModule({
      providers: [
        { provide: ResumeDownloadService, useValue: { downloadResume } },
        { provide: AnalyticsService, useValue: { trackEvent } },
      ],
    });
  });

  async function clickDownload(): Promise<void> {
    const resumeDownloadFixture = TestBed.createComponent(ResumeDownload);
    await resumeDownloadFixture.whenStable();
    (resumeDownloadFixture.nativeElement as HTMLElement).querySelector('button')?.click();
    await resumeDownloadFixture.whenStable();
  }

  it('records a resume download event after the download succeeds', async () => {
    downloadResume.mockResolvedValue(undefined);

    await clickDownload();

    expect(trackEvent).toHaveBeenCalledExactlyOnceWith('Resume Download');
  });

  it('records nothing when the download fails', async () => {
    downloadResume.mockRejectedValue(new Error('missing'));

    await clickDownload();

    expect(trackEvent).not.toHaveBeenCalled();
  });
});
