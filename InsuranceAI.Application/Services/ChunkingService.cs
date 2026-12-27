
using InsuranceAI.Application.Interfaces;
using InsuranceAI.Domain.Entities;

namespace InsuranceAI.Application.Services;

public class ChunkingService : IChunkingService
{
    public List<string> SplitIntoChunks(
        string text,
        int chunkSize = 1200,
        int overlap = 200)
    {
        if (string.IsNullOrWhiteSpace(text))
            return new List<string>();

        if (chunkSize <= 0)
            throw new ArgumentException(
                "Chunk size must be greater than zero.",
                nameof(chunkSize));

        if (overlap < 0 || overlap >= chunkSize)
            throw new ArgumentException(
                "Overlap must be non-negative and smaller than chunk size.",
                nameof(overlap));

        var chunks = new List<string>();
        var step = chunkSize - overlap;

        for (int start = 0; start < text.Length; start += step)
        {
            var length = Math.Min(chunkSize, text.Length - start);
            chunks.Add(text.Substring(start, length));
        }

        return chunks;
    }

    public List<DocumentChunk> CreateChunks(
        IEnumerable<DocumentPage> pages,
        Guid insurancePolicyId)
    {
        var result = new List<DocumentChunk>();
        var chunkIndex = 0;

        foreach (var page in pages.OrderBy(p => p.PageNumber))
        {
            var pageChunks = SplitIntoChunks(page.Text);

            foreach (var content in pageChunks)
            {
                result.Add(new DocumentChunk
                {
                    Id = Guid.NewGuid(),
                    Content = content,
                    ChunkIndex = chunkIndex++,
                    PageNumber = page.PageNumber,
                    InsurancePolicyId = insurancePolicyId
                });
            }
        }

        return result;
    }
}
