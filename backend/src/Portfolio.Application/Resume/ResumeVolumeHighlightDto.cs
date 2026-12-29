namespace Portfolio.Application.Resume;

public sealed record ResumeVolumeHighlightDto(
    string Organization,
    int MillionsOfDailyTransactions,
    IReadOnlyList<string> Statements);
