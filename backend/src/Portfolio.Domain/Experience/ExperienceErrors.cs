using Portfolio.Domain.Errors;

namespace Portfolio.Domain.Experience;

public static class ExperienceErrors
{
    public static readonly Error ExperienceDataUnavailable = new(
        "Experience.DataUnavailable",
        "The experience timeline is temporarily unavailable. Please try again later.",
        ErrorCategory.Unavailable);
}
