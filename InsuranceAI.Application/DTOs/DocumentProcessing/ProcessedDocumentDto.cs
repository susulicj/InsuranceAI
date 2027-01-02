namespace InsuranceAI.Application.DTOs.DocumentProcessing;

public class ProcessedDocumentDto
{
    public List<ProcessedDocumentChunkDto> Chunks { get; set; } = new();
}