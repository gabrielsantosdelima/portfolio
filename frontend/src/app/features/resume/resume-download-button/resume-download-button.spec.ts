import { ComponentFixture, TestBed } from '@angular/core/testing';
import { ResumeDownloadButton } from './resume-download-button';

describe('ResumeDownloadButton', () => {
  async function renderButton(
    isDownloadInProgress: boolean,
  ): Promise<ComponentFixture<ResumeDownloadButton>> {
    const buttonFixture = TestBed.createComponent(ResumeDownloadButton);
    buttonFixture.componentRef.setInput('isDownloadInProgress', isDownloadInProgress);
    await buttonFixture.whenStable();
    return buttonFixture;
  }

  function findButton(buttonFixture: ComponentFixture<ResumeDownloadButton>): HTMLButtonElement {
    return (buttonFixture.nativeElement as HTMLElement).querySelector('button')!;
  }

  it('is enabled and offers the download when idle', async () => {
    const downloadButton = findButton(await renderButton(false));

    expect(downloadButton.disabled).toBe(false);
    expect(downloadButton.textContent).toContain('Download resume');
    expect(downloadButton.getAttribute('aria-busy')).toBe('false');
  });

  it('is disabled and announces progress while downloading', async () => {
    const downloadButton = findButton(await renderButton(true));

    expect(downloadButton.disabled).toBe(true);
    expect(downloadButton.textContent).toContain('Preparing resume');
    expect(downloadButton.getAttribute('aria-busy')).toBe('true');
  });

  it('emits a download request when clicked', async () => {
    const buttonFixture = await renderButton(false);
    const downloadRequestListener = vi.fn();
    buttonFixture.componentInstance.downloadRequested.subscribe(downloadRequestListener);

    findButton(buttonFixture).click();

    expect(downloadRequestListener).toHaveBeenCalledTimes(1);
  });
});
