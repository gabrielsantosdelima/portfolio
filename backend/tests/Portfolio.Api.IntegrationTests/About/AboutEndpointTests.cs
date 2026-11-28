using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Api.IntegrationTests.About;

public sealed class AboutEndpointTests : IAsyncDisposable
{
    private const string AboutEndpointPath = "/api/about";

    private readonly string dataDirectoryPath = Path.Combine(Path.GetTempPath(), $"about-endpoint-tests-{Guid.NewGuid():N}");

    private readonly WebApplicationFactory<Program> webApplicationFactory;

    public AboutEndpointTests()
    {
        Directory.CreateDirectory(dataDirectoryPath);
        webApplicationFactory = new WebApplicationFactory<Program>().WithWebHostBuilder(webHostBuilder =>
        {
            webHostBuilder.UseSetting("GitHub:Username", "octocat");
            webHostBuilder.UseSetting("About:FilePath", AboutFilePath);
        });
    }

    [Fact]
    public async Task GetAbout_ReturnsProfileInCamelCase()
    {
        await File.WriteAllTextAsync(AboutFilePath, """
            {
              "version": 1,
              "name": "Gabriel Lima",
              "headline": "Developer",
              "location": "Lisbon",
              "bioParagraphs": ["One", "Two"],
              "photoPath": "/images/me.jpg",
              "photoAltText": "Gabriel smiling"
            }
            """, TestContext.Current.CancellationToken);

        using var aboutResponse = await RequestAboutAsync();
        var profile = await aboutResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken);

        aboutResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        profile.GetProperty("name").GetString().ShouldBe("Gabriel Lima");
        profile.GetProperty("headline").GetString().ShouldBe("Developer");
        profile.GetProperty("location").GetString().ShouldBe("Lisbon");
        profile.GetProperty("bioParagraphs").EnumerateArray().Select(paragraph => paragraph.GetString()).ShouldBe(["One", "Two"]);
        profile.GetProperty("photoPath").GetString().ShouldBe("/images/me.jpg");
        profile.GetProperty("photoAltText").GetString().ShouldBe("Gabriel smiling");
    }

    [Fact]
    public async Task GetAbout_WithShippedDataFile_ReturnsProfileWithPhotoAltText()
    {
        using var shippedDataFactory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(webHostBuilder => webHostBuilder.UseSetting("GitHub:Username", "octocat"));
        using var httpClient = shippedDataFactory.CreateClient();

        var profile = await httpClient.GetFromJsonAsync<JsonElement>(AboutEndpointPath, TestContext.Current.CancellationToken);

        profile.GetProperty("name").GetString().ShouldBe("Gabriel Lima");
        profile.GetProperty("photoAltText").GetString().ShouldNotBeNullOrWhiteSpace();
    }

    [Fact]
    public async Task GetAbout_WhenDataFileIsMissing_ReturnsServiceUnavailableProblemDetails()
    {
        using var aboutResponse = await RequestAboutAsync();
        var problemDetails = await aboutResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        aboutResponse.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        problemDetails!.Extensions["errorCode"]!.ToString().ShouldBe("About.DataUnavailable");
    }

    public async ValueTask DisposeAsync()
    {
        await webApplicationFactory.DisposeAsync();
        Directory.Delete(dataDirectoryPath, recursive: true);
    }

    private string AboutFilePath => Path.Combine(dataDirectoryPath, "about.json");

    private async Task<HttpResponseMessage> RequestAboutAsync()
    {
        using var httpClient = webApplicationFactory.CreateClient();

        return await httpClient.GetAsync(AboutEndpointPath, TestContext.Current.CancellationToken);
    }
}
