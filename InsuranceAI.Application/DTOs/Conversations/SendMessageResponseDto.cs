using InsuranceAI.Application.DTOs.AI.VectorSearch;

namespace InsuranceAI.Application.DTOs.Conversations;

public class SendMessageResponseDto
{
    public Guid ConversationId { get; set; }

    public MessageDto UserMessage { get; set; } = new();

    public MessageDto AssistantMessage { get; set; } = new();

    public List<VectorSearchResultDto> Sources { get; set; } = new();
}