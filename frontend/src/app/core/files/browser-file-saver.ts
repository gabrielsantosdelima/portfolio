import { DOCUMENT } from '@angular/common';
import { Injectable, inject } from '@angular/core';

@Injectable({ providedIn: 'root' })
export class BrowserFileSaver {
  private readonly document = inject(DOCUMENT);

  save(fileContent: Blob, fileName: string): void {
    const temporaryObjectUrl = URL.createObjectURL(fileContent);
    const temporaryDownloadAnchor = this.document.createElement('a');
    temporaryDownloadAnchor.href = temporaryObjectUrl;
    temporaryDownloadAnchor.download = fileName;
    temporaryDownloadAnchor.hidden = true;

    this.document.body.appendChild(temporaryDownloadAnchor);
    temporaryDownloadAnchor.click();
    temporaryDownloadAnchor.remove();
    URL.revokeObjectURL(temporaryObjectUrl);
  }
}
