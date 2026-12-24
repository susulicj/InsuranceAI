
using InsuranceAI.Application.DTOs.InsurancePolicy;
using InsuranceAI.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace InsuranceAI.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PolicyController : ControllerBase
{
    private readonly IPolicyService _policyService;

    public PolicyController(IPolicyService policyService)
    {
        _policyService = policyService;
    }

    [HttpGet("user/{userId:guid}")]
    public async Task<IActionResult> GetAll(Guid userId)
    {
        var policies = await _policyService.GetAllAsync(userId);

        return Ok(policies);
    }

    [HttpGet("{id:guid}/user/{userId:guid}")]
    public async Task<IActionResult> GetById(Guid id, Guid userId)
    {
        var policy = await _policyService.GetByIdAsync(id, userId);

        if (policy == null)
            return NotFound();

        return Ok(policy);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateInsurancePolicyDto dto)
    {
        var policy = await _policyService.CreateAsync(dto);

        return CreatedAtAction(
            nameof(GetById),
            new { id = policy.Id, userId = policy.UserId },
            policy);
    }

    [HttpPut("{id:guid}/user/{userId:guid}")]
    public async Task<IActionResult> Update(
        Guid id,
        Guid userId,
        UpdateInsurancePolicyDto dto)
    {
        var policy = await _policyService.UpdateAsync(id, userId, dto);

        if (policy == null)
            return NotFound();

        return Ok(policy);
    }

    [HttpDelete("{id:guid}/user/{userId:guid}")]
    public async Task<IActionResult> Delete(Guid id, Guid userId)
    {
        var deleted = await _policyService.DeleteAsync(id, userId);

        if (!deleted)
            return NotFound();

        return NoContent();
    }
}
