using Portfolio.Domain.Errors;

namespace Portfolio.Domain.About;

public static class AboutErrors
{
    public static readonly Error AboutDataUnavailable = new(
        "About.DataUnavailable",
        "The about section is temporarily unavailable. Please try again later.",
        ErrorCategory.Unavailable);
}
