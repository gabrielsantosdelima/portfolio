using Portfolio.Domain.About;

namespace Portfolio.Infrastructure.About;

public sealed record AboutDocument(
    int Version,
    string? Name,
    string? Headline,
    string? Location,
    IReadOnlyList<string>? BioParagraphs,
    string? PhotoPath,
    string? PhotoAltText)
{
    public AboutProfile ToAboutProfile() => new(
        RequireText(Name, nameof(Name)),
        RequireText(Headline, nameof(Headline)),
        string.IsNullOrWhiteSpace(Location) ? null : Location.Trim(),
        RequireParagraphs(BioParagraphs),
        RequireSafePhotoPath(PhotoPath),
        RequireText(PhotoAltText, nameof(PhotoAltText)));

    private static string RequireText(string? text, string fieldName) =>
        string.IsNullOrWhiteSpace(text)
            ? throw new InvalidDataException($"About field '{fieldName}' is required.")
            : text.Trim();

    private static IReadOnlyList<string> RequireParagraphs(IReadOnlyList<string>? paragraphs)
    {
        IReadOnlyList<string> nonBlankParagraphs =
        [
            .. (paragraphs ?? []).Where(paragraph => !string.IsNullOrWhiteSpace(paragraph)).Select(paragraph => paragraph.Trim()),
        ];

        return nonBlankParagraphs.Count > 0
            ? nonBlankParagraphs
            : throw new InvalidDataException("About field 'BioParagraphs' needs at least one paragraph.");
    }

    private static string RequireSafePhotoPath(string? photoPath)
    {
        var trimmedPhotoPath = photoPath?.Trim() ?? string.Empty;
        var isSiteRelativePath = trimmedPhotoPath.StartsWith('/') && !trimmedPhotoPath.StartsWith("//", StringComparison.Ordinal);
        var isSecureWebUrl = Uri.TryCreate(trimmedPhotoPath, UriKind.Absolute, out var parsedUrl) && parsedUrl.Scheme == Uri.UriSchemeHttps;

        return isSiteRelativePath || isSecureWebUrl
            ? trimmedPhotoPath
            : throw new InvalidDataException("About field 'PhotoPath' must be a site-relative path or an https URL.");
    }
}
