using InsuranceAI.Application.DTOs.Conversations;

namespace InsuranceAI.Application.Interfaces;

public interface IConversationService
{
    Task<ConversationDto> CreateAsync(Guid userId, string title);

    Task<ConversationDto?> GetByIdAsync(Guid conversationId, Guid userId);

    Task<IEnumerable<ConversationDto>> GetAllAsync(Guid userId);

    Task<SendMessageResponseDto> SendMessageAsync(
    Guid userId,
    SendMessageRequestDto request);
}