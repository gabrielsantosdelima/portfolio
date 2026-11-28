using Portfolio.Domain.Experience;

namespace Portfolio.Infrastructure.Experience;

public sealed record ExperienceDocument(int Version, IReadOnlyList<ExperienceDocumentEntry>? Entries);

public sealed record ExperienceDocumentEntry(
    ExperienceKind Kind,
    string? Title,
    string? Organization,
    string? Location,
    DateOnly StartDate,
    DateOnly? EndDate,
    string? Summary,
    IReadOnlyList<string>? Highlights)
{
    public ExperienceEntry ToExperienceEntry() => new(
        Kind,
        RequireText(Title, nameof(Title)),
        RequireText(Organization, nameof(Organization)),
        NullIfBlank(Location),
        StartDate,
        EndDate,
        NullIfBlank(Summary),
        Highlights ?? []);

    private static string RequireText(string? text, string fieldName) =>
        string.IsNullOrWhiteSpace(text)
            ? throw new InvalidDataException($"Experience entry field '{fieldName}' is required.")
            : text.Trim();

    private static string? NullIfBlank(string? text) => string.IsNullOrWhiteSpace(text) ? null : text.Trim();
}
