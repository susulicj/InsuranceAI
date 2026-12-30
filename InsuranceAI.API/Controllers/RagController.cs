using InsuranceAI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InsuranceAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class RagController : ControllerBase
{
    private readonly IRagService _ragService;

    public RagController(IRagService ragService)
    {
        _ragService = ragService;
    }

    [HttpPost("ask/{policyId:guid}")]
    public async Task<IActionResult> AskQuestion(
        Guid policyId,
        [FromBody] string question)
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);

        if (!Guid.TryParse(userId, out var parsedUserId))
            return Unauthorized();

        var response = await _ragService.AskQuestionAsync(
            policyId,
            parsedUserId,
            question);

        return Ok(response);
    }
}