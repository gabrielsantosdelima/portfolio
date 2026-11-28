using Portfolio.Application.Common;
using Portfolio.Infrastructure.Content;

namespace Portfolio.Infrastructure.UnitTests.Content;

public sealed class LocalizedContentFilePathTests : IDisposable
{
    private readonly string contentDirectoryPath = Path.Combine(Path.GetTempPath(), $"localized-content-tests-{Guid.NewGuid():N}");

    public LocalizedContentFilePathTests() => Directory.CreateDirectory(contentDirectoryPath);

    [Fact]
    public void Resolve_ForEnglish_ReturnsTheBaseFilePath()
    {
        var englishFilePath = Path.Combine(contentDirectoryPath, "about.json");
        File.WriteAllText(Path.Combine(contentDirectoryPath, "about.pt.json"), "{}");

        LocalizedContentFilePath.Resolve(englishFilePath, ContentLanguage.English).ShouldBe(englishFilePath);
    }

    [Fact]
    public void Resolve_ForPortugueseWithSiblingFile_ReturnsTheSiblingFilePath()
    {
        var englishFilePath = Path.Combine(contentDirectoryPath, "about.json");
        var portugueseFilePath = Path.Combine(contentDirectoryPath, "about.pt.json");
        File.WriteAllText(portugueseFilePath, "{}");

        LocalizedContentFilePath.Resolve(englishFilePath, ContentLanguage.Portuguese).ShouldBe(portugueseFilePath);
    }

    [Fact]
    public void Resolve_ForPortugueseWithoutSiblingFile_FallsBackToTheBaseFilePath()
    {
        var englishFilePath = Path.Combine(contentDirectoryPath, "about.json");

        LocalizedContentFilePath.Resolve(englishFilePath, ContentLanguage.Portuguese).ShouldBe(englishFilePath);
    }

    public void Dispose() => Directory.Delete(contentDirectoryPath, recursive: true);
}
