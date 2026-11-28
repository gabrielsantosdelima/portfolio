using Portfolio.Application.Common;
using Portfolio.Domain.Resume;

namespace Portfolio.Application.Resume;

public sealed class DownloadCurrentResumeUseCase(IResumeFileStorage resumeFileStorage)
{
    public const string ResumeDownloadFileName = "Gabriel-Lima-Resume.pdf";
    public const string ResumeContentType = "application/pdf";

    public async Task<Result<ResumeDownloadDto>> ExecuteAsync(CancellationToken cancellationToken)
    {
        var resumeContent = await resumeFileStorage.OpenCurrentResumeForReadingAsync(cancellationToken);

        return resumeContent is null
            ? Result<ResumeDownloadDto>.Failure(ResumeErrors.ResumeNotFound)
            : Result<ResumeDownloadDto>.Success(
                new ResumeDownloadDto(resumeContent, ResumeDownloadFileName, ResumeContentType));
    }
}
