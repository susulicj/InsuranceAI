using System.Security.Claims;
using InsuranceAI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class VectorSearchController : ControllerBase
{
    private readonly IVectorSearchService _vectorSearchService;

    public VectorSearchController(
        IVectorSearchService vectorSearchService)
    {
        _vectorSearchService = vectorSearchService;
    }

    [HttpPost("{policyId:guid}")]
    public async Task<IActionResult> Search(
        Guid policyId,
        [FromBody] VectorSearchRequest request)
    {
        var userId = Guid.Parse(
            User.FindFirstValue(ClaimTypes.NameIdentifier)!);

        var results = await _vectorSearchService.SearchAsync(
            policyId,
            userId,
            request.Question,
            request.TopK);

        return Ok(results);
    }
}

public class VectorSearchRequest
{
    public string Question { get; set; } = string.Empty;

    public int TopK { get; set; } = 3;
}