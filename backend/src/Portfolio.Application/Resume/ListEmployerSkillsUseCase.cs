using Portfolio.Application.Common;
using Portfolio.Application.Skills;
using Portfolio.Domain.Resume;

namespace Portfolio.Application.Resume;

public sealed class ListEmployerSkillsUseCase(IResumeTextReader resumeTextReader, ISkillCatalog skillCatalog)
{
    public async Task<Result<IReadOnlyList<EmployerSkillsDto>>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var resumeText = await resumeTextReader.ReadCurrentResumeTextAsync(cancellationToken);

        if (resumeText is null)
        {
            return Result<IReadOnlyList<EmployerSkillsDto>>.Failure(ResumeErrors.ResumeNotFound);
        }

        var skillNames = ResumeSkillResolver.ResolveSkills(resumeText, skillCatalog.ListAllSkills())
            .Select(skill => skill.Name)
            .ToList();

        return Result<IReadOnlyList<EmployerSkillsDto>>.Success(
            ResumeEmployerSkillMatcher.MatchSkills(resumeText, skillNames));
    }
}
