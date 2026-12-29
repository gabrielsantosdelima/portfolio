using System.Text.RegularExpressions;

namespace Portfolio.Application.Resume;

internal static partial class ResumeExperienceSection
{
    private const string ExperienceSectionTitle = "Experience";

    private static readonly string[] SectionTitlesAfterExperience = ["Key Projects", "Education"];

    public static IEnumerable<string> ReadLines(string resumeText) =>
        resumeText
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .SkipWhile(line => line != ExperienceSectionTitle)
            .TakeWhile(line => !SectionTitlesAfterExperience.Contains(line));

    public static string? ReadOrganization(string line)
    {
        var employerHeader = EmployerHeaderPattern().Match(line);

        return employerHeader.Success ? employerHeader.Groups["organization"].Value : null;
    }

    [GeneratedRegex(
        @"^(?<organization>[^|•]+?)\s*\|.*\b\p{Lu}\p{Ll}+\s+\d{4}\s*[–-]\s*(Present|\p{Lu}\p{Ll}+\s+\d{4})$")]
    private static partial Regex EmployerHeaderPattern();
}
