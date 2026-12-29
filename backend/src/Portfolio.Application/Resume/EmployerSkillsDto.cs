namespace Portfolio.Application.Resume;

public sealed record EmployerSkillsDto(string Organization, IReadOnlyList<string> SkillNames);
