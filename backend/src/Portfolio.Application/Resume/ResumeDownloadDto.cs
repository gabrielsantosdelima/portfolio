namespace Portfolio.Application.Resume;

public sealed record ResumeDownloadDto(Stream Content, string FileName, string ContentType);
