using Portfolio.Application.Common;
using Portfolio.Domain.Contact;

namespace Portfolio.Application.Contact;

public sealed class SendContactMessageUseCase(IEmailSender emailSender)
{
    public async Task<Result<Unit>> ExecuteAsync(ContactMessageRequest request, CancellationToken cancellationToken)
    {
        if (IsHoneypotFilled(request))
        {
            return Result<Unit>.Success(default);
        }

        var validatedMessage = ValidatedContactMessage.TryCreate(request);
        if (validatedMessage is null)
        {
            return Result<Unit>.Failure(ContactErrors.InvalidMessage);
        }

        return await emailSender.SendToPortfolioOwnerAsync(BuildOutgoingEmail(validatedMessage), cancellationToken);
    }

    private static bool IsHoneypotFilled(ContactMessageRequest request) => !string.IsNullOrWhiteSpace(request.Website);

    private static OutgoingEmail BuildOutgoingEmail(ValidatedContactMessage validatedMessage) => new(
        validatedMessage.Name,
        validatedMessage.Email,
        $"Portfolio contact from {validatedMessage.Name}",
        $"From: {validatedMessage.Name} <{validatedMessage.Email}>{Environment.NewLine}{Environment.NewLine}{validatedMessage.Message}");
}
