using InsuranceAI.Domain.Entities;
using InsuranceAI.Application.DTOs.Conversations;
namespace InsuranceAI.Application.Interfaces;

public interface IConversationRepository
{
    Task<Conversation?> GetByIdAsync(Guid conversationId, Guid userId);

    Task<IEnumerable<Conversation>> GetByUserIdAsync(Guid userId);

    Task AddAsync(Conversation conversation);

    Task SaveChangesAsync();

    Task AddMessageAsync(Message message);

    Task<List<DocumentChunk>> GetDocumentChunksByIdsAsync(List<Guid> chunkIds);
}