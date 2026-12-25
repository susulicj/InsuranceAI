
using InsuranceAI.Application.DTOs.InsurancePolicy;
using InsuranceAI.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace InsuranceAI.API.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class PolicyController : ControllerBase
{
    private readonly IPolicyService _policyService;

    public PolicyController(IPolicyService policyService)
    {
        _policyService = policyService;
    }

    private Guid GetCurrentUserId()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.Parse(userId!);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var userId = GetCurrentUserId();
        var policies = await _policyService.GetAllAsync(userId);

        return Ok(policies);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var userId = GetCurrentUserId();
        var policy = await _policyService.GetByIdAsync(id, userId);

        if (policy == null)
            return NotFound();

        return Ok(policy);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateInsurancePolicyDto dto)
    {
        var userId = GetCurrentUserId();
        var policy = await _policyService.CreateAsync(dto, userId);

        return CreatedAtAction(
            nameof(GetById),
            new { id = policy.Id },
            policy);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        UpdateInsurancePolicyDto dto)
    {
        var userId = GetCurrentUserId();
        var policy = await _policyService.UpdateAsync(id, userId, dto);

        if (policy == null)
            return NotFound();

        return Ok(policy);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var userId = GetCurrentUserId();
        var deleted = await _policyService.DeleteAsync(id, userId);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
