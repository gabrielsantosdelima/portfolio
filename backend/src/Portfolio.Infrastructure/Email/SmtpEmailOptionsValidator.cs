using System.Net.Mail;
using Microsoft.Extensions.Options;

namespace Portfolio.Infrastructure.Email;

public sealed class SmtpEmailOptionsValidator : IValidateOptions<SmtpEmailOptions>
{
    public ValidateOptionsResult Validate(string? name, SmtpEmailOptions options)
    {
        if (!options.IsConfigured)
        {
            return ValidateOptionsResult.Success;
        }

        var failures = new List<string>();

        if (options.Port is < 1 or > 65535)
        {
            failures.Add($"{SmtpEmailOptions.ConfigurationSectionName}:Port must be between 1 and 65535.");
        }

        if (!IsEmailAddress(options.SenderAddress))
        {
            failures.Add($"{SmtpEmailOptions.ConfigurationSectionName}:SenderAddress must be a valid email address when Host is set.");
        }

        if (!IsEmailAddress(options.DestinationAddress))
        {
            failures.Add($"{SmtpEmailOptions.ConfigurationSectionName}:DestinationAddress must be a valid email address when Host is set.");
        }

        if (string.IsNullOrWhiteSpace(options.Username) != string.IsNullOrWhiteSpace(options.Password))
        {
            failures.Add($"{SmtpEmailOptions.ConfigurationSectionName}:Username and Password must be set together.");
        }

        return failures.Count == 0 ? ValidateOptionsResult.Success : ValidateOptionsResult.Fail(failures);
    }

    private static bool IsEmailAddress(string candidate) =>
        MailAddress.TryCreate(candidate, out var parsedAddress) && parsedAddress.Address == candidate;
}
