using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Api.IntegrationTests;

public sealed class HealthEndpointTests(WebApplicationFactory<Program> webApplicationFactory)
    : IClassFixture<WebApplicationFactory<Program>>
{
    [Fact]
    public async Task GetHealth_WhenApplicationIsRunning_ReturnsOkWithHealthyStatus()
    {
        using var httpClient = webApplicationFactory.CreateClient();

        using var healthResponse = await httpClient.GetAsync("/health", TestContext.Current.CancellationToken);
        var healthResponseBody = await healthResponse.Content.ReadAsStringAsync(TestContext.Current.CancellationToken);

        healthResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        healthResponseBody.ShouldBe("Healthy");
    }
}
