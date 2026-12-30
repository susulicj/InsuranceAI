using InsuranceAI.Application.DTOs.AI.RAG;

namespace InsuranceAI.Application.Interfaces;

public interface IRagService
{
    Task<RagResponseDto> AskQuestionAsync(
        Guid policyId,
        Guid userId,
        string question);
}