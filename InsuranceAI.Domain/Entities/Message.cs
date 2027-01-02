namespace InsuranceAI.Domain.Entities;

public class Message
{
    public Guid Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Guid ConversationId { get; set; }

    public Conversation Conversation { get; set; } = null!;

    public ICollection<MessageSource> Sources { get; set; } = new List<MessageSource>();
}