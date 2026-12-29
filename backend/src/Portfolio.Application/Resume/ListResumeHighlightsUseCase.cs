using Portfolio.Application.Common;
using Portfolio.Domain.Resume;

namespace Portfolio.Application.Resume;

public sealed class ListResumeHighlightsUseCase(IResumeTextReader resumeTextReader)
{
    public async Task<Result<ResumeHighlightsDto>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var resumeText = await resumeTextReader.ReadCurrentResumeTextAsync(cancellationToken);

        return resumeText is null
            ? Result<ResumeHighlightsDto>.Failure(ResumeErrors.ResumeNotFound)
            : Result<ResumeHighlightsDto>.Success(ResumeHighlightParser.ParseHighlights(resumeText));
    }
}
