using Portfolio.Application.Resume;
using Portfolio.Domain.Errors;
using Portfolio.Domain.Resume;

namespace Portfolio.Application.UnitTests.Resume;

public sealed class DownloadCurrentResumeUseCaseTests
{
    private readonly IResumeFileStorage resumeFileStorage = Substitute.For<IResumeFileStorage>();

    [Fact]
    public async Task ExecuteAsync_WhenResumeExists_ReturnsContentWithDescriptiveFileNameAndPdfContentType()
    {
        using var resumeContent = new MemoryStream([1, 2, 3]);
        GivenStorageContains(resumeContent);

        var downloadResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        downloadResult.IsSuccess.ShouldBeTrue();
        downloadResult.Value.Content.ShouldBeSameAs(resumeContent);
        downloadResult.Value.FileName.ShouldBe("Gabriel-Lima-Resume.pdf");
        downloadResult.Value.ContentType.ShouldBe("application/pdf");
    }

    [Fact]
    public async Task ExecuteAsync_WhenResumeIsMissing_ReturnsNotFoundFailure()
    {
        GivenStorageContains(null);

        var downloadResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        downloadResult.IsFailure.ShouldBeTrue();
        downloadResult.Error.ShouldBe(ResumeErrors.ResumeNotFound);
        downloadResult.Error.Category.ShouldBe(ErrorCategory.NotFound);
    }

    [Fact]
    public async Task ExecuteAsync_ReadsStorageOnEveryCallWithoutCaching()
    {
        using var firstResumeContent = new MemoryStream([1]);
        using var secondResumeContent = new MemoryStream([2]);
        resumeFileStorage.OpenCurrentResumeForReadingAsync(Arg.Any<CancellationToken>())
            .Returns(firstResumeContent, secondResumeContent);

        var firstDownloadResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);
        var secondDownloadResult = await CreateUseCase().ExecuteAsync(TestContext.Current.CancellationToken);

        firstDownloadResult.Value.Content.ShouldBeSameAs(firstResumeContent);
        secondDownloadResult.Value.Content.ShouldBeSameAs(secondResumeContent);
    }

    private DownloadCurrentResumeUseCase CreateUseCase() => new(resumeFileStorage);

    private void GivenStorageContains(Stream? resumeContent) =>
        resumeFileStorage.OpenCurrentResumeForReadingAsync(Arg.Any<CancellationToken>()).Returns(resumeContent);
}
