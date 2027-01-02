using InsuranceAI.Application.DTOs.DocumentProcessing;

namespace InsuranceAI.Application.Interfaces;

public interface IDocumentProcessor
{
    Task<ProcessedDocumentDto> ProcessAsync(
        Stream pdfStream,
        CancellationToken cancellationToken = default);
}