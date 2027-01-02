using System.Text.Json;
using InsuranceAI.Application.DTOs.AI.VectorSearch;
using InsuranceAI.Application.Interfaces;

namespace InsuranceAI.Infrastructure.AI;

public class VectorSearchService : IVectorSearchService
{
    private readonly IPolicyRepository _policyRepository;
    private readonly IEmbeddingService _embeddingService;
    private readonly ISimilarityService _similarityService;

    public VectorSearchService(
        IPolicyRepository policyRepository,
        IEmbeddingService embeddingService,
        ISimilarityService similarityService)
    {
        _policyRepository = policyRepository;
        _embeddingService = embeddingService;
        _similarityService = similarityService;
    }

    public async Task<IEnumerable<VectorSearchResultDto>> SearchAsync(
        Guid policyId,
        Guid userId,
        string question,
        int topK = 3)
    {
        if (string.IsNullOrWhiteSpace(question))
            throw new ArgumentException("Question cannot be empty.");

        if (topK <= 0)
            throw new ArgumentException("TopK must be greater than zero.");

        var policy = await _policyRepository.GetByIdAsync(policyId, userId);

        if (policy == null)
            throw new KeyNotFoundException("Insurance policy not found.");

        var questionEmbedding =
            await _embeddingService.GenerateEmbeddingAsync(question);

        var chunks =
            await _policyRepository.GetChunksByPolicyIdAsync(policyId);

        var results = new List<VectorSearchResultDto>();

        foreach (var chunk in chunks)
        {
            if (string.IsNullOrWhiteSpace(chunk.Embedding))
                continue;

            var chunkEmbedding =
                JsonSerializer.Deserialize<float[]>(chunk.Embedding);

            if (chunkEmbedding == null)
                continue;

            var similarity = _similarityService.CalculateCosineSimilarity(
                questionEmbedding,
                chunkEmbedding);

            var pageNumbers =
                JsonSerializer.Deserialize<List<int>>(chunk.PageNumbers)
                ?? new List<int>();

            results.Add(new VectorSearchResultDto
            {
                ChunkId = chunk.Id,
                Content = chunk.Content,
                ChunkIndex = chunk.ChunkIndex,
                PageNumbers = pageNumbers,
                SimilarityScore = similarity,
                CombinedScore = similarity
            });
        }

        return results
            .OrderByDescending(r => r.CombinedScore)
            .Take(topK)
            .ToList();
    }
}