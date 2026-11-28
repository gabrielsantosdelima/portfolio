using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Portfolio.Application.Contact;
using Portfolio.Domain.Contact;
using Portfolio.Infrastructure.Email;

namespace Portfolio.Infrastructure.UnitTests.Email;

public sealed class SmtpEmailTests
{
    private static readonly SmtpEmailOptionsValidator Validator = new();

    private static SmtpEmailOptions ConfiguredOptions() => new()
    {
        Host = "smtp.mail.invalid",
        Port = 587,
        Username = "user",
        Password = "placeholder",
        SenderAddress = "sender@mail.invalid",
        DestinationAddress = "owner@mail.invalid",
    };

    [Fact]
    public void Validate_WithoutHost_TreatsEmailAsDisabledAndValid()
    {
        Validator.Validate(null, new SmtpEmailOptions()).Succeeded.ShouldBeTrue();
        new SmtpEmailOptions().IsConfigured.ShouldBeFalse();
    }

    [Fact]
    public void Validate_WithCompleteOptions_Succeeds() =>
        Validator.Validate(null, ConfiguredOptions()).Succeeded.ShouldBeTrue();

    [Fact]
    public void Validate_WithHostButMissingAddresses_Fails()
    {
        var validationResult = Validator.Validate(null, new SmtpEmailOptions { Host = "smtp.mail.invalid" });

        validationResult.Failed.ShouldBeTrue();
        validationResult.Failures.ShouldContain(failure => failure.Contains("SenderAddress"));
        validationResult.Failures.ShouldContain(failure => failure.Contains("DestinationAddress"));
    }

    [Fact]
    public void Validate_WithUsernameButNoPassword_Fails()
    {
        var options = new SmtpEmailOptions
        {
            Host = "smtp.mail.invalid",
            SenderAddress = "sender@mail.invalid",
            DestinationAddress = "owner@mail.invalid",
            Username = "user",
        };

        Validator.Validate(null, options).Failed.ShouldBeTrue();
    }

    [Fact]
    public void Validate_WithPortOutOfRange_Fails()
    {
        var options = new SmtpEmailOptions
        {
            Host = "smtp.mail.invalid",
            Port = 0,
            SenderAddress = "sender@mail.invalid",
            DestinationAddress = "owner@mail.invalid",
        };

        Validator.Validate(null, options).Failed.ShouldBeTrue();
    }

    [Fact]
    public async Task UnconfiguredEmailSender_ReturnsNotConfiguredFailure()
    {
        var sendResult = await new UnconfiguredEmailSender().SendToPortfolioOwnerAsync(BuildEmail(), TestContext.Current.CancellationToken);

        sendResult.Error.ShouldBe(ContactErrors.EmailNotConfigured);
    }

    [Fact]
    public async Task SmtpEmailSender_WhenServerIsUnreachable_ReturnsDeliveryFailureInsteadOfThrowing()
    {
        var unreachableOptions = new SmtpEmailOptions
        {
            Host = "127.0.0.1",
            Port = 1,
            SenderAddress = "sender@mail.invalid",
            DestinationAddress = "owner@mail.invalid",
        };
        var sender = new SmtpEmailSender(Options.Create(unreachableOptions), NullLogger<SmtpEmailSender>.Instance);

        var sendResult = await sender.SendToPortfolioOwnerAsync(BuildEmail(), TestContext.Current.CancellationToken);

        sendResult.Error.ShouldBe(ContactErrors.DeliveryFailed);
    }

    private static OutgoingEmail BuildEmail() => new("Ada", "ada@example.com", "Subject", "Body");
}
