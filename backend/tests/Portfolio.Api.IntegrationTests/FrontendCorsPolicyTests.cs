using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Api.IntegrationTests;

public sealed class FrontendCorsPolicyTests(WebApplicationFactory<Program> webApplicationFactory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    private const string AllowedFrontendOrigin = "http://localhost:4200";
    private const string UnknownOrigin = "https://malicious-site.example";

    [Fact]
    public async Task PreflightRequest_FromAllowedFrontendOrigin_ReturnsAllowOriginHeader()
    {
        using var preflightResponse = await SendPreflightRequestFromOriginAsync(AllowedFrontendOrigin);

        preflightResponse.Headers.TryGetValues("Access-Control-Allow-Origin", out var allowedOrigins).ShouldBeTrue();
        allowedOrigins.ShouldBe([AllowedFrontendOrigin]);
    }

    [Fact]
    public async Task PreflightRequest_FromUnknownOrigin_DoesNotReturnAllowOriginHeader()
    {
        using var preflightResponse = await SendPreflightRequestFromOriginAsync(UnknownOrigin);

        preflightResponse.Headers.Contains("Access-Control-Allow-Origin").ShouldBeFalse();
    }

    private async Task<HttpResponseMessage> SendPreflightRequestFromOriginAsync(string requestOrigin)
    {
        using var httpClient = webApplicationFactory.CreateClient();
        using var preflightRequest = new HttpRequestMessage(HttpMethod.Options, "/health");
        preflightRequest.Headers.Add("Origin", requestOrigin);
        preflightRequest.Headers.Add("Access-Control-Request-Method", HttpMethod.Get.Method);

        return await httpClient.SendAsync(preflightRequest, TestContext.Current.CancellationToken);
    }
}
