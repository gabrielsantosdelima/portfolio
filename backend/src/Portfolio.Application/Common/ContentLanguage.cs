namespace Portfolio.Application.Common;

public enum ContentLanguage
{
    English,
    Portuguese,
}

public static class ContentLanguageParser
{
    public static ContentLanguage ParseOrEnglish(string? languageCode) =>
        string.Equals(languageCode?.Trim(), "pt", StringComparison.OrdinalIgnoreCase)
        || string.Equals(languageCode?.Trim(), "pt-BR", StringComparison.OrdinalIgnoreCase)
            ? ContentLanguage.Portuguese
            : ContentLanguage.English;
}
