namespace InsuranceAI.Application.DTOs.Conversations;

public class SendMessageRequestDto
{
    public Guid ConversationId { get; set; }

    public Guid PolicyId { get; set; }

    public string Content { get; set; } = string.Empty;
}