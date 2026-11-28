import { HttpClient, HttpErrorResponse } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { firstValueFrom } from 'rxjs';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { ContactMessagePayload } from '../models/contact-message-payload';

export type ContactSendFailureReason = 'rate-limited' | 'invalid' | 'unavailable';

export class ContactSendError extends Error {
  constructor(readonly failureReason: ContactSendFailureReason) {
    super(`The contact message could not be sent: ${failureReason}`);
  }
}

@Injectable({ providedIn: 'root' })
export class ContactMessageService {
  private readonly httpClient = inject(HttpClient);
  private readonly apiBaseUrl = inject(API_BASE_URL);

  async sendContactMessage(payload: ContactMessagePayload): Promise<void> {
    try {
      await firstValueFrom(this.httpClient.post(`${this.apiBaseUrl}/contact`, payload));
    } catch (error) {
      throw new ContactSendError(this.classifyFailure(error));
    }
  }

  private classifyFailure(error: unknown): ContactSendFailureReason {
    if (!(error instanceof HttpErrorResponse)) {
      return 'unavailable';
    }
    if (error.status === 429) {
      return 'rate-limited';
    }
    if (error.status === 400 || error.status === 413) {
      return 'invalid';
    }
    return 'unavailable';
  }
}
