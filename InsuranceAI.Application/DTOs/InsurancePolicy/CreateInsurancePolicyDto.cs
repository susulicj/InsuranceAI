
namespace InsuranceAI.Application.DTOs.InsurancePolicy;

public class CreateInsurancePolicyDto
{
    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public Guid UserId { get; set; }
}
