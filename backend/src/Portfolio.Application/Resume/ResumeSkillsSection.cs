using System.Text;
using System.Text.RegularExpressions;

namespace Portfolio.Application.Resume;

internal static partial class ResumeSkillsSection
{
    private const string SkillsSectionTitle = "Skills";

    private static readonly string[] OtherSectionTitles =
        ["Summary", "Experience", "Key Projects", "Projects", "Education", "Languages", "Certifications"];

    public static IReadOnlyList<ResumeSkillGroup> ReadGroups(string resumeText)
    {
        var sectionLines = resumeText
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .SkipWhile(line => line != SkillsSectionTitle)
            .Skip(1)
            .TakeWhile(line => !OtherSectionTitles.Contains(line));
        var groups = new List<(string Heading, StringBuilder Items)>();

        foreach (var line in sectionLines)
        {
            var headedLine = HeadedLinePattern().Match(line);
            if (headedLine.Success)
            {
                groups.Add((headedLine.Groups["heading"].Value, new StringBuilder(headedLine.Groups["items"].Value)));
            }
            else if (groups.Count > 0)
            {
                groups[^1].Items.Append(' ').Append(line);
            }
        }

        return [.. groups.Select(group => new ResumeSkillGroup(group.Heading, SplitSkillNames(group.Items.ToString())))];
    }

    private static IReadOnlyList<string> SplitSkillNames(string items) =>
    [
        .. SkillSeparatorPattern()
            .Split(items)
            .Select(ReadSkillName)
            .Where(skillName => skillName.Length > 0),
    ];

    private static string ReadSkillName(string item)
    {
        var withoutDetails = ParenthesizedDetailsPattern().Replace(item, string.Empty).Trim();
        var withoutVersions = TrailingVersionsPattern().Replace(withoutDetails, string.Empty);

        return RepeatedWhitespacePattern().Replace(withoutVersions, " ");
    }

    [GeneratedRegex(@"^(?<heading>[^|:•()]{2,60}):\s*(?<items>.*)$")]
    private static partial Regex HeadedLinePattern();

    [GeneratedRegex(@"\||\s&\s")]
    private static partial Regex SkillSeparatorPattern();

    [GeneratedRegex(@"\s*\([^)]*\)?")]
    private static partial Regex ParenthesizedDetailsPattern();

    [GeneratedRegex(@"\s+\d+(\.\d+)?(\s*/\s*\d+(\.\d+)?)*$")]
    private static partial Regex TrailingVersionsPattern();

    [GeneratedRegex(@"\s{2,}")]
    private static partial Regex RepeatedWhitespacePattern();
}
