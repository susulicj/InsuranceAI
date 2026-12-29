
using InsuranceAI.Application.Interfaces;
using InsuranceAI.Domain.Entities;
using InsuranceAI.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace InsuranceAI.Infrastructure.Repositories;

public class PolicyRepository : IPolicyRepository
{
    private readonly AppDbContext _context;

    public PolicyRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<IEnumerable<InsurancePolicy>> GetAllAsync(Guid userId)
    {
        return await _context.InsurancePolicies
            .Where(p => p.UserId == userId)
            .ToListAsync();
    }

    public async Task<InsurancePolicy?> GetByIdAsync(Guid id, Guid userId)
    {
        return await _context.InsurancePolicies
            .FirstOrDefaultAsync(p => p.Id == id && p.UserId == userId);
    }

    public async Task<InsurancePolicy> CreateAsync(InsurancePolicy policy)
    {
        await _context.InsurancePolicies.AddAsync(policy);
        await _context.SaveChangesAsync();

        return policy;
    }

    public async Task<InsurancePolicy?> UpdateAsync(InsurancePolicy policy)
    {
        var existingPolicy = await GetByIdAsync(policy.Id, policy.UserId);

        if (existingPolicy == null)
            return null;

        existingPolicy.FileName = policy.FileName;
        existingPolicy.FilePath = policy.FilePath;
        existingPolicy.ContentType = policy.ContentType;

        await _context.SaveChangesAsync();

        return existingPolicy;
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        var policy = await GetByIdAsync(id, userId);

        if (policy == null)
            return false;

        _context.InsurancePolicies.Remove(policy);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task AddPagesAsync(IEnumerable<DocumentPage> pages)
    {
        await _context.DocumentPages.AddRangeAsync(pages);
        await _context.SaveChangesAsync();
    }

    public async Task<InsurancePolicy> CreateWithPagesAsync(InsurancePolicy policy,IEnumerable<DocumentPage> pages)
{
        await using var transaction = await _context.Database.BeginTransactionAsync();

        try
        {
            await _context.InsurancePolicies.AddAsync(policy);

            await _context.DocumentPages.AddRangeAsync(pages);

            await _context.SaveChangesAsync();

            await transaction.CommitAsync();

            return policy;
        }
        catch
        {
            await transaction.RollbackAsync();
            throw;
        }
    }
    public async Task AddChunksAsync(IEnumerable<DocumentChunk> chunks)
    {
        await _context.DocumentChunks.AddRangeAsync(chunks);
        await _context.SaveChangesAsync();
    }
    public async Task<IEnumerable<DocumentPage>> GetPagesByPolicyIdAsync(Guid policyId)
    {
        return await _context.DocumentPages
            .Where(p => p.InsurancePolicyId == policyId)
            .OrderBy(p => p.PageNumber)
            .ToListAsync();
    }
    public async Task<IEnumerable<DocumentChunk>> GetChunksByPolicyIdAsync(Guid policyId)
    {
        return await _context.DocumentChunks
            .Where(c => c.InsurancePolicyId == policyId)
            .OrderBy(c => c.ChunkIndex)
            .ToListAsync();
    }
    public async Task UpdateChunksAsync(IEnumerable<DocumentChunk> chunks)
    {
        _context.DocumentChunks.UpdateRange(chunks);
        await _context.SaveChangesAsync();
    }
    public async Task DeleteChunksByPolicyIdAsync(Guid policyId)
    {
        var chunks = await _context.DocumentChunks
            .Where(c => c.InsurancePolicyId == policyId)
            .ToListAsync();

        _context.DocumentChunks.RemoveRange(chunks);

        await _context.SaveChangesAsync();
    }
}
