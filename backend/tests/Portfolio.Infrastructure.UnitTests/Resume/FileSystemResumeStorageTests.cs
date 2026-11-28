using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.FileProviders;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using Portfolio.Application.Resume;
using Portfolio.Infrastructure.Resume;

namespace Portfolio.Infrastructure.UnitTests.Resume;

public sealed class FileSystemResumeStorageTests : IDisposable
{
    private readonly string storageDirectoryPath =
        Path.Combine(Path.GetTempPath(), $"resume-storage-tests-{Guid.NewGuid():N}");

    public FileSystemResumeStorageTests() => Directory.CreateDirectory(storageDirectoryPath);

    [Fact]
    public async Task OpenCurrentResumeForReadingAsync_ReturnsFileBytes()
    {
        await File.WriteAllBytesAsync(ResumeFilePath, [10, 20, 30], TestContext.Current.CancellationToken);
        using var serviceProvider = BuildServiceProvider(ResumeFilePath);

        var resumeContent = await OpenResumeAsync(serviceProvider);

        resumeContent.ShouldNotBeNull();
        await using var openedContent = resumeContent;
        (await ReadAllBytesAsync(openedContent)).ShouldBe([10, 20, 30]);
    }

    [Fact]
    public async Task OpenCurrentResumeForReadingAsync_ResolvesRelativePathAgainstContentRoot()
    {
        await File.WriteAllBytesAsync(ResumeFilePath, [1], TestContext.Current.CancellationToken);
        using var serviceProvider = BuildServiceProvider("resume.pdf");

        var resumeContent = await OpenResumeAsync(serviceProvider);

        resumeContent.ShouldNotBeNull();
        await resumeContent.DisposeAsync();
    }

    [Fact]
    public async Task OpenCurrentResumeForReadingAsync_AfterFileIsReplaced_ReturnsNewBytes()
    {
        using var serviceProvider = BuildServiceProvider(ResumeFilePath);
        await File.WriteAllBytesAsync(ResumeFilePath, [1], TestContext.Current.CancellationToken);
        await DisposeOpenedResumeAsync(serviceProvider);

        await File.WriteAllBytesAsync(ResumeFilePath, [9, 9], TestContext.Current.CancellationToken);
        var resumeContent = await OpenResumeAsync(serviceProvider);

        await using var openedContent = resumeContent!;
        (await ReadAllBytesAsync(openedContent)).ShouldBe([9, 9]);
    }

    [Fact]
    public async Task OpenCurrentResumeForReadingAsync_WhenFileIsMissing_ReturnsNull()
    {
        using var serviceProvider = BuildServiceProvider(ResumeFilePath);

        (await OpenResumeAsync(serviceProvider)).ShouldBeNull();
    }

    [Fact]
    public async Task OpenCurrentResumeForReadingAsync_WhenDirectoryIsMissing_ReturnsNull()
    {
        using var serviceProvider = BuildServiceProvider(Path.Combine(storageDirectoryPath, "absent", "resume.pdf"));

        (await OpenResumeAsync(serviceProvider)).ShouldBeNull();
    }

    [Fact]
    public void ResumeStorageOptions_WithoutFilePath_FailsValidation()
    {
        using var serviceProvider = BuildServiceProvider(string.Empty);

        Should.Throw<OptionsValidationException>(() =>
            serviceProvider.GetRequiredService<IOptions<ResumeStorageOptions>>().Value);
    }

    public void Dispose() => Directory.Delete(storageDirectoryPath, recursive: true);

    private string ResumeFilePath => Path.Combine(storageDirectoryPath, "resume.pdf");

    private static async Task<Stream?> OpenResumeAsync(ServiceProvider serviceProvider) =>
        await serviceProvider.GetRequiredService<IResumeFileStorage>()
            .OpenCurrentResumeForReadingAsync(TestContext.Current.CancellationToken);

    private static async Task DisposeOpenedResumeAsync(ServiceProvider serviceProvider)
    {
        var resumeContent = await OpenResumeAsync(serviceProvider);
        await resumeContent!.DisposeAsync();
    }

    private static async Task<byte[]> ReadAllBytesAsync(Stream resumeContent)
    {
        using var copiedContent = new MemoryStream();
        await resumeContent.CopyToAsync(copiedContent, TestContext.Current.CancellationToken);

        return copiedContent.ToArray();
    }

    private ServiceProvider BuildServiceProvider(string configuredFilePath)
    {
        var configuration = new ConfigurationBuilder()
            .AddInMemoryCollection(new Dictionary<string, string?> { ["Resume:FilePath"] = configuredFilePath })
            .Build();

        return new ServiceCollection()
            .AddSingleton<IHostEnvironment>(new TestHostEnvironment(storageDirectoryPath))
            .AddFileSystemResumeInfrastructure(configuration)
            .BuildServiceProvider();
    }

    private sealed class TestHostEnvironment(string contentRootPath) : IHostEnvironment
    {
        public string EnvironmentName { get; set; } = Environments.Development;

        public string ApplicationName { get; set; } = "Portfolio.Tests";

        public string ContentRootPath { get; set; } = contentRootPath;

        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
    }
}
