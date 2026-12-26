
namespace InsuranceAI.Application.Interfaces;

public interface IPdfTextExtractor
{
    Task<IReadOnlyList<string>> ExtractTextByPagesAsync(
        Stream pdfStream,
        CancellationToken cancellationToken = default);
}