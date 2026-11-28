using Portfolio.Domain.Errors;

namespace Portfolio.Domain.Projects;

public static class ProjectErrors
{
    public static readonly Error ProjectsSourceUnavailable = new(
        "Projects.SourceUnavailable",
        "The projects source is temporarily unavailable. Please try again later.",
        ErrorCategory.Unavailable);
}
