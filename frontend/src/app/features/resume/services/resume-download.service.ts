import { HttpClient } from '@angular/common/http';
import { Injectable, Injector, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { BrowserFileSaver } from '../../../core/files/browser-file-saver';
import { extractFileNameFromContentDisposition } from './content-disposition-file-name';

const FALLBACK_RESUME_FILE_NAME = 'Gabriel-Lima-Resume.pdf';

@Injectable({ providedIn: 'root' })
export class ResumeDownloadService {
  private readonly injector = inject(Injector);
  private readonly apiBaseUrl = inject(API_BASE_URL);
  private readonly browserFileSaver = inject(BrowserFileSaver);

  async downloadResume(): Promise<void> {
    const resumeResponse = await firstValueFrom(
      this.injector.get(HttpClient).get(`${this.apiBaseUrl}/resume`, {
        observe: 'response',
        responseType: 'blob',
      }),
    );

    if (resumeResponse.body === null) {
      throw new Error('The resume response contained no content.');
    }

    this.browserFileSaver.save(
      resumeResponse.body,
      extractFileNameFromContentDisposition(
        resumeResponse.headers.get('Content-Disposition'),
        FALLBACK_RESUME_FILE_NAME,
      ),
    );
  }
}
