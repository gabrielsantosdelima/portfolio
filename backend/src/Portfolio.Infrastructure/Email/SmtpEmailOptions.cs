namespace Portfolio.Infrastructure.Email;

public sealed class SmtpEmailOptions
{
    public const string ConfigurationSectionName = "Contact:Smtp";

    public string Host { get; init; } = string.Empty;

    public int Port { get; init; } = 587;

    public string Username { get; init; } = string.Empty;

    public string Password { get; init; } = string.Empty;

    public string SenderAddress { get; init; } = string.Empty;

    public string SenderDisplayName { get; init; } = "Portfolio contact form";

    public string DestinationAddress { get; init; } = string.Empty;

    public bool IsConfigured => !string.IsNullOrWhiteSpace(Host);
}
