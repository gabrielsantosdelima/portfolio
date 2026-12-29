using System.Globalization;
using System.Text.RegularExpressions;

namespace Portfolio.Application.Resume;

public static partial class ResumeHighlightParser
{
    private const int MaximumImprovementCount = 2;
    private const int VolumeStatementCount = 2;
    private const char BulletMarker = '•';
    private const string EmployerSkillsPrefix = "Skills:";

    public static ResumeHighlightsDto ParseHighlights(string resumeText)
    {
        var experienceBullets = ReadExperienceBullets(resumeText).ToList();
        var volumeHighlight = FindVolumeHighlight(experienceBullets);

        return new ResumeHighlightsDto(
            volumeHighlight, FindImprovements(experienceBullets, volumeHighlight?.Organization));
    }

    private static ResumeVolumeHighlightDto? FindVolumeHighlight(
        IReadOnlyList<(string Organization, string Statement)> experienceBullets)
    {
        for (var bulletIndex = 0; bulletIndex < experienceBullets.Count; bulletIndex++)
        {
            var (organization, statement) = experienceBullets[bulletIndex];
            var dailyVolume = DailyCardVolumePattern().Match(statement);
            if (!dailyVolume.Success)
            {
                continue;
            }

            var statements = experienceBullets
                .Skip(bulletIndex)
                .TakeWhile(bullet => bullet.Organization == organization)
                .Take(VolumeStatementCount)
                .Select(bullet => bullet.Statement)
                .ToList();

            return new ResumeVolumeHighlightDto(organization, ReadNumber(dailyVolume, "millions"), statements);
        }

        return null;
    }

    private static List<ResumeHighlightDto> FindImprovements(
        IReadOnlyList<(string Organization, string Statement)> experienceBullets,
        string? featuredOrganization)
    {
        var improvements = new List<ResumeHighlightDto>();
        var highlightedOrganizations = new HashSet<string?>(StringComparer.Ordinal) { featuredOrganization };

        foreach (var (organization, statement) in experienceBullets)
        {
            if (highlightedOrganizations.Contains(organization)
                || TryMeasureImprovement(organization, statement) is not { } improvement)
            {
                continue;
            }

            improvements.Add(improvement);
            highlightedOrganizations.Add(organization);

            if (improvements.Count == MaximumImprovementCount)
            {
                break;
            }
        }

        return improvements;
    }

    private static IEnumerable<(string Organization, string Statement)> ReadExperienceBullets(string resumeText)
    {
        var organization = string.Empty;
        var bulletLines = new List<string>();

        foreach (var line in ResumeExperienceSection.ReadLines(resumeText))
        {
            var employerOrganization = ResumeExperienceSection.ReadOrganization(line);
            var closesBullet = employerOrganization is not null
                || line[0] == BulletMarker
                || line.StartsWith(EmployerSkillsPrefix, StringComparison.Ordinal);

            if (closesBullet && bulletLines.Count > 0)
            {
                yield return (organization, JoinBulletLines(bulletLines));
                bulletLines.Clear();
            }

            if (employerOrganization is not null)
            {
                organization = employerOrganization;
                continue;
            }

            if (line[0] == BulletMarker || bulletLines.Count > 0)
            {
                bulletLines.Add(line.TrimStart(BulletMarker));
            }
        }

        if (bulletLines.Count > 0)
        {
            yield return (organization, JoinBulletLines(bulletLines));
        }
    }

    private static string JoinBulletLines(IEnumerable<string> bulletLines) =>
        RepeatedWhitespacePattern().Replace(string.Join(' ', bulletLines), " ").Trim();

    private static ResumeHighlightDto? TryMeasureImprovement(string organization, string statement)
    {
        var latencyChange = LatencyChangePattern().Match(statement);
        if (latencyChange.Success)
        {
            return MeasureLatencyImprovement(organization, statement, latencyChange);
        }

        var percentageReduction = PercentageReductionPattern().Match(statement);
        return percentageReduction.Success
            ? new ResumeHighlightDto(
                organization, statement, ReadNumber(percentageReduction, "percentage"), null, null)
            : null;
    }

    private static ResumeHighlightDto? MeasureLatencyImprovement(string organization, string statement, Match latencyChange)
    {
        var beforeMilliseconds = ReadNumber(latencyChange, "before");
        var afterMilliseconds = ReadNumber(latencyChange, "after");
        if (afterMilliseconds >= beforeMilliseconds)
        {
            return null;
        }

        var improvementPercentage = (int)Math.Round(100d * (beforeMilliseconds - afterMilliseconds) / beforeMilliseconds);

        return new ResumeHighlightDto(
            organization, statement, improvementPercentage, beforeMilliseconds, afterMilliseconds);
    }

    private static int ReadNumber(Match match, string groupName) =>
        int.Parse(match.Groups[groupName].Value, CultureInfo.InvariantCulture);

    [GeneratedRegex(@"\bfrom\s+(?<before>\d{1,6})\s?ms\s+to\s+(?<after>\d{1,6})\s?ms\b", RegexOptions.IgnoreCase)]
    private static partial Regex LatencyChangePattern();

    [GeneratedRegex(
        @"\b(reduc|cut|shorten|lower)\w*\b[^.%]*?\b(by|in)\s+(?<percentage>\d{1,2})%",
        RegexOptions.IgnoreCase)]
    private static partial Regex PercentageReductionPattern();

    [GeneratedRegex(
        @"\bcredit card\b.*?\b(?<millions>\d{1,4}) million (\w+ )?transactions (a|per) day\b",
        RegexOptions.IgnoreCase)]
    private static partial Regex DailyCardVolumePattern();

    [GeneratedRegex(@"\s{2,}")]
    private static partial Regex RepeatedWhitespacePattern();
}
