using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Portfolio.Api.IntegrationTests.Experience;

public sealed class ExperienceEndpointTests : IAsyncDisposable
{
    private const string ExperienceEndpointPath = "/api/experience";

    private readonly string dataDirectoryPath = Path.Combine(Path.GetTempPath(), $"experience-endpoint-tests-{Guid.NewGuid():N}");

    private readonly WebApplicationFactory<Program> webApplicationFactory;

    public ExperienceEndpointTests()
    {
        Directory.CreateDirectory(dataDirectoryPath);
        webApplicationFactory = new WebApplicationFactory<Program>().WithWebHostBuilder(webHostBuilder =>
        {
            webHostBuilder.UseSetting("GitHub:Username", "octocat");
            webHostBuilder.UseSetting("Experience:FilePath", ExperienceFilePath);
        });
    }

    [Fact]
    public async Task GetExperience_ReturnsEntriesCurrentFirstInCamelCase()
    {
        await File.WriteAllTextAsync(ExperienceFilePath, """
            {
              "version": 1,
              "entries": [
                { "kind": "education", "title": "BSc", "organization": "Uni", "startDate": "2017-02-01", "endDate": "2020-12-01" },
                { "kind": "work", "title": "Engineer", "organization": "Acme", "location": "Lisbon", "startDate": "2022-05-01",
                  "summary": "Built things", "highlights": ["Shipped it"] }
              ]
            }
            """, TestContext.Current.CancellationToken);

        using var experienceResponse = await RequestExperienceAsync();
        var entries = (await experienceResponse.Content.ReadFromJsonAsync<JsonElement>(TestContext.Current.CancellationToken))
            .EnumerateArray().ToArray();

        experienceResponse.StatusCode.ShouldBe(HttpStatusCode.OK);
        entries.Select(entry => entry.GetProperty("title").GetString()).ShouldBe(["Engineer", "BSc"]);
        var currentEntry = entries[0];
        currentEntry.GetProperty("kind").GetString().ShouldBe("work");
        currentEntry.GetProperty("organization").GetString().ShouldBe("Acme");
        currentEntry.GetProperty("location").GetString().ShouldBe("Lisbon");
        currentEntry.GetProperty("startDate").GetString().ShouldBe("2022-05-01");
        currentEntry.GetProperty("endDate").ValueKind.ShouldBe(JsonValueKind.Null);
        currentEntry.GetProperty("isCurrent").GetBoolean().ShouldBeTrue();
        currentEntry.GetProperty("highlights").EnumerateArray().Select(item => item.GetString()).ShouldBe(["Shipped it"]);
    }

    [Fact]
    public async Task GetExperience_WithShippedDataFile_ReturnsWorkAndEducationEntries()
    {
        using var shippedDataFactory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(webHostBuilder => webHostBuilder.UseSetting("GitHub:Username", "octocat"));
        using var httpClient = shippedDataFactory.CreateClient();

        var entries = (await httpClient.GetFromJsonAsync<JsonElement>(ExperienceEndpointPath, TestContext.Current.CancellationToken))
            .EnumerateArray().ToArray();

        entries.Select(entry => entry.GetProperty("kind").GetString()).Distinct().ShouldBe(["work", "education"], ignoreOrder: true);
    }

    [Fact]
    public async Task GetExperience_WithShippedDataFiles_ReturnsTheSameTimelineInBothLanguagesWithoutContactDetails()
    {
        using var shippedDataFactory = new WebApplicationFactory<Program>()
            .WithWebHostBuilder(webHostBuilder => webHostBuilder.UseSetting("GitHub:Username", "octocat"));
        using var httpClient = shippedDataFactory.CreateClient();

        var englishJson = await httpClient.GetStringAsync(ExperienceEndpointPath, TestContext.Current.CancellationToken);
        var portugueseJson = await httpClient.GetStringAsync($"{ExperienceEndpointPath}?lang=pt", TestContext.Current.CancellationToken);

        var englishEntries = JsonDocument.Parse(englishJson).RootElement.EnumerateArray().ToArray();
        var portugueseEntries = JsonDocument.Parse(portugueseJson).RootElement.EnumerateArray().ToArray();
        englishEntries.Length.ShouldBe(6);
        portugueseEntries.Length.ShouldBe(englishEntries.Length);
        foreach (var (englishEntry, portugueseEntry) in englishEntries.Zip(portugueseEntries))
        {
            portugueseEntry.GetProperty("organization").GetString().ShouldBe(englishEntry.GetProperty("organization").GetString());
            portugueseEntry.GetProperty("startDate").GetString().ShouldBe(englishEntry.GetProperty("startDate").GetString());
            portugueseEntry.GetProperty("title").GetString().ShouldNotBe(englishEntry.GetProperty("title").GetString());
        }
        foreach (var shippedJson in new[] { englishJson, portugueseJson })
        {
            shippedJson.ShouldNotContain("@");
            shippedJson.ShouldNotContain("Placeholder");
            shippedJson.ShouldNotContain("provisório");
        }
    }

    [Fact]
    public async Task GetExperience_WhenDataFileIsMissing_ReturnsServiceUnavailableProblemDetails()
    {
        using var experienceResponse = await RequestExperienceAsync();
        var problemDetails = await experienceResponse.Content.ReadFromJsonAsync<ProblemDetails>(TestContext.Current.CancellationToken);

        experienceResponse.StatusCode.ShouldBe(HttpStatusCode.ServiceUnavailable);
        problemDetails!.Extensions["errorCode"]!.ToString().ShouldBe("Experience.DataUnavailable");
    }

    public async ValueTask DisposeAsync()
    {
        await webApplicationFactory.DisposeAsync();
        Directory.Delete(dataDirectoryPath, recursive: true);
    }

    private string ExperienceFilePath => Path.Combine(dataDirectoryPath, "experience.json");

    private async Task<HttpResponseMessage> RequestExperienceAsync()
    {
        using var httpClient = webApplicationFactory.CreateClient();

        return await httpClient.GetAsync(ExperienceEndpointPath, TestContext.Current.CancellationToken);
    }
}
