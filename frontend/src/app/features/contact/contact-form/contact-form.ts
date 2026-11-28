import {
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  inject,
  input,
  output,
  signal,
} from '@angular/core';
import { FormControl, FormGroup, ReactiveFormsModule, Validators } from '@angular/forms';
import { TranslatePipe } from '../../../core/i18n/translate.pipe';
import { TranslationKey } from '../../../core/i18n/translations/english-translations';
import {
  CONTACT_EMAIL_MAXIMUM_LENGTH,
  CONTACT_MESSAGE_MAXIMUM_LENGTH,
  CONTACT_MESSAGE_MINIMUM_LENGTH,
  CONTACT_NAME_MAXIMUM_LENGTH,
  ContactMessagePayload,
} from '../models/contact-message-payload';

const CONTACT_FIELD_NAMES = ['name', 'email', 'message'] as const;

type ContactFieldName = (typeof CONTACT_FIELD_NAMES)[number];

@Component({
  selector: 'app-contact-form',
  imports: [ReactiveFormsModule, TranslatePipe],
  templateUrl: './contact-form.html',
  styleUrl: './contact-form.scss',
  changeDetection: ChangeDetectionStrategy.OnPush,
})
export class ContactForm {
  private readonly hostElement = inject<ElementRef<HTMLElement>>(ElementRef);

  readonly isSending = input.required<boolean>();
  readonly messageSubmitted = output<ContactMessagePayload>();

  protected readonly nameMaximumLength = CONTACT_NAME_MAXIMUM_LENGTH;
  protected readonly emailMaximumLength = CONTACT_EMAIL_MAXIMUM_LENGTH;
  protected readonly messageMaximumLength = CONTACT_MESSAGE_MAXIMUM_LENGTH;

  protected readonly hasSubmitBeenAttempted = signal(false);

  protected readonly contactForm = new FormGroup({
    name: new FormControl('', {
      nonNullable: true,
      validators: [Validators.required, Validators.maxLength(CONTACT_NAME_MAXIMUM_LENGTH)],
    }),
    email: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.email,
        Validators.maxLength(CONTACT_EMAIL_MAXIMUM_LENGTH),
      ],
    }),
    message: new FormControl('', {
      nonNullable: true,
      validators: [
        Validators.required,
        Validators.minLength(CONTACT_MESSAGE_MINIMUM_LENGTH),
        Validators.maxLength(CONTACT_MESSAGE_MAXIMUM_LENGTH),
      ],
    }),
    website: new FormControl('', { nonNullable: true }),
  });

  protected resolveErrorMessageKey(fieldName: ContactFieldName): TranslationKey | null {
    const fieldControl = this.contactForm.controls[fieldName];
    const shouldShowErrors =
      fieldControl.invalid && (fieldControl.touched || this.hasSubmitBeenAttempted());
    if (!shouldShowErrors) {
      return null;
    }

    const fieldErrors = fieldControl.errors ?? {};
    if (fieldErrors['required']) {
      return `contact.${fieldName}Required`;
    }
    if (fieldErrors['email']) {
      return 'contact.emailInvalid';
    }
    if (fieldErrors['minlength']) {
      return 'contact.messageTooShort';
    }
    return `contact.${fieldName}TooLong`;
  }

  protected submitMessage(submitEvent: Event): void {
    submitEvent.preventDefault();
    this.hasSubmitBeenAttempted.set(true);
    if (this.isSending()) {
      return;
    }
    if (this.contactForm.invalid) {
      this.focusFirstInvalidField();
      return;
    }

    const formValue = this.contactForm.getRawValue();
    this.messageSubmitted.emit({
      name: formValue.name.trim(),
      email: formValue.email.trim(),
      message: formValue.message.trim(),
      website: formValue.website,
    });
  }

  private focusFirstInvalidField(): void {
    const firstInvalidFieldName = CONTACT_FIELD_NAMES.find(
      (fieldName) => this.contactForm.controls[fieldName].invalid,
    );
    if (firstInvalidFieldName === undefined) {
      return;
    }

    this.hostElement.nativeElement
      .querySelector<HTMLElement>(`#contact-${firstInvalidFieldName}-input`)
      ?.focus();
  }
}
