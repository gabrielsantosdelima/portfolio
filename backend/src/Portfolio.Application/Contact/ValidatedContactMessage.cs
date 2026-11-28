using System.Net.Mail;

namespace Portfolio.Application.Contact;

public sealed record ValidatedContactMessage(string Name, string Email, string Message)
{
    public const int MaximumNameLength = 100;
    public const int MaximumEmailLength = 254;
    public const int MinimumMessageLength = 10;
    public const int MaximumMessageLength = 4000;

    public static ValidatedContactMessage? TryCreate(ContactMessageRequest request)
    {
        var name = request.Name?.Trim() ?? string.Empty;
        var email = request.Email?.Trim() ?? string.Empty;
        var message = request.Message?.Trim() ?? string.Empty;

        var isValid = IsValidSingleLineText(name, MaximumNameLength)
            && IsValidEmailAddress(email)
            && message.Length is >= MinimumMessageLength and <= MaximumMessageLength;

        return isValid ? new ValidatedContactMessage(name, email, message) : null;
    }

    private static bool IsValidSingleLineText(string text, int maximumLength) =>
        text.Length is > 0 && text.Length <= maximumLength && !text.Any(char.IsControl);

    private static bool IsValidEmailAddress(string email) =>
        email.Length <= MaximumEmailLength
        && !email.Any(character => char.IsControl(character) || char.IsWhiteSpace(character))
        && MailAddress.TryCreate(email, out var parsedAddress)
        && parsedAddress.Address == email
        && parsedAddress.Host.Contains('.', StringComparison.Ordinal);
}
