export interface Certification {
  readonly name: string;
  readonly issuer: string;
  readonly issuedOn: string;
  readonly expiresOn: string | null;
  readonly isExpired: boolean;
  readonly credentialId: string | null;
  readonly verificationUrl: string;
  readonly badgeImageUrl: string | null;
}
