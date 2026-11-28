using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Time.Testing;
using WireMock.Server;

namespace Portfolio.Api.IntegrationTests.Projects;

public sealed class GitHubStubbedWebApplicationFactory : WebApplicationFactory<Program>
{
    public const string StubGitHubUsername = "octocat";
    public const string StubGitHubAccessToken = "integration-test-token";
    public static readonly TimeSpan ConfiguredCacheDuration = TimeSpan.FromMinutes(10);

    public WireMockServer GitHubApiStub { get; } = WireMockServer.Start();

    public FakeTimeProvider FakeTimeProvider { get; } = new(new DateTimeOffset(2026, 11, 28, 9, 0, 0, TimeSpan.Zero));

    protected override void ConfigureWebHost(IWebHostBuilder webHostBuilder)
    {
        webHostBuilder.UseSetting("GitHub:Username", StubGitHubUsername);
        webHostBuilder.UseSetting("GitHub:AccessToken", StubGitHubAccessToken);
        webHostBuilder.UseSetting("GitHub:ApiBaseUrl", $"{GitHubApiStub.Url}/");
        webHostBuilder.UseSetting("GitHub:CacheDuration", ConfiguredCacheDuration.ToString());
        webHostBuilder.UseSetting("GitHub:Resilience:Retry:Delay", TimeSpan.Zero.ToString());

        webHostBuilder.ConfigureTestServices(services => services.AddSingleton<TimeProvider>(FakeTimeProvider));
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            GitHubApiStub.Stop();
            GitHubApiStub.Dispose();
        }

        base.Dispose(disposing);
    }
}
