import { ChangeDetectionStrategy, Component, computed, inject, signal } from '@angular/core';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { TranslationKey } from '../../../core/i18n/translations/english-translations';
import { ContactForm } from '../contact-form/contact-form';
import { ContactMessagePayload } from '../models/contact-message-payload';
import {
  ContactMessageService,
  ContactSendError,
  ContactSendFailureReason,
} from '../services/contact-message.service';

type ContactSubmissionStatus = 'editing' | 'sending' | 'sent' | 'failed';

const FAILURE_MESSAGE_KEYS: Record<ContactSendFailureReason, TranslationKey> = {
  'rate-limited': 'contact.failureRateLimited',
  invalid: 'contact.failureInvalid',
  unavailable: 'contact.failureUnavailable',
};

@Component({
  selector: 'app-contact-page',
  imports: [ContactForm, TranslatePipe],
  templateUrl: './contact-page.html',
  styleUrl: './contact-page.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ContactPage {
  private readonly contactMessageService = inject(ContactMessageService);

  protected readonly submissionStatus = signal<ContactSubmissionStatus>('editing');
  protected readonly failureMessageKey = signal<TranslationKey>('contact.failureUnavailable');
  protected readonly isSending = computed(() => this.submissionStatus() === 'sending');

  protected async sendMessage(payload: ContactMessagePayload): Promise<void> {
    this.submissionStatus.set('sending');

    try {
      await this.contactMessageService.sendContactMessage(payload);
      this.submissionStatus.set('sent');
    } catch (error) {
      const failureReason = error instanceof ContactSendError ? error.failureReason : 'unavailable';
      this.failureMessageKey.set(FAILURE_MESSAGE_KEYS[failureReason]);
      this.submissionStatus.set('failed');
    }
  }

  protected startAnotherMessage(): void {
    this.submissionStatus.set('editing');
  }
}
