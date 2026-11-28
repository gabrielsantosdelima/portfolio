using Portfolio.Domain.Errors;

namespace Portfolio.Domain.Contact;

public static class ContactErrors
{
    public static readonly Error InvalidMessage = new(
        "Contact.InvalidMessage",
        "The message could not be accepted. Check the name, email and message and try again.",
        ErrorCategory.Validation);

    public static readonly Error EmailNotConfigured = new(
        "Contact.EmailNotConfigured",
        "Sending messages is not available right now. Please try again later.",
        ErrorCategory.Unavailable);

    public static readonly Error DeliveryFailed = new(
        "Contact.DeliveryFailed",
        "The message could not be delivered right now. Please try again in a moment.",
        ErrorCategory.Unavailable);
}
