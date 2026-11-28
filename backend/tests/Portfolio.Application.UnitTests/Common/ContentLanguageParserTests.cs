using Portfolio.Application.Common;

namespace Portfolio.Application.UnitTests.Common;

public sealed class ContentLanguageParserTests
{
    [Theory]
    [InlineData("pt", ContentLanguage.Portuguese)]
    [InlineData("PT", ContentLanguage.Portuguese)]
    [InlineData("pt-BR", ContentLanguage.Portuguese)]
    [InlineData("en", ContentLanguage.English)]
    [InlineData("fr", ContentLanguage.English)]
    [InlineData("", ContentLanguage.English)]
    [InlineData(null, ContentLanguage.English)]
    public void ParseOrEnglish_MapsKnownCodesAndDefaultsToEnglish(string? languageCode, ContentLanguage expectedLanguage) =>
        ContentLanguageParser.ParseOrEnglish(languageCode).ShouldBe(expectedLanguage);
}
