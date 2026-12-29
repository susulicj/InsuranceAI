using InsuranceAI.Application.DTOs.AI.VectorSearch;

namespace InsuranceAI.Application.Interfaces;

public interface IVectorSearchService
{
    Task<IEnumerable<VectorSearchResultDto>> SearchAsync(
        Guid policyId,
        Guid userId,
        string question,
        int topK = 3);
}