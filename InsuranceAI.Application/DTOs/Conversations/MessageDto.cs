namespace InsuranceAI.Application.DTOs.Conversations;

public class MessageDto
{
    public Guid Id { get; set; }

    public string Content { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public List<MessageSourceDto> Sources { get; set; } = new();
}