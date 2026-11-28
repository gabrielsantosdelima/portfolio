using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Portfolio.Domain.Experience;
using Portfolio.Infrastructure.Experience;

namespace Portfolio.Infrastructure.UnitTests.Experience;

public sealed class JsonFileExperienceCatalogTests : IDisposable
{
    private readonly string contentRootPath = Path.Combine(Path.GetTempPath(), $"experience-catalog-tests-{Guid.NewGuid():N}");

    public JsonFileExperienceCatalogTests() => Directory.CreateDirectory(contentRootPath);

    [Fact]
    public async Task ListAllEntriesAsync_ParsesEntriesFromRelativeFilePath()
    {
        await WriteExperienceFileAsync("""
            {
              "version": 1,
              "entries": [
                {
                  "kind": "work",
                  "title": " Engineer ",
                  "organization": "Acme",
                  "location": "Lisbon",
                  "startDate": "2022-05-01",
                  "endDate": null,
                  "summary": "Built things",
                  "highlights": ["Shipped it"]
                },
                {
                  "kind": "education",
                  "title": "BSc",
                  "organization": "Uni",
                  "startDate": "2017-02-01",
                  "endDate": "2020-12-01"
                }
              ]
            }
            """);

        var listResult = await CreateCatalog().ListAllEntriesAsync(TestContext.Current.CancellationToken);

        var workEntry = listResult.Value[0];
        workEntry.Kind.ShouldBe(ExperienceKind.Work);
        workEntry.Title.ShouldBe("Engineer");
        workEntry.Organization.ShouldBe("Acme");
        workEntry.Location.ShouldBe("Lisbon");
        workEntry.StartDate.ShouldBe(new DateOnly(2022, 5, 1));
        workEntry.EndDate.ShouldBeNull();
        workEntry.Summary.ShouldBe("Built things");
        workEntry.Highlights.ShouldBe(["Shipped it"]);
        var educationEntry = listResult.Value[1];
        educationEntry.Kind.ShouldBe(ExperienceKind.Education);
        educationEntry.Location.ShouldBeNull();
        educationEntry.EndDate.ShouldBe(new DateOnly(2020, 12, 1));
        educationEntry.Highlights.ShouldBeEmpty();
        listResult.Value.Count.ShouldBe(2);
    }

    [Fact]
    public async Task ListAllEntriesAsync_PicksUpReplacedFileWithoutRestart()
    {
        await WriteExperienceFileAsync("""{ "version": 1, "entries": [] }""");
        var catalog = CreateCatalog();
        await catalog.ListAllEntriesAsync(TestContext.Current.CancellationToken);
        await WriteExperienceFileAsync(
            """{ "version": 1, "entries": [ { "kind": "work", "title": "T", "organization": "O", "startDate": "2024-01-01" } ] }""");

        var listResult = await catalog.ListAllEntriesAsync(TestContext.Current.CancellationToken);

        listResult.Value.ShouldHaveSingleItem().Title.ShouldBe("T");
    }

    [Fact]
    public async Task ListAllEntriesAsync_WhenFileIsMissing_ReturnsUnavailable()
    {
        var listResult = await CreateCatalog().ListAllEntriesAsync(TestContext.Current.CancellationToken);

        listResult.Error.ShouldBe(ExperienceErrors.ExperienceDataUnavailable);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("""{ "entries": [ { "kind": "hobby", "title": "T", "organization": "O", "startDate": "2024-01-01" } ] }""")]
    [InlineData("""{ "entries": [ { "kind": "work", "organization": "O", "startDate": "2024-01-01" } ] }""")]
    [InlineData("""{ "entries": [ { "kind": "work", "title": "T", "organization": "O", "startDate": "yesterday" } ] }""")]
    public async Task ListAllEntriesAsync_WhenFileIsInvalid_ReturnsUnavailable(string invalidFileContent)
    {
        await WriteExperienceFileAsync(invalidFileContent);

        var listResult = await CreateCatalog().ListAllEntriesAsync(TestContext.Current.CancellationToken);

        listResult.Error.ShouldBe(ExperienceErrors.ExperienceDataUnavailable);
    }

    public void Dispose() => Directory.Delete(contentRootPath, recursive: true);

    private Task WriteExperienceFileAsync(string fileContent) =>
        File.WriteAllTextAsync(Path.Combine(contentRootPath, "experience.json"), fileContent, TestContext.Current.CancellationToken);

    private JsonFileExperienceCatalog CreateCatalog()
    {
        var hostEnvironment = Substitute.For<IHostEnvironment>();
        hostEnvironment.ContentRootPath.Returns(contentRootPath);

        return new JsonFileExperienceCatalog(
            Options.Create(new ExperienceDataOptions { FilePath = "experience.json" }),
            hostEnvironment,
            NullLogger<JsonFileExperienceCatalog>.Instance);
    }
}
