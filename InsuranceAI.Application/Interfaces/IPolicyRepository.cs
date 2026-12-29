
using InsuranceAI.Domain.Entities;

namespace InsuranceAI.Application.Interfaces;

public interface IPolicyRepository
{
    Task<IEnumerable<InsurancePolicy>> GetAllAsync(Guid userId);

    Task<InsurancePolicy?> GetByIdAsync(Guid id, Guid userId);

    Task<InsurancePolicy> CreateAsync(InsurancePolicy policy);

    Task<InsurancePolicy?> UpdateAsync(InsurancePolicy policy);

    Task<bool> DeleteAsync(Guid id, Guid userId);

    Task AddPagesAsync(IEnumerable<DocumentPage> pages);

    Task<InsurancePolicy> CreateWithPagesAsync(InsurancePolicy policy,IEnumerable<DocumentPage> pages);

    Task AddChunksAsync(IEnumerable<DocumentChunk> chunks);

    Task<IEnumerable<DocumentPage>> GetPagesByPolicyIdAsync(Guid policyId);

    Task<IEnumerable<DocumentChunk>> GetChunksByPolicyIdAsync(Guid policyId);

    Task UpdateChunksAsync(IEnumerable<DocumentChunk> chunks);

    Task DeleteChunksByPolicyIdAsync(Guid policyId);
}
