using System.Text.Json;
using InsuranceAI.Application.Interfaces;

namespace InsuranceAI.Infrastructure.AI;

public class DocumentEmbeddingService : IDocumentEmbeddingService
{
    private readonly IPolicyRepository _policyRepository;
    private readonly IEmbeddingService _embeddingService;

    public DocumentEmbeddingService(
        IPolicyRepository policyRepository,
        IEmbeddingService embeddingService)
    {
        _policyRepository = policyRepository;
        _embeddingService = embeddingService;
    }

    public async Task GenerateEmbeddingsAsync(Guid policyId, Guid userId)
    {
      
        var policy = await _policyRepository.GetByIdAsync(policyId, userId);

        if (policy == null)
            throw new KeyNotFoundException("Insurance policy not found.");


        var chunks = await _policyRepository.GetChunksByPolicyIdAsync(policyId);

        foreach (var chunk in chunks)
        {
            
            var embedding = await _embeddingService.GenerateEmbeddingAsync(
                chunk.Content);

    
            chunk.Embedding = JsonSerializer.Serialize(embedding);
        }

   
        await _policyRepository.UpdateChunksAsync(chunks);
    }
}