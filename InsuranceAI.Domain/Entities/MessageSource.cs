
namespace InsuranceAI.Domain.Entities;

public class MessageSource
{
    public Guid Id { get; set; }

    public Guid MessageId { get; set; }

    public Message Message { get; set; } = null!;

    public Guid DocumentChunkId { get; set; }

    public DocumentChunk DocumentChunk { get; set; } = null!;

    public double SimilarityScore { get; set; }

    public int Position { get; set; }
}
