
using InsuranceAI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InsuranceAI.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DocumentController : ControllerBase
{
    private readonly IDocumentService _documentService;
    private readonly IDocumentChunkingService _documentChunkingService;

    private const long MaxFileSize = 10 * 1024 * 1024; // 10 MB

    public DocumentController(
        IDocumentService documentService,
        IDocumentChunkingService documentChunkingService)
    {
        _documentService = documentService;
        _documentChunkingService = documentChunkingService;
    }

    [HttpPost("upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload(
        IFormFile file,
        CancellationToken cancellationToken)
    {
        if (file == null || file.Length == 0)
        {
            return BadRequest(new
            {
                message = "No file was uploaded."
            });
        }

        if (file.Length > MaxFileSize)
        {
            return BadRequest(new
            {
                message = "File size cannot exceed 10 MB."
            });
        }

        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
        {
            return Unauthorized();
        }

        try
        {
            await using var stream = file.OpenReadStream();

            var result = await _documentService.UploadAsync(
                stream,
                file.FileName,
                file.ContentType,
                userId,
                cancellationToken);

            return Ok(result);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new
            {
                message = ex.Message
            });
        }
    }

    [HttpPost("{policyId:guid}/chunks")]
    public async Task<IActionResult> GenerateChunks(Guid policyId)
    {
        var userIdValue = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userIdValue, out var userId))
            return Unauthorized();

        try
        {
            await _documentChunkingService.GenerateChunksAsync(
                policyId,
                userId);

            return Ok(new
            {
                message = "Document chunks generated successfully."
            });
        }
        catch (KeyNotFoundException)
        {
            return NotFound(new
            {
                message = "Policy not found."
            });
        }
    }
}
