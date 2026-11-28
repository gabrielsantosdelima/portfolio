namespace Portfolio.Domain.Experience;

public sealed record ExperienceEntry(
    ExperienceKind Kind,
    string Title,
    string Organization,
    string? Location,
    DateOnly StartDate,
    DateOnly? EndDate,
    string? Summary,
    IReadOnlyList<string> Highlights)
{
    public bool IsCurrent => EndDate is null;
}
