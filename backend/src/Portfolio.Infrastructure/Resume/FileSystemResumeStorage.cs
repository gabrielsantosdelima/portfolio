using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Portfolio.Application.Resume;

namespace Portfolio.Infrastructure.Resume;

public sealed class FileSystemResumeStorage(
    IOptions<ResumeStorageOptions> resumeStorageOptions,
    IHostEnvironment hostEnvironment) : IResumeFileStorage
{
    private const int ReadBufferSizeInBytes = 81920;

    public Task<Stream?> OpenCurrentResumeForReadingAsync(CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var resumeFilePath = Path.GetFullPath(resumeStorageOptions.Value.FilePath, hostEnvironment.ContentRootPath);

        return Task.FromResult(TryOpenFileForSequentialReading(resumeFilePath));
    }

    private static Stream? TryOpenFileForSequentialReading(string resumeFilePath)
    {
        try
        {
            return new FileStream(
                resumeFilePath,
                FileMode.Open,
                FileAccess.Read,
                FileShare.ReadWrite | FileShare.Delete,
                ReadBufferSizeInBytes,
                FileOptions.Asynchronous | FileOptions.SequentialScan);
        }
        catch (Exception exception) when (exception is FileNotFoundException or DirectoryNotFoundException)
        {
            return null;
        }
    }
}
