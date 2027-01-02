namespace InsuranceAI.Domain.Entities;

public class DocumentChunk
{
    public Guid Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public int ChunkIndex { get; set; }

    public string PageNumbers { get; set; } = "[]";

    public Guid InsurancePolicyId { get; set; }

    public InsurancePolicy InsurancePolicy { get; set; } = null!;

    public string? Embedding { get; set; }

    public string? Headings { get; set; }

    public bool ContainsTable { get; set; }

    public bool ContainsText { get; set; }

    public ICollection<MessageSource> MessageSources { get; set; } = new List<MessageSource>();
}