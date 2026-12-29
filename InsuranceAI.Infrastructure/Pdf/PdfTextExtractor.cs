using InsuranceAI.Application.Interfaces;
using UglyToad.PdfPig;

namespace InsuranceAI.Infrastructure.Pdf;

public class PdfTextExtractor : IPdfTextExtractor
{
    public Task<IReadOnlyList<string>> ExtractTextByPagesAsync(
        Stream pdfStream,
        CancellationToken cancellationToken = default)
    {
        var pagesText = new List<string>();

        using var document = PdfDocument.Open(pdfStream);

        foreach (var page in document.GetPages())
        {
            cancellationToken.ThrowIfCancellationRequested();

            var words = page.GetWords();

            var text = string.Join(" ", words.Select(w => w.Text));

            pagesText.Add(text);
        }

        return Task.FromResult<IReadOnlyList<string>>(pagesText);
    }
}