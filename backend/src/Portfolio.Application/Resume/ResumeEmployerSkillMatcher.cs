namespace Portfolio.Application.Resume;

public static class ResumeEmployerSkillMatcher
{
    public static IReadOnlyList<EmployerSkillsDto> MatchSkills(string resumeText, IReadOnlyList<string> skillNames) =>
    [
        .. ReadEmployerTexts(resumeText)
            .Select(employer => new EmployerSkillsDto(
                employer.Organization,
                [.. skillNames.Where(skillName => ResumeSkillSpelling.IsMentioned(employer.Text, skillName))]))
            .Where(employerSkills => employerSkills.SkillNames.Count > 0),
    ];

    private static IEnumerable<(string Organization, string Text)> ReadEmployerTexts(string resumeText)
    {
        var organization = string.Empty;
        var lines = new List<string>();

        foreach (var line in ResumeExperienceSection.ReadLines(resumeText))
        {
            if (ResumeExperienceSection.ReadOrganization(line) is not { } nextOrganization)
            {
                lines.Add(line);
                continue;
            }

            if (organization.Length > 0)
            {
                yield return (organization, string.Join(' ', lines));
            }

            organization = nextOrganization;
            lines.Clear();
        }

        if (organization.Length > 0)
        {
            yield return (organization, string.Join(' ', lines));
        }
    }
}
