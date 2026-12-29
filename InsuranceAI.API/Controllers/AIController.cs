using InsuranceAI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AIController : ControllerBase
{
    private readonly IAIService _aiService;

    public AIController(IAIService aiService)
    {
        _aiService = aiService;
    }

    [HttpPost("test")]
    public async Task<IActionResult> Test([FromBody] string prompt)
    {
        var response = await _aiService.GenerateResponseAsync(prompt);

        return Ok(new { response });
    }
}