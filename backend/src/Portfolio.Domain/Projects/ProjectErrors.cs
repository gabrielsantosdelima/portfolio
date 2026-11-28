using Portfolio.Domain.Errors;

namespace Portfolio.Domain.Projects;

public static class ProjectErrors
{
    public static readonly Error ProjectsSourceUnavailable = new(
        "Projects.SourceUnavailable",
        "The projects source is temporarily unavailable. Please try again later.",
        ErrorCategory.Unavailable);

    public static readonly Error ProjectNotFound = new(
        "Projects.NotFound",
        "No portfolio project exists with that name.",
        ErrorCategory.NotFound);

    public static readonly Error ReadmeNotFound = new(
        "Projects.ReadmeNotFound",
        "This project has no README to show.",
        ErrorCategory.NotFound);
}
