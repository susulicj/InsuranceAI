
namespace InsuranceAI.Application.DTOs.DocumentProcessing;

public class ProcessedDocumentChunkDto
{
    public int Index { get; set; }

    public string Content { get; set; } = string.Empty;

    public List<int> PageNumbers { get; set; } = new();

    public List<string> Headings { get; set; } = new();

    public bool ContainsTable { get; set; }

    public bool ContainsText { get; set; }
}
