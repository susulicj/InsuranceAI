
using InsuranceAI.Application.DTOs.Conversations;
using InsuranceAI.Application.Interfaces;
using InsuranceAI.Domain.Entities;

namespace InsuranceAI.Application.Services;

public class ConversationService : IConversationService
{
    private readonly IConversationRepository _conversationRepository;
    private readonly IRagService _ragService;

    public ConversationService(
        IConversationRepository conversationRepository,
        IRagService ragService)
    {
        _conversationRepository = conversationRepository;
        _ragService = ragService;
    }

    public async Task<ConversationDto> CreateAsync(Guid userId, string title)
    {
        if (string.IsNullOrWhiteSpace(title))
            title = "New conversation";

        var conversation = new Conversation
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Title = title,
            CreatedAt = DateTime.UtcNow
        };

        await _conversationRepository.AddAsync(conversation);
        await _conversationRepository.SaveChangesAsync();

        return MapToDto(conversation);
    }

    public async Task<ConversationDto?> GetByIdAsync(
        Guid conversationId,
        Guid userId)
    {
        var conversation = await _conversationRepository.GetByIdAsync(
            conversationId, userId);

        return conversation == null ? null : MapToDto(conversation);
    }

    public async Task<IEnumerable<ConversationDto>> GetAllAsync(Guid userId)
    {
        var conversations = await _conversationRepository.GetByUserIdAsync(userId);

        return conversations.Select(MapToDto);
    }

    private static ConversationDto MapToDto(Conversation conversation)
    {
        return new ConversationDto
        {
            Id = conversation.Id,
            Title = conversation.Title,
            CreatedAt = conversation.CreatedAt,

            Messages = conversation.Messages
                .Select(MapMessageToDto)
                .ToList()
        };
    }

    public async Task<SendMessageResponseDto> SendMessageAsync(
        Guid userId,
        SendMessageRequestDto request)
    {
        var conversation = await _conversationRepository.GetByIdAsync(
            request.ConversationId, userId);

        if (conversation == null)
            throw new KeyNotFoundException("Conversation not found.");

        if (string.IsNullOrWhiteSpace(request.Content))
            throw new ArgumentException("Message cannot be empty.");

        var userMessage = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversation.Id,
            Content = request.Content,
            Role = "user",
            CreatedAt = DateTime.UtcNow
        };

        await _conversationRepository.AddMessageAsync(userMessage);
        await _conversationRepository.SaveChangesAsync();

        var ragResponse = await _ragService.AskQuestionAsync(
            request.PolicyId,
            userId,
            request.Content);

        var assistantMessage = new Message
        {
            Id = Guid.NewGuid(),
            ConversationId = conversation.Id,
            Content = ragResponse.Answer,
            Role = "assistant",
            CreatedAt = DateTime.UtcNow
        };

        var chunkIds = ragResponse.Sources
            .Select(source => source.ChunkId)
            .Distinct()
            .ToList();

        var documentChunks = await _conversationRepository
            .GetDocumentChunksByIdsAsync(chunkIds);

        var chunksById = documentChunks.ToDictionary(chunk => chunk.Id);

        var messageSources = ragResponse.Sources
            .Select((source, index) => new MessageSource
            {
                Id = Guid.NewGuid(),
                MessageId = assistantMessage.Id,
                DocumentChunkId = source.ChunkId,
                DocumentChunk = chunksById[source.ChunkId],
                SimilarityScore = source.SimilarityScore,
                Position = index + 1
            })
            .ToList();

        foreach (var messageSource in messageSources)
        {
            assistantMessage.Sources.Add(messageSource);
        }

        await _conversationRepository.AddMessageAsync(assistantMessage);
        await _conversationRepository.SaveChangesAsync();

        return new SendMessageResponseDto
        {
            ConversationId = conversation.Id,
            UserMessage = MapMessageToDto(userMessage),
            AssistantMessage = MapMessageToDto(assistantMessage),
            Sources = ragResponse.Sources
        };
    }

    private static MessageDto MapMessageToDto(Message message)
    {
        return new MessageDto
        {
            Id = message.Id,
            Content = message.Content,
            Role = message.Role,
            CreatedAt = message.CreatedAt,

            Sources = message.Sources
                .OrderBy(source => source.Position)
                .Select(source => new MessageSourceDto
                {
                    ChunkId = source.DocumentChunkId,
                    Content = source.DocumentChunk.Content,
                    ChunkIndex = source.DocumentChunk.ChunkIndex,
                    PageNumbers = System.Text.Json.JsonSerializer
                        .Deserialize<List<int>>(
                            source.DocumentChunk.PageNumbers) ?? new(),
                    SimilarityScore = source.SimilarityScore,
                    Position = source.Position
                })
                .ToList()
        };
    }
}
