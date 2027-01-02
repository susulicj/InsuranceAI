using InsuranceAI.Application.Interfaces;
using InsuranceAI.Domain.Entities;
using InsuranceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace InsuranceAI.Infrastructure.Repositories;

public class ConversationRepository : IConversationRepository
{
    private readonly AppDbContext _context;

    public ConversationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Conversation?> GetByIdAsync(
        Guid conversationId,
        Guid userId)
    {
        return await _context.Conversations
            .Include(c => c.Messages.OrderBy(m => m.CreatedAt))
                .ThenInclude(m => m.Sources)
                    .ThenInclude(ms => ms.DocumentChunk)
            .FirstOrDefaultAsync(c =>
                c.Id == conversationId &&
                c.UserId == userId);
    }

    public async Task<IEnumerable<Conversation>> GetByUserIdAsync(
        Guid userId)
    {
        return await _context.Conversations
            .Where(c => c.UserId == userId)
            .OrderByDescending(c => c.CreatedAt)
            .ToListAsync();
    }

    public async Task AddAsync(Conversation conversation)
    {
        await _context.Conversations.AddAsync(conversation);
    }

    public async Task SaveChangesAsync()
    {
        await _context.SaveChangesAsync();
    }

    public async Task AddMessageAsync(Message message)
    {
        await _context.Messages.AddAsync(message);
    }

    public async Task<List<DocumentChunk>> GetDocumentChunksByIdsAsync(
    List<Guid> chunkIds)
    {
        return await _context.DocumentChunks
            .Where(chunk => chunkIds.Contains(chunk.Id))
            .ToListAsync();
    }
}