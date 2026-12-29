using Portfolio.Application.Resume;
using Portfolio.Infrastructure.Resume;
using UglyToad.PdfPig.Content;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.Fonts.Standard14Fonts;
using UglyToad.PdfPig.Writer;

namespace Portfolio.Infrastructure.UnitTests.Resume;

public sealed class PdfResumeTextReaderTests
{
    private readonly IResumeFileStorage resumeFileStorage = Substitute.For<IResumeFileStorage>();

    [Fact]
    public async Task ReadCurrentResumeTextAsync_ReturnsEveryLineOfTheDocumentOnItsOwnLine()
    {
        GivenStorageContains(BuildPdf("Experience", "Reduced costs by 30%"));

        var resumeText = await CreateReader().ReadCurrentResumeTextAsync(TestContext.Current.CancellationToken);

        resumeText.ShouldNotBeNull()
            .Split('\n', StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries)
            .ShouldBe(["Experience", "Reduced costs by 30%"]);
    }

    [Fact]
    public async Task ReadCurrentResumeTextAsync_WhenTheFileIsNotAReadablePdf_ReturnsEmptyText()
    {
        GivenStorageContains("%PDF-1.4 broken"u8.ToArray());

        var resumeText = await CreateReader().ReadCurrentResumeTextAsync(TestContext.Current.CancellationToken);

        resumeText.ShouldBe(string.Empty);
    }

    [Fact]
    public async Task ReadCurrentResumeTextAsync_WhenThereIsNoResume_ReturnsNull()
    {
        var resumeText = await CreateReader().ReadCurrentResumeTextAsync(TestContext.Current.CancellationToken);

        resumeText.ShouldBeNull();
    }

    private static byte[] BuildPdf(params string[] lines)
    {
        var documentBuilder = new PdfDocumentBuilder();
        var font = documentBuilder.AddStandard14Font(Standard14Font.Helvetica);
        var page = documentBuilder.AddPage(PageSize.A4);

        for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
        {
            page.AddText(lines[lineIndex], 12, new PdfPoint(50, 780 - (lineIndex * 20)), font);
        }

        return documentBuilder.Build();
    }

    private void GivenStorageContains(byte[] pdfBytes) =>
        resumeFileStorage.OpenCurrentResumeForReadingAsync(Arg.Any<CancellationToken>())
            .Returns(new MemoryStream(pdfBytes));

    private PdfResumeTextReader CreateReader() => new(resumeFileStorage);
}
