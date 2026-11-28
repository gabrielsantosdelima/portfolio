using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using WireMock.Server;

namespace Portfolio.Api.IntegrationTests.Articles;

public sealed class DevToStubbedWebApplicationFactory : WebApplicationFactory<Program>
{
    public const string StubDevToUsername = "octocat";
    public static readonly TimeSpan ConfiguredCacheDuration = TimeSpan.FromMinutes(30);

    public WireMockServer DevToFeedStub { get; } = WireMockServer.Start();

    public FakeTimeProvider FakeTimeProvider { get; } = new(new DateTimeOffset(2026, 11, 28, 9, 0, 0, TimeSpan.Zero));

    protected override void ConfigureWebHost(IWebHostBuilder webHostBuilder)
    {
        webHostBuilder.UseSetting("GitHub:Username", "octocat");
        webHostBuilder.UseSetting("DevTo:Username", StubDevToUsername);
        webHostBuilder.UseSetting("DevTo:FeedBaseUrl", $"{DevToFeedStub.Url}/feed/");
        webHostBuilder.UseSetting("DevTo:CacheDuration", ConfiguredCacheDuration.ToString());
        webHostBuilder.UseSetting("DevTo:MaximumArticles", "2");
        webHostBuilder.UseSetting("DevTo:Resilience:Retry:Delay", TimeSpan.Zero.ToString());

        webHostBuilder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(FakeTimeProvider));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            DevToFeedStub.Stop();
            DevToFeedStub.Dispose();
        }

        base.Dispose(disposing);
    }
}
