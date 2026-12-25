
using InsuranceAI.Application.DTOs.InsurancePolicy;
using InsuranceAI.Application.Interfaces;
using InsuranceAI.Domain.Entities;

namespace InsuranceAI.Application.Services;

public class PolicyService : IPolicyService
{
    private readonly IPolicyRepository _policyRepository;

    public PolicyService(IPolicyRepository policyRepository)
    {
        _policyRepository = policyRepository;
    }

    public async Task<IEnumerable<InsurancePolicyDto>> GetAllAsync(Guid userId)
    {
        var policies = await _policyRepository.GetAllAsync(userId);

        return policies.Select(MapToDto);
    }

    public async Task<InsurancePolicyDto?> GetByIdAsync(Guid id, Guid userId)
    {
        var policy = await _policyRepository.GetByIdAsync(id, userId);

        return policy == null ? null : MapToDto(policy);
    }

    public async Task<InsurancePolicyDto> CreateAsync(
        CreateInsurancePolicyDto dto,
        Guid userId)
    {
        var policy = new InsurancePolicy
        {
            Id = Guid.NewGuid(),
            FileName = dto.FileName,
            FilePath = dto.FilePath,
            ContentType = dto.ContentType,
            UserId = userId
        };

        var createdPolicy = await _policyRepository.CreateAsync(policy);

        return MapToDto(createdPolicy);
    }

    public async Task<InsurancePolicyDto?> UpdateAsync(
        Guid id,
        Guid userId,
        UpdateInsurancePolicyDto dto)
    {
        var policy = new InsurancePolicy
        {
            Id = id,
            UserId = userId,
            FileName = dto.FileName,
            FilePath = dto.FilePath,
            ContentType = dto.ContentType
        };

        var updatedPolicy = await _policyRepository.UpdateAsync(policy);

        return updatedPolicy == null ? null : MapToDto(updatedPolicy);
    }

    public async Task<bool> DeleteAsync(Guid id, Guid userId)
    {
        return await _policyRepository.DeleteAsync(id, userId);
    }

    private static InsurancePolicyDto MapToDto(InsurancePolicy policy)
    {
        return new InsurancePolicyDto
        {
            Id = policy.Id,
            FileName = policy.FileName,
            FilePath = policy.FilePath,
            ContentType = policy.ContentType,
            UploadedAt = policy.UploadedAt,
            UserId = policy.UserId
        };
    }
}
