import { provideHttpClient } from '@angular/common/http';
import { HttpTestingController, provideHttpClientTesting } from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../../core/config/api-base-url.token';
import { ContactMessagePayload } from '../models/contact-message-payload';
import { ContactMessageService, ContactSendError } from './contact-message.service';

const TEST_API_BASE_URL = 'https://api.portfolio.test';

const PAYLOAD: ContactMessagePayload = {
  name: 'Ada',
  email: 'ada@example.com',
  message: 'Hello, I would like to talk.',
  website: '',
};

describe('ContactMessageService', () => {
  let httpTestingController: HttpTestingController;
  let contactMessageService: ContactMessageService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
        { provide: API_BASE_URL, useValue: TEST_API_BASE_URL },
      ],
    });
    httpTestingController = TestBed.inject(HttpTestingController);
    contactMessageService = TestBed.inject(ContactMessageService);
  });

  afterEach(() => {
    httpTestingController.verify();
  });

  it('posts the payload to the contact endpoint', async () => {
    const sendPromise = contactMessageService.sendContactMessage(PAYLOAD);

    const request = httpTestingController.expectOne(`${TEST_API_BASE_URL}/contact`);
    request.flush(null, { status: 202, statusText: 'Accepted' });
    await sendPromise;

    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(PAYLOAD);
  });

  it.each([
    [429, 'rate-limited'],
    [400, 'invalid'],
    [413, 'invalid'],
    [503, 'unavailable'],
    [500, 'unavailable'],
  ])('maps a %i response to the %s failure reason', async (status, expectedReason) => {
    const sendPromise = contactMessageService.sendContactMessage(PAYLOAD);

    httpTestingController
      .expectOne(`${TEST_API_BASE_URL}/contact`)
      .flush({}, { status, statusText: 'Failure' });

    await expect(sendPromise).rejects.toMatchObject({
      constructor: ContactSendError,
      failureReason: expectedReason,
    });
  });

  it('maps a network failure to unavailable', async () => {
    const sendPromise = contactMessageService.sendContactMessage(PAYLOAD);

    httpTestingController
      .expectOne(`${TEST_API_BASE_URL}/contact`)
      .error(new ProgressEvent('error'));

    await expect(sendPromise).rejects.toMatchObject({ failureReason: 'unavailable' });
  });
});
