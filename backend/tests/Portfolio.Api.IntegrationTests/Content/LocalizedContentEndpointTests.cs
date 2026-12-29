using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Api.IntegrationTests.Content;

public sealed class LocalizedContentEndpointTests : IAsyncDisposable
{
    private readonly string dataDirectoryPath = Path.Combine(Path.GetTempPath(), $"localized-endpoint-tests-{Guid.NewGuid():N}");

    private readonly WebApplicationFactory<Program> webApplicationFactory;

    public LocalizedContentEndpointTests()
    {
        Directory.CreateDirectory(dataDirectoryPath);
        webApplicationFactory = new WebApplicationFactory<Program>().WithWebHostBuilder(webHostBuilder =>
        {
            webHostBuilder.UseSetting("GitHub:Username", "octocat");
            webHostBuilder.UseSetting("About:FilePath", Path.Combine(dataDirectoryPath, "about.json"));
            webHostBuilder.UseSetting("Experience:FilePath", Path.Combine(dataDirectoryPath, "experience.json"));
            webHostBuilder.UseSetting("Certifications:FilePath", Path.Combine(dataDirectoryPath, "certifications.json"));
        });
    }

    [Fact]
    public async Task GetAbout_WithPortugueseLanguage_ReturnsThePortugueseFileContent()
    {
        await File.WriteAllTextAsync(Path.Combine(dataDirectoryPath, "about.json"), AboutJson("Developer"), TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Path.Combine(dataDirectoryPath, "about.pt.json"), AboutJson("Desenvolvedor"), TestContext.Current.CancellationToken);

        var headline = await ReadHeadlineAsync("/api/about?lang=pt");

        headline.ShouldBe("Desenvolvedor");
    }

    [Fact]
    public async Task GetAbout_WithoutLanguage_ReturnsTheEnglishFileContent()
    {
        await File.WriteAllTextAsync(Path.Combine(dataDirectoryPath, "about.json"), AboutJson("Developer"), TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Path.Combine(dataDirectoryPath, "about.pt.json"), AboutJson("Desenvolvedor"), TestContext.Current.CancellationToken);

        var headline = await ReadHeadlineAsync("/api/about");

        headline.ShouldBe("Developer");
    }

    [Fact]
    public async Task GetAbout_WithPortugueseLanguageAndNoPortugueseFile_FallsBackToEnglish()
    {
        await File.WriteAllTextAsync(Path.Combine(dataDirectoryPath, "about.json"), AboutJson("Developer"), TestContext.Current.CancellationToken);

        var headline = await ReadHeadlineAsync("/api/about?lang=pt");

        headline.ShouldBe("Developer");
    }

    [Fact]
    public async Task GetExperience_WithPortugueseLanguage_ReturnsThePortugueseFileContent()
    {
        await File.WriteAllTextAsync(Path.Combine(dataDirectoryPath, "experience.json"), ExperienceJson("Engineer"), TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Path.Combine(dataDirectoryPath, "experience.pt.json"), ExperienceJson("Engenheiro"), TestContext.Current.CancellationToken);
        using var httpClient = webApplicationFactory.CreateClient();

        var entries = await httpClient.GetFromJsonAsync<JsonElement>("/api/experience?lang=pt", TestContext.Current.CancellationToken);

        entries[0].GetProperty("title").GetString().ShouldBe("Engenheiro");
    }

    [Fact]
    public async Task GetCertifications_WithPortugueseLanguage_ReturnsThePortugueseFileContent()
    {
        await File.WriteAllTextAsync(Path.Combine(dataDirectoryPath, "certifications.json"), CertificationsJson("Cloud Practitioner"), TestContext.Current.CancellationToken);
        await File.WriteAllTextAsync(Path.Combine(dataDirectoryPath, "certifications.pt.json"), CertificationsJson("Praticante de Nuvem"), TestContext.Current.CancellationToken);
        using var httpClient = webApplicationFactory.CreateClient();

        var certifications = await httpClient.GetFromJsonAsync<JsonElement>("/api/certifications?lang=pt", TestContext.Current.CancellationToken);

        certifications[0].GetProperty("name").GetString().ShouldBe("Praticante de Nuvem");
    }

    [Fact]
    public async Task GetAbout_WithShippedPortugueseFile_ReturnsPortugueseHeadline()
    {
        using var shippedDataFactory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(webHostBuilder => webHostBuilder.UseSetting("GitHub:Username", "octocat"));
        using var httpClient = shippedDataFactory.CreateClient();

        var aboutProfile = await httpClient.GetFromJsonAsync<JsonElement>("/api/about?lang=pt", TestContext.Current.CancellationToken);

        aboutProfile.GetProperty("headline").GetString().ShouldBe("Engenheiro de Software Sênior");
    }

    public async ValueTask DisposeAsync()
    {
        await webApplicationFactory.DisposeAsync();
        Directory.Delete(dataDirectoryPath, recursive: true);
    }

    private async Task<string?> ReadHeadlineAsync(string requestPath)
    {
        using var httpClient = webApplicationFactory.CreateClient();
        var aboutProfile = await httpClient.GetFromJsonAsync<JsonElement>(requestPath, TestContext.Current.CancellationToken);

        return aboutProfile.GetProperty("headline").GetString();
    }

    private static string AboutJson(string headline) => $$"""
        { "version": 1, "name": "Gabriel Lima", "headline": "{{headline}}", "bioParagraphs": ["Bio"], "photoPath": "/images/me.jpg", "photoAltText": "Photo" }
        """;

    private static string ExperienceJson(string title) => $$"""
        { "version": 1, "entries": [ { "kind": "work", "title": "{{title}}", "organization": "Acme", "startDate": "2022-05-01" } ] }
        """;

    private static string CertificationsJson(string name) => $$"""
        { "version": 1, "certifications": [ { "name": "{{name}}", "issuer": "Issuer", "issuedOn": "2024-06-01", "verificationUrl": "https://example.com/verify" } ] }
        """;
}
