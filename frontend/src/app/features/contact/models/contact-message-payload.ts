export interface ContactMessagePayload {
  readonly name: string;
  readonly email: string;
  readonly message: string;
  readonly website: string;
}

export const CONTACT_NAME_MAXIMUM_LENGTH = 100;
export const CONTACT_EMAIL_MAXIMUM_LENGTH = 254;
export const CONTACT_MESSAGE_MINIMUM_LENGTH = 10;
export const CONTACT_MESSAGE_MAXIMUM_LENGTH = 4000;
