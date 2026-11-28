using Portfolio.Domain.Errors;

namespace Portfolio.Domain.Skills;

public static class SkillErrors
{
    public static readonly Error LanguageUsageUnavailable = new(
        "Skills.LanguageUsageUnavailable",
        "Language usage is temporarily unavailable. Please try again later.",
        ErrorCategory.Unavailable);
}
