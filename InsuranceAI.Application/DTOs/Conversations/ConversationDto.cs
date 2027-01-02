namespace InsuranceAI.Application.DTOs.Conversations;

public class ConversationDto
{
    public Guid Id { get; set; }

    public string Title { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public List<MessageDto> Messages { get; set; } = new();
}