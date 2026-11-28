using Portfolio.Application.Common;

namespace Portfolio.Application.Contact;

public interface IEmailSender
{
    Task<Result<Unit>> SendToPortfolioOwnerAsync(OutgoingEmail outgoingEmail, CancellationToken cancellationToken);
}
