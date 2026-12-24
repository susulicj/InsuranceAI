namespace InsuranceAI.Domain.Entities;

public class Conversation
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Guid UserId { get; set; }

    public User User { get; set; } = null!;

    public ICollection<Message> Messages { get; set; }
        = new List<Message>();
}