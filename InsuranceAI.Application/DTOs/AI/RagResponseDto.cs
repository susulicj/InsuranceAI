using InsuranceAI.Application.DTOs.AI.VectorSearch;

namespace InsuranceAI.Application.DTOs.AI.RAG;

public class RagResponseDto
{
    public string Answer { get; set; } = string.Empty;

    public List<VectorSearchResultDto> Sources { get; set; } = new();
}