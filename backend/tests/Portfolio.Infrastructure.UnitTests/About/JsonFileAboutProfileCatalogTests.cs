using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Portfolio.Domain.About;
using Portfolio.Infrastructure.About;

namespace Portfolio.Infrastructure.UnitTests.About;

public sealed class JsonFileAboutProfileCatalogTests : IDisposable
{
    private const string ValidAboutJson = """
        {
          "version": 1,
          "name": " Gabriel Lima ",
          "headline": "Developer",
          "location": "Lisbon",
          "bioParagraphs": ["First", " ", "Second"],
          "photoPath": "/images/me.jpg",
          "photoAltText": "Gabriel smiling"
        }
        """;

    private readonly string contentRootPath = Path.Combine(Path.GetTempPath(), $"about-catalog-tests-{Guid.NewGuid():N}");

    public JsonFileAboutProfileCatalogTests() => Directory.CreateDirectory(contentRootPath);

    [Fact]
    public async Task GetProfileAsync_ParsesProfileDroppingBlankParagraphs()
    {
        await WriteAboutFileAsync(ValidAboutJson);

        var getResult = await CreateCatalog().GetProfileAsync(TestContext.Current.CancellationToken);

        var profile = getResult.Value;
        profile.Name.ShouldBe("Gabriel Lima");
        profile.Headline.ShouldBe("Developer");
        profile.Location.ShouldBe("Lisbon");
        profile.BioParagraphs.ShouldBe(["First", "Second"]);
        profile.PhotoPath.ShouldBe("/images/me.jpg");
        profile.PhotoAltText.ShouldBe("Gabriel smiling");
    }

    [Fact]
    public async Task GetProfileAsync_AcceptsHttpsPhotoUrl()
    {
        await WriteAboutFileAsync(ValidAboutJson.Replace("/images/me.jpg", "https://cdn.example.com/me.jpg"));

        var getResult = await CreateCatalog().GetProfileAsync(TestContext.Current.CancellationToken);

        getResult.Value.PhotoPath.ShouldBe("https://cdn.example.com/me.jpg");
    }

    [Fact]
    public async Task GetProfileAsync_WhenFileIsMissing_ReturnsUnavailable()
    {
        var getResult = await CreateCatalog().GetProfileAsync(TestContext.Current.CancellationToken);

        getResult.Error.ShouldBe(AboutErrors.AboutDataUnavailable);
    }

    [Theory]
    [InlineData("not json")]
    [InlineData("null")]
    [InlineData("""{ "headline": "H", "bioParagraphs": ["a"], "photoPath": "/a.jpg", "photoAltText": "alt" }""")]
    [InlineData("""{ "name": "N", "headline": "H", "bioParagraphs": [], "photoPath": "/a.jpg", "photoAltText": "alt" }""")]
    [InlineData("""{ "name": "N", "headline": "H", "bioParagraphs": ["a"], "photoPath": "/a.jpg" }""")]
    [InlineData("""{ "name": "N", "headline": "H", "bioParagraphs": ["a"], "photoPath": "javascript:alert(1)", "photoAltText": "alt" }""")]
    [InlineData("""{ "name": "N", "headline": "H", "bioParagraphs": ["a"], "photoPath": "//evil.example/a.jpg", "photoAltText": "alt" }""")]
    [InlineData("""{ "name": "N", "headline": "H", "bioParagraphs": ["a"], "photoPath": "http://insecure.example/a.jpg", "photoAltText": "alt" }""")]
    public async Task GetProfileAsync_WhenFileIsInvalid_ReturnsUnavailable(string invalidFileContent)
    {
        await WriteAboutFileAsync(invalidFileContent);

        var getResult = await CreateCatalog().GetProfileAsync(TestContext.Current.CancellationToken);

        getResult.Error.ShouldBe(AboutErrors.AboutDataUnavailable);
    }

    public void Dispose() => Directory.Delete(contentRootPath, recursive: true);

    private Task WriteAboutFileAsync(string fileContent) =>
        File.WriteAllTextAsync(Path.Combine(contentRootPath, "about.json"), fileContent, TestContext.Current.CancellationToken);

    private JsonFileAboutProfileCatalog CreateCatalog()
    {
        var hostEnvironment = Substitute.For<IHostEnvironment>();
        hostEnvironment.ContentRootPath.Returns(contentRootPath);

        return new JsonFileAboutProfileCatalog(
            Options.Create(new AboutDataOptions { FilePath = "about.json" }),
            hostEnvironment,
            NullLogger<JsonFileAboutProfileCatalog>.Instance);
    }
}
