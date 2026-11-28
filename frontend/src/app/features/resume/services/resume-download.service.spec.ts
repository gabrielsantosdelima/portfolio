import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { BrowserFileSaver } from '../../../core/files/browser-file-saver';
import { ResumeDownloadService } from './resume-download.service';

const TEST_API_BASE_URL = 'https://api.portfolio.test';
const RESUME_ENDPOINT_URL = `${TEST_API_BASE_URL}/resume`;

describe('ResumeDownloadService', () => {
  let httpTestingController: HttpTestingController;
  let save: ReturnType<typeof vi.fn<(fileContent: Blob, fileName: string) => void>>;

  beforeEach(() => {
    save = vi.fn();
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: TEST_API_BASE_URL },
        { provide: BrowserFileSaver, useValue: { save } },
      ],
    });
    httpTestingController = TestBed.inject(HttpTestingController);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  async function awaitInjectorBackedRequest(): Promise<ReturnType<HttpTestingController['expectOne']>> {
    await Promise.resolve();
    return httpTestingController.expectOne(RESUME_ENDPOINT_URL);
  }

  it('requests the resume as a blob from the configured API base URL', async () => {
    const downloadOutcome = TestBed.inject(ResumeDownloadService).downloadResume();
    const resumeRequest = await awaitInjectorBackedRequest();

    expect(resumeRequest.request.method).toBe('GET');
    expect(resumeRequest.request.responseType).toBe('blob');
    resumeRequest.flush(new Blob(['pdf']));
    await downloadOutcome;
  });

  it('saves the downloaded content using the file name from Content-Disposition', async () => {
    const downloadOutcome = TestBed.inject(ResumeDownloadService).downloadResume();
    const resumeRequest = await awaitInjectorBackedRequest();

    resumeRequest.flush(new Blob(['pdf']), {
      headers: { 'Content-Disposition': 'attachment; filename=Gabriel-Lima-Resume.pdf' },
    });
    await downloadOutcome;

    expect(save).toHaveBeenCalledTimes(1);
    expect(save.mock.calls[0][1]).toBe('Gabriel-Lima-Resume.pdf');
    expect(save.mock.calls[0][0]).toBeInstanceOf(Blob);
  });

  it('falls back to a descriptive file name when the header is missing', async () => {
    const downloadOutcome = TestBed.inject(ResumeDownloadService).downloadResume();
    const resumeRequest = await awaitInjectorBackedRequest();

    resumeRequest.flush(new Blob(['pdf']));
    await downloadOutcome;

    expect(save.mock.calls[0][1]).toBe('Gabriel-Lima-Resume.pdf');
  });

  it('rejects and saves nothing when the API responds with an error', async () => {
    const downloadOutcome = TestBed.inject(ResumeDownloadService).downloadResume();
    const resumeRequest = await awaitInjectorBackedRequest();

    resumeRequest.flush(null, { status: 404, statusText: 'Not Found' });

    await expect(downloadOutcome).rejects.toBeDefined();
    expect(save).not.toHaveBeenCalled();
  });
});
