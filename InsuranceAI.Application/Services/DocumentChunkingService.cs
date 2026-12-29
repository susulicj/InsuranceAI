using InsuranceAI.Application.Interfaces;
using InsuranceAI.Domain.Entities;
namespace InsuranceAI.Application.Services;

public class DocumentChunkingService : IDocumentChunkingService
{
    private readonly IPolicyRepository _policyRepository;
    private readonly IChunkingService _chunkingService;

    public DocumentChunkingService(
        IPolicyRepository policyRepository,
        IChunkingService chunkingService)
    {
        _policyRepository = policyRepository;
        _chunkingService = chunkingService;
    }

    public async Task GenerateChunksAsync(Guid policyId, Guid userId)
    {
        var policy = await _policyRepository.GetByIdAsync(policyId, userId);

        if (policy == null)
            throw new KeyNotFoundException("Policy not found.");

        var pages = await _policyRepository.GetPagesByPolicyIdAsync(policyId);

        await _policyRepository.DeleteChunksByPolicyIdAsync(policyId);

        var chunks = _chunkingService.CreateChunks(pages, policyId);

        if (chunks.Count == 0)
            return;

        await _policyRepository.AddChunksAsync(chunks);
    }
}