using System.Text;
using Portfolio.Application.Resume;
using UglyToad.PdfPig;
using UglyToad.PdfPig.Core;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;

namespace Portfolio.Infrastructure.Resume;

public sealed class PdfResumeTextReader(IResumeFileStorage resumeFileStorage) : IResumeTextReader
{
    public async Task<string?> ReadCurrentResumeTextAsync(CancellationToken cancellationToken)
    {
        await using var resumeContent = await resumeFileStorage.OpenCurrentResumeForReadingAsync(cancellationToken);

        return resumeContent is null ? null : ExtractText(resumeContent, cancellationToken);
    }

    private static string ExtractText(Stream resumeContent, CancellationToken cancellationToken)
    {
        try
        {
            using var resumeDocument = PdfDocument.Open(resumeContent);
            var resumeText = new StringBuilder();

            foreach (var page in resumeDocument.GetPages())
            {
                cancellationToken.ThrowIfCancellationRequested();
                resumeText.Append(ContentOrderTextExtractor.GetText(page)).Append('\n');
            }

            return resumeText.ToString();
        }
        catch (PdfDocumentFormatException)
        {
            return string.Empty;
        }
    }
}
