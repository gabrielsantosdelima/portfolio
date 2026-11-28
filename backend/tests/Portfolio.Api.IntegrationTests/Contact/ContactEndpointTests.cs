using System.Net;
using System.Net.Http.Json;
using System.Text;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Portfolio.Application.Common;
using Portfolio.Application.Contact;
using Portfolio.Domain.Contact;

namespace Portfolio.Api.IntegrationTests.Contact;

public sealed class ContactEndpointTests : IDisposable
{
    private const string ContactEndpointPath = "/api/contact";

    private readonly IEmailSender emailSender = Substitute.For<IEmailSender>();

    private readonly List<WebApplicationFactory<Program>> factories = [];

    public ContactEndpointTests() =>
        emailSender.SendToPortfolioOwnerAsync(Arg.Any<OutgoingEmail>(), Arg.Any<CancellationToken>())
            .Returns(Result<Unit>.Success(default));

    [Fact]
    public async Task PostContact_WithValidMessage_ReturnsAcceptedAndSendsEmail()
    {
        using var contactResponse = await PostMessageAsync(CreateFactory());

        contactResponse.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        await emailSender.Received(1).SendToPortfolioOwnerAsync(
            Arg.Is<OutgoingEmail>(outgoingEmail => outgoingEmail.ReplyToAddress == "ada@example.com"),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PostContact_WhenHoneypotIsFilled_ReturnsAcceptedLikeARealMessageButSendsNothing()
    {
        using var contactResponse = await PostMessageAsync(CreateFactory(), website: "https://spam.example");

        contactResponse.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        await emailSender.DidNotReceiveWithAnyArgs().SendToPortfolioOwnerAsync(default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task PostContact_WithInvalidMessage_ReturnsBadRequestProblemDetails()
    {
        using var contactResponse = await PostMessageAsync(CreateFactory(), email: "not-an-email");
        var problemDetails = await contactResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        contactResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
        problemDetails!.Extensions["errorCode"]!.ToString().ShouldBe("Contact.InvalidMessage");
        await emailSender.DidNotReceiveWithAnyArgs().SendToPortfolioOwnerAsync(default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task PostContact_WithMalformedJson_ReturnsBadRequest()
    {
        using var httpClient = CreateFactory().CreateClient();
        using var malformedBody = new StringContent("{not json", Encoding.UTF8, "application/json");

        using var contactResponse = await httpClient.PostAsync(ContactEndpointPath, malformedBody, TestContext.Current.CancellationToken);

        contactResponse.StatusCode.ShouldBe(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task PostContact_WithOversizedBody_IsRejected()
    {
        using var httpClient = CreateFactory().CreateClient();
        using var oversizedBody = new StringContent($$"""{ "message": "{{new string('x', 40_000)}}" }""", Encoding.UTF8, "application/json");

        using var contactResponse = await httpClient.PostAsync(ContactEndpointPath, oversizedBody, TestContext.Current.CancellationToken);

        contactResponse.StatusCode.ShouldBeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.RequestEntityTooLarge);
        await emailSender.DidNotReceiveWithAnyArgs().SendToPortfolioOwnerAsync(default!, TestContext.Current.CancellationToken);
    }

    [Fact]
    public async Task PostContact_WhenDeliveryFails_ReturnsServiceUnavailableProblemDetails()
    {
        emailSender.SendToPortfolioOwnerAsync(Arg.Any<OutgoingEmail>(), Arg.Any<CancellationToken>())
            .Returns(Result<Unit>.Failure(ContactErrors.DeliveryFailed));

        using var contactResponse = await PostMessageAsync(CreateFactory());
        var problemDetails = await contactResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        contactResponse.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        problemDetails!.Extensions["errorCode"]!.ToString().ShouldBe("Contact.DeliveryFailed");
    }

    [Fact]
    public async Task PostContact_WithoutSmtpConfiguration_ReturnsServiceUnavailableAndSendsNothing()
    {
        var unconfiguredFactory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(webHostBuilder => webHostBuilder.UseSetting("GitHub:Username", "octocat"));
        factories.Add(unconfiguredFactory);

        using var contactResponse = await PostMessageAsync(unconfiguredFactory);
        var problemDetails = await contactResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        contactResponse.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        problemDetails!.Extensions["errorCode"]!.ToString().ShouldBe("Contact.EmailNotConfigured");
    }

    [Fact]
    public async Task PostContact_BeyondTheRateLimit_ReturnsTooManyRequestsProblemDetailsWithRetryAfter()
    {
        var limitedFactory = CreateFactory(permitLimit: 2);

        using var firstResponse = await PostMessageAsync(limitedFactory);
        using var secondResponse = await PostMessageAsync(limitedFactory);
        using var limitedResponse = await PostMessageAsync(limitedFactory);
        var problemDetails = await limitedResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        firstResponse.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        secondResponse.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        limitedResponse.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
        limitedResponse.Headers.RetryAfter.ShouldNotBeNull();
        problemDetails!.Extensions["errorCode"]!.ToString().ShouldBe("Contact.RateLimited");
        await emailSender.Received(2).SendToPortfolioOwnerAsync(Arg.Any<OutgoingEmail>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task PostContact_RateLimitsHoneypotRequestsToo()
    {
        var limitedFactory = CreateFactory(permitLimit: 1);

        using var firstResponse = await PostMessageAsync(limitedFactory, website: "spam");
        using var limitedResponse = await PostMessageAsync(limitedFactory, website: "spam");

        firstResponse.StatusCode.ShouldBe(HttpStatusCode.Accepted);
        limitedResponse.StatusCode.ShouldBe(HttpStatusCode.TooManyRequests);
    }

    [Fact]
    public async Task OtherEndpoints_AreNotRateLimited()
    {
        var limitedFactory = CreateFactory(permitLimit: 1);
        using var httpClient = limitedFactory.CreateClient();

        for (var requestNumber = 0; requestNumber < 5; requestNumber++)
        {
            using var healthResponse = await httpClient.GetAsync("/health", TestContext.Current.CancellationToken);
            healthResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        }
    }

    public void Dispose() => factories.ForEach(factory => factory.Dispose());

    private WebApplicationFactory<Program> CreateFactory(int permitLimit = 100)
    {
        var factory = new WebApplicationFactory<Program>().WithWebHostBuilder(webHostBuilder =>
        {
            webHostBuilder.UseSetting("GitHub:Username", "octocat");
            webHostBuilder.UseSetting("ContactRateLimit:PermitLimit", permitLimit.ToString());
            webHostBuilder.ConfigureTestServices(services => services.AddSingleton(emailSender));
        });
        factories.Add(factory);

        return factory;
    }

    private static async Task<HttpResponseMessage> PostMessageAsync(
        WebApplicationFactory<Program> factory,
        string email = "ada@example.com",
        string? website = null)
    {
        using var httpClient = factory.CreateClient();

        return await httpClient.PostAsJsonAsync(
            ContactEndpointPath,
            new { name = "Ada Lovelace", email, message = "Hello, I would like to talk about a project.", website },
            TestContext.Current.CancellationToken);
    }
}
