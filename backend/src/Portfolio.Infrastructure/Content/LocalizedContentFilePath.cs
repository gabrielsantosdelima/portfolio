using Portfolio.Application.Common;

namespace Portfolio.Infrastructure.Content;

public static class LocalizedContentFilePath
{
    private const string PortugueseFileNameSuffix = ".pt";

    public static string Resolve(string englishContentFilePath, ContentLanguage contentLanguage)
    {
        if (contentLanguage != ContentLanguage.Portuguese)
        {
            return englishContentFilePath;
        }

        var portugueseContentFilePath = Path.Combine(
            Path.GetDirectoryName(englishContentFilePath) ?? string.Empty,
            Path.GetFileNameWithoutExtension(englishContentFilePath) + PortugueseFileNameSuffix + Path.GetExtension(englishContentFilePath));

        return File.Exists(portugueseContentFilePath) ? portugueseContentFilePath : englishContentFilePath;
    }
}
