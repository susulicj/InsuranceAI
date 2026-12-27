namespace InsuranceAI.Application.Interfaces;

public interface IDocumentEmbeddingService
{
    Task GenerateEmbeddingsAsync(Guid policyId, Guid userId);
}