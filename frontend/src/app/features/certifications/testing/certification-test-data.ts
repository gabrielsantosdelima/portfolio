import { Certification } from '../models/certification';

export function createCertificationTestData(
  certificationOverrides: Partial<Certification> = {},
): Certification {
  return {
    name: 'Cloud Fundamentals',
    issuer: 'Cloud Org',
    issuedOn: '2024-06-01',
    isIssuedOnYearOnly: false,
    expiresOn: null,
    isExpired: false,
    credentialId: 'ABC-123',
    verificationUrl: 'https://verify.example.com/abc-123',
    badgeImageUrl: null,
    ...certificationOverrides,
  };
}
