import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ResumeDownloadService } from '../services/resume-download.service';
import { ResumeDownload } from './resume-download';

describe('ResumeDownload', () => {
  let pendingDownloadOutcome: { resolve: () => void; reject: (reason: Error) => void };
  let downloadResume: ReturnType<typeof vi.fn<() => Promise<void>>>;

  beforeEach(() => {
    downloadResume = vi.fn(
      () =>
        new Promise<void>((resolve, reject) => {
          pendingDownloadOutcome = { resolve, reject };
        }),
    );
    TestBed.configureTestingModule({
      providers: [{ provide: ResumeDownloadService, useValue: { downloadResume } }],
    });
  });

  async function renderResumeDownload(): Promise<ComponentFixture<ResumeDownload>> {
    const resumeDownloadFixture = TestBed.createComponent(ResumeDownload);
    await resumeDownloadFixture.whenStable();
    return resumeDownloadFixture;
  }

  function findButton(resumeDownloadFixture: ComponentFixture<ResumeDownload>): HTMLButtonElement {
    return (resumeDownloadFixture.nativeElement as HTMLElement).querySelector('button')!;
  }

  function findAlert(resumeDownloadFixture: ComponentFixture<ResumeDownload>): Element | null {
    return (resumeDownloadFixture.nativeElement as HTMLElement).querySelector('[role="alert"]');
  }

  it('shows an enabled button and no error when idle', async () => {
    const resumeDownloadFixture = await renderResumeDownload();

    expect(findButton(resumeDownloadFixture).disabled).toBe(false);
    expect(findAlert(resumeDownloadFixture)).toBeNull();
    expect(downloadResume).not.toHaveBeenCalled();
  });

  it('disables the button while the download is in progress', async () => {
    const resumeDownloadFixture = await renderResumeDownload();

    findButton(resumeDownloadFixture).click();
    await resumeDownloadFixture.whenStable();

    expect(findButton(resumeDownloadFixture).disabled).toBe(true);
    expect(downloadResume).toHaveBeenCalledTimes(1);
  });

  it('re-enables the button after a successful download', async () => {
    const resumeDownloadFixture = await renderResumeDownload();
    findButton(resumeDownloadFixture).click();

    pendingDownloadOutcome.resolve();
    await resumeDownloadFixture.whenStable();

    expect(findButton(resumeDownloadFixture).disabled).toBe(false);
    expect(findAlert(resumeDownloadFixture)).toBeNull();
  });

  it('shows a friendly error and re-enables the button when the download fails', async () => {
    const resumeDownloadFixture = await renderResumeDownload();
    findButton(resumeDownloadFixture).click();

    pendingDownloadOutcome.reject(new Error('network'));
    await resumeDownloadFixture.whenStable();

    expect(findAlert(resumeDownloadFixture)?.textContent).toContain(
      'The resume could not be downloaded',
    );
    expect(findButton(resumeDownloadFixture).disabled).toBe(false);
  });

  it('clears the previous error when downloading again', async () => {
    const resumeDownloadFixture = await renderResumeDownload();
    findButton(resumeDownloadFixture).click();
    pendingDownloadOutcome.reject(new Error('network'));
    await resumeDownloadFixture.whenStable();

    findButton(resumeDownloadFixture).click();
    await resumeDownloadFixture.whenStable();

    expect(findAlert(resumeDownloadFixture)).toBeNull();
    expect(downloadResume).toHaveBeenCalledTimes(2);
  });
});
