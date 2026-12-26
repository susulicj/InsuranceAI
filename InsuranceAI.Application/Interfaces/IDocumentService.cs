namespace InsuranceAI.Application.Interfaces;

public interface IDocumentService
{
    Task<InsuranceAI.Application.DTOs.InsurancePolicy.InsurancePolicyDto> UploadAsync(
        Stream fileStream,
        string fileName,
        string contentType,
        Guid userId,
        CancellationToken cancellationToken = default);
}