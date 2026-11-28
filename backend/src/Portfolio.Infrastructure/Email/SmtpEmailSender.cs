using System.Net.Sockets;
using MailKit;
using MailKit.Net.Smtp;
using MailKit.Security;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MimeKit;
using Portfolio.Application.Common;
using Portfolio.Application.Contact;
using Portfolio.Domain.Contact;

namespace Portfolio.Infrastructure.Email;

public sealed partial class SmtpEmailSender(
    IOptions<SmtpEmailOptions> smtpEmailOptions,
    ILogger<SmtpEmailSender> logger) : IEmailSender
{
    private const int ImplicitTlsPort = 465;

    public async Task<Result<Unit>> SendToPortfolioOwnerAsync(OutgoingEmail outgoingEmail, CancellationToken cancellationToken)
    {
        var options = smtpEmailOptions.Value;
        var mimeMessage = BuildMimeMessage(options, outgoingEmail);

        try
        {
            using var smtpClient = new SmtpClient();
            await smtpClient.ConnectAsync(options.Host, options.Port, ResolveSecureSocketOptions(options.Port), cancellationToken);

            if (!string.IsNullOrWhiteSpace(options.Username))
            {
                await smtpClient.AuthenticateAsync(options.Username, options.Password, cancellationToken);
            }

            await smtpClient.SendAsync(mimeMessage, cancellationToken);
            await smtpClient.DisconnectAsync(quit: true, cancellationToken);

            return Result<Unit>.Success(default);
        }
        catch (Exception exception) when (exception is ProtocolException or ServiceNotConnectedException or ServiceNotAuthenticatedException or AuthenticationException or CommandException or SocketException or IOException)
        {
            LogDeliveryFailed(logger, exception);

            return Result<Unit>.Failure(ContactErrors.DeliveryFailed);
        }
    }

    private static SecureSocketOptions ResolveSecureSocketOptions(int port) =>
        port == ImplicitTlsPort ? SecureSocketOptions.SslOnConnect : SecureSocketOptions.StartTls;

    private static MimeMessage BuildMimeMessage(SmtpEmailOptions options, OutgoingEmail outgoingEmail)
    {
        var mimeMessage = new MimeMessage();
        mimeMessage.From.Add(new MailboxAddress(options.SenderDisplayName, options.SenderAddress));
        mimeMessage.To.Add(MailboxAddress.Parse(options.DestinationAddress));
        mimeMessage.ReplyTo.Add(new MailboxAddress(outgoingEmail.ReplyToName, outgoingEmail.ReplyToAddress));
        mimeMessage.Subject = outgoingEmail.Subject;
        mimeMessage.Body = new TextPart("plain") { Text = outgoingEmail.TextBody };

        return mimeMessage;
    }

    [LoggerMessage(Level = LogLevel.Error, Message = "The contact message could not be delivered through SMTP")]
    private static partial void LogDeliveryFailed(ILogger logger, Exception exception);
}
