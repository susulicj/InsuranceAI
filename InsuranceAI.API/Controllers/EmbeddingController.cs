using InsuranceAI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InsuranceAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class EmbeddingController : ControllerBase
{
    private readonly IDocumentEmbeddingService _documentEmbeddingService;

    public EmbeddingController(
        IDocumentEmbeddingService documentEmbeddingService)
    {
        _documentEmbeddingService = documentEmbeddingService;
    }

    [HttpPost("{policyId:guid}/generate")]
    public async Task<IActionResult> GenerateEmbeddings(Guid policyId)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        await _documentEmbeddingService.GenerateEmbeddingsAsync(
            policyId,
            userId);

        return Ok(new
        {
            message = "Embeddings generated successfully."
        });
    }
}