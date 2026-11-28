import { TestBed } from '@angular/core/testing';
import { ContactMessageService, ContactSendError } from '../services/contact-message.service';
import { ContactPage } from './contact-page';

describe('ContactPage', () => {
  const sendContactMessage = vi.fn<ContactMessageService['sendContactMessage']>();

  beforeEach(() => {
    sendContactMessage.mockReset();
    TestBed.configureTestingModule({
      providers: [{ provide: ContactMessageService, useValue: { sendContactMessage } }],
    });
  });

  afterEach(() => {
    window.localStorage.clear();
    document.documentElement.lang = 'en';
  });

  async function renderPageAndSubmitValidMessage(): Promise<{
    element: HTMLElement;
    settle: () => Promise<void>;
  }> {
    const pageFixture = TestBed.createComponent(ContactPage);
    await pageFixture.whenStable();
    const element = pageFixture.nativeElement as HTMLElement;
    const setField = (selector: string, value: string): void => {
      const field = element.querySelector<HTMLInputElement | HTMLTextAreaElement>(selector);
      if (field === null) {
        throw new Error(`Missing ${selector}`);
      }
      field.value = value;
      field.dispatchEvent(new Event('input'));
    };
    setField('#contact-name-input', 'Ada');
    setField('#contact-email-input', 'ada@example.com');
    setField('#contact-message-input', 'Hello, I would like to talk about a project.');
    element.querySelector('form')?.dispatchEvent(new Event('submit', { cancelable: true }));
    return { element, settle: () => pageFixture.whenStable() };
  }

  it('shows a confirmation after a successful send and lets the visitor write another message', async () => {
    sendContactMessage.mockResolvedValue(undefined);

    const { element, settle } = await renderPageAndSubmitValidMessage();
    await settle();

    expect(sendContactMessage).toHaveBeenCalledWith({
      name: 'Ada',
      email: 'ada@example.com',
      message: 'Hello, I would like to talk about a project.',
      website: '',
    });
    expect(element.querySelector('[role="status"]')?.textContent).toContain('Message sent');
    expect(element.querySelector('form')).toBeNull();

    element.querySelector<HTMLButtonElement>('.contact-notice-button')?.click();
    await settle();

    expect(element.querySelector('form')).not.toBeNull();
  });

  it('shows the form in a sending state while the request is pending', async () => {
    sendContactMessage.mockReturnValue(new Promise(() => undefined));

    const { element, settle } = await renderPageAndSubmitValidMessage();
    TestBed.tick();
    await settle();

    expect(element.querySelector<HTMLButtonElement>('button[type="submit"]')?.disabled).toBe(true);
  });

  it.each([
    ['unavailable', 'Sending is not working right now'],
    ['rate-limited', 'You have sent several messages already'],
    ['invalid', 'Some details were not accepted'],
  ] as const)(
    'shows an alert for a %s failure and keeps the typed values',
    async (reason, text) => {
      sendContactMessage.mockRejectedValue(new ContactSendError(reason));

      const { element, settle } = await renderPageAndSubmitValidMessage();
      await settle();

      expect(element.querySelector('[role="alert"]')?.textContent).toContain(text);
      expect(element.querySelector<HTMLInputElement>('#contact-name-input')?.value).toBe('Ada');
      expect(element.querySelector<HTMLButtonElement>('button[type="submit"]')?.disabled).toBe(
        false,
      );
    },
  );
});
