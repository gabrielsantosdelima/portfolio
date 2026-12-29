namespace Portfolio.Application.Resume;

public interface IResumeTextReader
{
    Task<string?> ReadCurrentResumeTextAsync(CancellationToken cancellationToken);
}
