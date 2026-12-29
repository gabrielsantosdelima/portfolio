namespace Portfolio.Application.Resume;

public sealed record ResumeHighlightsDto(
    ResumeVolumeHighlightDto? VolumeHighlight,
    IReadOnlyList<ResumeHighlightDto> ImprovementHighlights);
