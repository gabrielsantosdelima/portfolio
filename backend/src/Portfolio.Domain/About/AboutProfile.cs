namespace Portfolio.Domain.About;

public sealed record AboutProfile(
    string Name,
    string Headline,
    string? Location,
    IReadOnlyList<string> BioParagraphs,
    string PhotoPath,
    string PhotoAltText);
