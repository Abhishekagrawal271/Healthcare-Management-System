using System.Security.Claims;
using HealthCare.Application.DTOs;
using HealthCare.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "FrontDesk,Doctor,Admin")]
public class PreAuthorizationsController : ControllerBase
{
    private readonly PreAuthorizationService _preAuthService;

    public PreAuthorizationsController(PreAuthorizationService preAuthService)
    {
        _preAuthService = preAuthService;
    }

    [HttpGet]
    public async Task<ActionResult<List<PreAuthDto>>> GetAll([FromQuery] string? status)
    {
        return Ok(await _preAuthService.GetAllAsync(status));
    }

    [HttpPost]
    [Authorize(Roles = "FrontDesk,Admin")]
    public async Task<ActionResult<PreAuthDto>> Create([FromBody] PreAuthCreateDto dto)
    {
        var submittedBy = User.FindFirstValue(ClaimTypes.Name) ?? "Front Desk Staff";
        var created = await _preAuthService.CreateAsync(dto, submittedBy);

        if (created == null)
        {
            return BadRequest(new { message = "Selected patient was not found." });
        }

        return CreatedAtAction(nameof(GetAll), new { id = created.Id }, created);
    }
}
