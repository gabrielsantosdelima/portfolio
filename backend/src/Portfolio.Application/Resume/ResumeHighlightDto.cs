namespace Portfolio.Application.Resume;

public sealed record ResumeHighlightDto(
    string Organization,
    string Statement,
    int ImprovementPercentage,
    int? BeforeMilliseconds,
    int? AfterMilliseconds);
