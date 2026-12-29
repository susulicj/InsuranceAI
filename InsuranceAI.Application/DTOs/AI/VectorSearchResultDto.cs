namespace InsuranceAI.Application.DTOs.AI.VectorSearch;

public class VectorSearchResultDto
{
    public Guid ChunkId { get; set; }

    public string Content { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public int PageNumber { get; set; }

    public double SimilarityScore { get; set; }

    public double CombinedScore { get; set; }
}
