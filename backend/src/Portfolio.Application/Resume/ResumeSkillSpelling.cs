using System.Text.RegularExpressions;

namespace Portfolio.Application.Resume;

internal static class ResumeSkillSpelling
{
    private static readonly Dictionary<string, string> AlternativeSpellings = new(StringComparer.OrdinalIgnoreCase)
    {
        ["Domain-Driven Design"] = "DDD",
        ["Azure Service Bus"] = "Service Bus",
        ["REST APIs"] = "REST API",
        ["Event-Driven Architecture"] = "event-driven",
    };

    public static bool IsMentioned(string text, string skillName) =>
        ContainsSpelling(text, skillName)
        || (AlternativeSpellings.TryGetValue(skillName, out var alternativeSpelling)
            && ContainsSpelling(text, alternativeSpelling));

    public static bool IsSpellingOf(string candidate, string skillName) =>
        candidate.Equals(skillName, StringComparison.OrdinalIgnoreCase)
        || (AlternativeSpellings.TryGetValue(skillName, out var alternativeSpelling)
            && candidate.Equals(alternativeSpelling, StringComparison.OrdinalIgnoreCase));

    private static bool ContainsSpelling(string text, string spelling) =>
        Regex.IsMatch(
            text,
            $@"(?<![\p{{L}}\p{{N}}]){Regex.Escape(spelling)}(?![\p{{L}}\p{{N}}#+])",
            RegexOptions.IgnoreCase);
}
