
using InsuranceAI.Application.Interfaces;
using InsuranceAI.Domain.Entities;
using InsuranceAI.Infrastructure.Data;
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
}
