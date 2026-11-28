using Portfolio.Application.Common;
using Portfolio.Application.Contact;
using Portfolio.Domain.Contact;

namespace Portfolio.Infrastructure.Email;

public sealed class UnconfiguredEmailSender : IEmailSender
{
    public Task<Result<Unit>> SendToPortfolioOwnerAsync(OutgoingEmail outgoingEmail, CancellationToken cancellationToken) =>
        Task.FromResult(Result<Unit>.Failure(ContactErrors.EmailNotConfigured));
}
