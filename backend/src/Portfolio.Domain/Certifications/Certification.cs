namespace Portfolio.Domain.Certifications;

public sealed record Certification(
    string Name,
    string Issuer,
    DateOnly IssuedOn,
    DateOnly? ExpiresOn,
    string? CredentialId,
    Uri VerificationUrl,
    Uri? BadgeImageUrl)
{
    public bool IsExpiredOn(DateOnly referenceDate) => ExpiresOn is not null && ExpiresOn < referenceDate;
}
