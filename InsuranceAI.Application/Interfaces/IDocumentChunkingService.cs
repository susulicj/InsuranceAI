namespace InsuranceAI.Application.Interfaces;

public interface IDocumentChunkingService
{
    Task GenerateChunksAsync(Guid policyId, Guid userId);
}