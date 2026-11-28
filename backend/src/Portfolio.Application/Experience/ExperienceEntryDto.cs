using Portfolio.Domain.Experience;

namespace Portfolio.Application.Experience;

public sealed record ExperienceEntryDto(
    string Kind,
    string Title,
    string Organization,
    string? Location,
    DateOnly StartDate,
    DateOnly? EndDate,
    bool IsCurrent,
    string? Summary,
    IReadOnlyList<string> Highlights)
{
    public static ExperienceEntryDto FromExperienceEntry(ExperienceEntry experienceEntry) => new(
        experienceEntry.Kind.ToString().ToLowerInvariant(),
        experienceEntry.Title,
        experienceEntry.Organization,
        experienceEntry.Location,
        experienceEntry.StartDate,
        experienceEntry.EndDate,
        experienceEntry.IsCurrent,
        experienceEntry.Summary,
        experienceEntry.Highlights);
}
