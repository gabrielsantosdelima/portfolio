using Portfolio.Domain.Certifications;

namespace Portfolio.Infrastructure.Certifications;

public sealed record CertificationDocument(int Version, IReadOnlyList<CertificationDocumentEntry>? Certifications);

public sealed record CertificationDocumentEntry(
    string? Name,
    string? Issuer,
    DateOnly IssuedOn,
    DateOnly? ExpiresOn,
    string? CredentialId,
    string? VerificationUrl,
    string? BadgeImageUrl,
    bool IssuedOnYearOnly = false)
{
    public Certification ToCertification() => new(
        RequireText(Name, nameof(Name)),
        RequireText(Issuer, nameof(Issuer)),
        IssuedOn,
        ExpiresOn,
        NullIfBlank(CredentialId),
        NullIfBlank(VerificationUrl) is null ? null : RequireWebUrl(VerificationUrl, nameof(VerificationUrl)),
        NullIfBlank(BadgeImageUrl) is null ? null : RequireWebUrl(BadgeImageUrl, nameof(BadgeImageUrl)),
        IssuedOnYearOnly);

    private static string RequireText(string? text, string fieldName) =>
        string.IsNullOrWhiteSpace(text)
            ? throw new InvalidDataException($"Certification field '{fieldName}' is required.")
            : text.Trim();

    private static string? NullIfBlank(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();

    private static Uri RequireWebUrl(string? candidateUrl, string fieldName)
    {
        var isWebUrl = Uri.TryCreate(candidateUrl?.Trim(), UriKind.Absolute, out var parsedUrl)
            && (parsedUrl.Scheme == Uri.UriSchemeHttps || parsedUrl.Scheme == Uri.UriSchemeHttp);

        return isWebUrl
            ? parsedUrl!
            : throw new InvalidDataException($"Certification field '{fieldName}' must be an absolute http or https URL.");
    }
}
