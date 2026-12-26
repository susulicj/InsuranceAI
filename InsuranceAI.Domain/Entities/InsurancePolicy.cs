namespace InsuranceAI.Domain.Entities;

public class InsurancePolicy
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; } = DateTime.UtcNow;

    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public ICollection<DocumentChunk> DocumentChunks { get; set; }
        = new List<DocumentChunk>();
    
    public ICollection<DocumentPage> Pages { get; set; }
    = new List<DocumentPage>();
}