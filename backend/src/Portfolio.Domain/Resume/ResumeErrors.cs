using Portfolio.Domain.Errors;

namespace Portfolio.Domain.Resume;

public static class ResumeErrors
{
    public static readonly Error ResumeNotFound = new(
        "Resume.NotFound",
        "The resume is not available for download right now. Please try again later.",
        ErrorCategory.NotFound);
}
