import { TestBed } from '@angular/core/testing';
import { LanguageService } from '../../../core/i18n/language.service';
import { ContactMessagePayload } from '../models/contact-message-payload';
import { ContactForm } from './contact-form';

describe('ContactForm', () => {
  afterEach(() => {
    window.localStorage.clear();
    document.documentElement.lang = 'en';
  });

  async function renderForm(isSending = false): Promise<{
    element: HTMLElement;
    submittedPayloads: ContactMessagePayload[];
    settle: () => Promise<void>;
  }> {
    await TestBed.configureTestingModule({ imports: [ContactForm] }).compileComponents();
    const formFixture = TestBed.createComponent(ContactForm);
    formFixture.componentRef.setInput('isSending', isSending);
    const submittedPayloads: ContactMessagePayload[] = [];
    formFixture.componentInstance.messageSubmitted.subscribe((payload) =>
      submittedPayloads.push(payload),
    );
    await formFixture.whenStable();
    return {
      element: formFixture.nativeElement as HTMLElement,
      submittedPayloads,
      settle: () => formFixture.whenStable(),
    };
  }

  function fillField(element: HTMLElement, selector: string, value: string): void {
    const field = element.querySelector<HTMLInputElement | HTMLTextAreaElement>(selector);
    if (field === null) {
      throw new Error(`Missing field ${selector}`);
    }
    field.value = value;
    field.dispatchEvent(new Event('input'));
  }

  function fillValidMessage(element: HTMLElement): void {
    fillField(element, '#contact-name-input', '  Ada Lovelace ');
    fillField(element, '#contact-email-input', 'ada@example.com');
    fillField(element, '#contact-message-input', 'Hello, I would like to talk about a project.');
  }

  function submit(element: HTMLElement): void {
    element.querySelector('form')?.dispatchEvent(new Event('submit', { cancelable: true }));
  }

  it('labels every visible field and exposes a submit button', async () => {
    const { element } = await renderForm();

    for (const fieldId of ['contact-name-input', 'contact-email-input', 'contact-message-input']) {
      expect(element.querySelector(`label[for="${fieldId}"]`)).not.toBeNull();
    }
    expect(element.querySelector('button[type="submit"]')?.textContent?.trim()).toBe(
      'Send message',
    );
  });

  it('shows required-field errors, links them to the fields and focuses the first invalid one', async () => {
    const { element, submittedPayloads, settle } = await renderForm();
    document.body.appendChild(element);

    submit(element);
    await settle();

    expect(submittedPayloads).toHaveLength(0);
    const nameInput = element.querySelector<HTMLInputElement>('#contact-name-input');
    expect(nameInput?.getAttribute('aria-invalid')).toBe('true');
    expect(nameInput?.getAttribute('aria-describedby')).toBe('contact-name-error');
    expect(element.querySelector('#contact-name-error')?.textContent).toContain('Enter your name.');
    expect(element.querySelector('#contact-email-error')?.textContent).toContain(
      'Enter your email address.',
    );
    expect(element.querySelector('#contact-message-error')?.textContent).toContain(
      'Write a message.',
    );
    expect(document.activeElement).toBe(nameInput);
    element.remove();
  });

  it('rejects an invalid email address and a message that is too short', async () => {
    const { element, submittedPayloads, settle } = await renderForm();
    fillField(element, '#contact-name-input', 'Ada');
    fillField(element, '#contact-email-input', 'not-an-email');
    fillField(element, '#contact-message-input', 'short');

    submit(element);
    await settle();

    expect(submittedPayloads).toHaveLength(0);
    expect(element.querySelector('#contact-email-error')?.textContent).toContain(
      'Enter a valid email address.',
    );
    expect(element.querySelector('#contact-message-error')?.textContent).toContain(
      'Write at least 10 characters.',
    );
  });

  it('emits the trimmed payload when the form is valid', async () => {
    const { element, submittedPayloads } = await renderForm();
    fillValidMessage(element);

    submit(element);

    expect(submittedPayloads).toEqual([
      {
        name: 'Ada Lovelace',
        email: 'ada@example.com',
        message: 'Hello, I would like to talk about a project.',
        website: '',
      },
    ]);
  });

  it('passes a filled honeypot through so the server can drop the message', async () => {
    const { element, submittedPayloads } = await renderForm();
    fillValidMessage(element);
    fillField(element, '#contact-website-input', 'https://spam.example');

    submit(element);

    expect(submittedPayloads[0].website).toBe('https://spam.example');
  });

  it('keeps the honeypot out of the accessibility tree and the tab order', async () => {
    const { element } = await renderForm();

    const trap = element.querySelector('.contact-trap');

    expect(trap?.getAttribute('aria-hidden')).toBe('true');
    expect(trap?.querySelector('input')?.getAttribute('tabindex')).toBe('-1');
  });

  it('disables the button and ignores submits while sending', async () => {
    const { element, submittedPayloads } = await renderForm(true);
    fillValidMessage(element);

    submit(element);

    const button = element.querySelector<HTMLButtonElement>('button[type="submit"]');
    expect(button?.disabled).toBe(true);
    expect(button?.getAttribute('aria-busy')).toBe('true');
    expect(button?.textContent).toContain('Sending…');
    expect(submittedPayloads).toHaveLength(0);
  });

  it('translates labels and errors', async () => {
    const { element, settle } = await renderForm();
    TestBed.inject(LanguageService).selectLanguage('pt');

    submit(element);
    await settle();

    expect(element.querySelector('label[for="contact-name-input"]')?.textContent).toBe('Nome');
    expect(element.querySelector('#contact-name-error')?.textContent).toContain(
      'Informe seu nome.',
    );
  });
});
