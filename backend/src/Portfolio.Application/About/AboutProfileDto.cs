using Portfolio.Domain.About;

namespace Portfolio.Application.About;

public sealed record AboutProfileDto(
    string Name,
    string Headline,
    string? Location,
    IReadOnlyList<string> BioParagraphs,
    string PhotoPath,
    string PhotoAltText)
{
    public static AboutProfileDto FromAboutProfile(AboutProfile aboutProfile) => new(
        aboutProfile.Name,
        aboutProfile.Headline,
        aboutProfile.Location,
        aboutProfile.BioParagraphs,
        aboutProfile.PhotoPath,
        aboutProfile.PhotoAltText);
}
