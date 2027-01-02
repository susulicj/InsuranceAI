namespace InsuranceAI.Application.DTOs.Conversations;

public class MessageSourceDto
{
    public Guid ChunkId { get; set; }

    public string Content { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public List<int> PageNumbers { get; set; } = new();

    public double SimilarityScore { get; set; }

    public int Position { get; set; }
}