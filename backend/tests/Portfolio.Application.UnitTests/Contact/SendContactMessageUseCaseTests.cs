using Portfolio.Application.Common;
using Portfolio.Application.Contact;
using Portfolio.Domain.Contact;

namespace Portfolio.Application.UnitTests.Contact;

public sealed class SendContactMessageUseCaseTests
{
    private readonly IEmailSender emailSender = Substitute.For<IEmailSender>();

    public SendContactMessageUseCaseTests() =>
        emailSender.SendToPortfolioOwnerAsync(Arg.Any<OutgoingEmail>(), Arg.Any<CancellationToken>())
            .Returns(Result<Unit>.Success(default));

    [Fact]
    public async Task ExecuteAsync_WithValidMessage_SendsTrimmedEmailWithReplyToVisitor()
    {
        var sendResult = await ExecuteAsync(new ContactMessageRequest("  Ada Lovelace ", " ada@example.com ", "  Hello, I would like to talk.  ", null));

        sendResult.IsSuccess.ShouldBeTrue();
        await emailSender.Received(1).SendToPortfolioOwnerAsync(
            Arg.Is<OutgoingEmail>(outgoingEmail =>
                outgoingEmail.ReplyToName == "Ada Lovelace"
                && outgoingEmail.ReplyToAddress == "ada@example.com"
                && outgoingEmail.Subject == "Portfolio contact from Ada Lovelace"
                && outgoingEmail.TextBody.Contains("Hello, I would like to talk.")),
            Arg.Any<CancellationToken>());
    }

    [Theory]
    [InlineData("bot-site.example")]
    [InlineData("  x ")]
    public async Task ExecuteAsync_WhenHoneypotIsFilled_SilentlySucceedsWithoutSending(string honeypotValue)
    {
        var sendResult = await ExecuteAsync(new ContactMessageRequest("Bot", "bot@example.com", "Buy cheap things now please", honeypotValue));

        sendResult.IsSuccess.ShouldBeTrue();
        await emailSender.DidNotReceiveWithAnyArgs().SendToPortfolioOwnerAsync(default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task ExecuteAsync_WhenHoneypotIsBlank_ProcessesMessageNormally()
    {
        var sendResult = await ExecuteAsync(new ContactMessageRequest("Ada", "ada@example.com", "A genuine message here.", "   "));

        sendResult.IsSuccess.ShouldBeTrue();
        await emailSender.ReceivedWithAnyArgs(1).SendToPortfolioOwnerAsync(default!, TestContext.Current.CancellationToken);
    }

    [Theory]
    [InlineData(null, "ada@example.com", "A genuine message here.")]
    [InlineData("", "ada@example.com", "A genuine message here.")]
    [InlineData("Ada", null, "A genuine message here.")]
    [InlineData("Ada", "not-an-email", "A genuine message here.")]
    [InlineData("Ada", "ada@localhost", "A genuine message here.")]
    [InlineData("Ada", "Ada Lovelace <ada@example.com>", "A genuine message here.")]
    [InlineData("Ada", "ada@example.com", null)]
    [InlineData("Ada", "ada@example.com", "short")]
    [InlineData("Ada\r\nBcc: victim@example.com", "ada@example.com", "A genuine message here.")]
    [InlineData("Ada", "ada@example.com\r\nBcc: victim@example.com", "A genuine message here.")]
    public async Task ExecuteAsync_WithInvalidFields_FailsWithValidationErrorWithoutSending(string? name, string? email, string? message)
    {
        var sendResult = await ExecuteAsync(new ContactMessageRequest(name, email, message, null));

        sendResult.IsFailure.ShouldBeTrue();
        sendResult.Error.ShouldBe(ContactErrors.InvalidMessage);
        await emailSender.DidNotReceiveWithAnyArgs().SendToPortfolioOwnerAsync(default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task ExecuteAsync_WithOverlongFields_FailsWithValidationError()
    {
        var overlongName = new string('a', ValidatedContactMessage.MaximumNameLength + 1);
        var overlongMessage = new string('m', ValidatedContactMessage.MaximumMessageLength + 1);

        (await ExecuteAsync(new ContactMessageRequest(overlongName, "ada@example.com", "A genuine message here.", null))).IsFailure.ShouldBeTrue();
        (await ExecuteAsync(new ContactMessageRequest("Ada", "ada@example.com", overlongMessage, null))).IsFailure.ShouldBeTrue();
    }

    [Fact]
    public async Task ExecuteAsync_WhenSenderFails_ReturnsTheSenderFailure()
    {
        emailSender.SendToPortfolioOwnerAsync(Arg.Any<OutgoingEmail>(), Arg.Any<CancellationToken>())
            .Returns(Result<Unit>.Failure(ContactErrors.DeliveryFailed));

        var sendResult = await ExecuteAsync(new ContactMessageRequest("Ada", "ada@example.com", "A genuine message here.", null));

        sendResult.Error.ShouldBe(ContactErrors.DeliveryFailed);
    }

    private Task<Result<Unit>> ExecuteAsync(ContactMessageRequest request) =>
        new SendContactMessageUseCase(emailSender).ExecuteAsync(request, TestContext.Current.CancellationToken);
}
