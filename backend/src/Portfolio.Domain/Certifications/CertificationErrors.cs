using Portfolio.Domain.Errors;

namespace Portfolio.Domain.Certifications;

public static class CertificationErrors
{
    public static readonly Error CertificationDataUnavailable = new(
        "Certifications.DataUnavailable",
        "The certifications are temporarily unavailable. Please try again later.",
        ErrorCategory.Unavailable);
}
