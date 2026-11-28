namespace Portfolio.Application.Resume;

public interface IResumeFileStorage
{
    Task<Stream?> OpenCurrentResumeForReadingAsync(CancellationToken cancellationToken);
}
