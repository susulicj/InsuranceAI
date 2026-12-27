
namespace InsuranceAI.Domain.Entities;

public class DocumentChunk
{
    public Guid Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public int PageNumber { get; set; }

    public Guid InsurancePolicyId { get; set; }

    public InsurancePolicy InsurancePolicy { get; set; } = null!;

    public string? Embedding { get; set; }
}
