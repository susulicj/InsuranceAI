
namespace InsuranceAI.Application.DTOs.InsurancePolicy;

public class InsurancePolicyDto
{
    public Guid Id { get; set; }

    public string FileName { get; set; } = string.Empty;

    public string FilePath { get; set; } = string.Empty;

    public string ContentType { get; set; } = string.Empty;

    public DateTime UploadedAt { get; set; }

    public Guid UserId { get; set; }
}
