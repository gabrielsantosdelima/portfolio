using System.Text.RegularExpressions;
using Portfolio.Domain.Skills;

namespace Portfolio.Application.Resume;

internal static partial class ResumeSkillResolver
{
    public static IReadOnlyList<Skill> ResolveSkills(string? resumeText, IReadOnlyList<Skill> catalogSkills)
    {
        var sectionGroups = ResumeSkillsSection.ReadGroups(resumeText ?? string.Empty);
        if (sectionGroups.Count == 0)
        {
            return catalogSkills;
        }

        var continuousText = WhitespacePattern().Replace(resumeText!, " ");
        var mentionedSkills = catalogSkills.Where(skill => ResumeSkillSpelling.IsMentioned(continuousText, skill.Name));
        var newSkills = sectionGroups.SelectMany(group => PlaceNewSkills(group, catalogSkills));

        return [.. mentionedSkills.Concat(newSkills).DistinctBy(skill => skill.Name, StringComparer.OrdinalIgnoreCase)];
    }

    private static IEnumerable<Skill> PlaceNewSkills(ResumeSkillGroup group, IReadOnlyList<Skill> catalogSkills)
    {
        var knownSkills = group.SkillNames
            .Select(skillName => FindSkill(skillName, catalogSkills))
            .OfType<Skill>()
            .ToList();
        var (category, subcategory) = knownSkills
            .GroupBy(skill => (skill.Category, skill.Subcategory))
            .Where(placement => placement.Count() * 2 > knownSkills.Count)
            .Select(placement => placement.Key)
            .FirstOrDefault((group.Heading, null));

        return group.SkillNames
            .Where(skillName => FindSkill(skillName, catalogSkills) is null)
            .Select(skillName => new Skill(skillName, category, CreateIdentifier(skillName), subcategory));
    }

    private static Skill? FindSkill(string skillName, IReadOnlyList<Skill> catalogSkills) =>
        catalogSkills.FirstOrDefault(skill => ResumeSkillSpelling.IsSpellingOf(skillName, skill.Name));

    private static string CreateIdentifier(string skillName) =>
        string.Concat(skillName.Where(char.IsLetterOrDigit)).ToLowerInvariant();

    [GeneratedRegex(@"\s+")]
    private static partial Regex WhitespacePattern();
}
