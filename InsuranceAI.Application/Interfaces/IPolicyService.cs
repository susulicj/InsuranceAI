
using InsuranceAI.Application.DTOs.InsurancePolicy;

namespace InsuranceAI.Application.Interfaces;

public interface IPolicyService
{
    Task<IEnumerable<InsurancePolicyDto>> GetAllAsync(Guid userId);

    Task<InsurancePolicyDto?> GetByIdAsync(Guid id, Guid userId);

    Task<InsurancePolicyDto> CreateAsync(
        CreateInsurancePolicyDto dto,
        Guid userId);

    Task<InsurancePolicyDto?> UpdateAsync(
        Guid id,
        Guid userId,
        UpdateInsurancePolicyDto dto);

    Task<bool> DeleteAsync(Guid id, Guid userId);
}
