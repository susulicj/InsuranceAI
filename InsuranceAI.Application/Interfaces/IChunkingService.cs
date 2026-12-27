using InsuranceAI.Domain.Entities;

namespace InsuranceAI.Application.Interfaces;

public interface IChunkingService
{
    List<string> SplitIntoChunks(
        string text,
        int chunkSize = 1200,
        int overlap = 200);
    
       List<DocumentChunk> CreateChunks(
        IEnumerable<DocumentPage> pages,
        Guid insurancePolicyId);
}
