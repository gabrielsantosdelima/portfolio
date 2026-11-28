using Portfolio.Domain.Certifications;

namespace Portfolio.Application.Certifications;

public sealed record CertificationDto(
    string Name,
    string Issuer,
    DateOnly IssuedOn,
    DateOnly? ExpiresOn,
    bool IsExpired,
    string? CredentialId,
    Uri VerificationUrl,
    Uri? BadgeImageUrl)
{
    public static CertificationDto FromCertification(Certification certification, DateOnly referenceDate) => new(
        certification.Name,
        certification.Issuer,
        certification.IssuedOn,
        certification.ExpiresOn,
        certification.IsExpiredOn(referenceDate),
        certification.CredentialId,
        certification.VerificationUrl,
        certification.BadgeImageUrl);
}
