using HealthCare.Application.DTOs;
using HealthCare.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Doctor,FrontDesk")]
public class LeaveRequestsController : ControllerBase
{
    private readonly LeaveService _leaveService;

    public LeaveRequestsController(LeaveService leaveService)
    {
        _leaveService = leaveService;
    }

    [HttpGet]
    public async Task<ActionResult<List<LeaveRequestDto>>> GetAll()
    {
        return Ok(await _leaveService.GetAllAsync());
    }

    [HttpPost]
    public async Task<ActionResult<LeaveRequestDto>> Create([FromBody] CreateLeaveRequestDto dto)
    {
        var (created, error) = await _leaveService.CreateAsync(dto);
        if (error != null) return BadRequest(new { message = error });
        return Ok(created);
    }

    [HttpPatch("{id:int}/decision")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<LeaveRequestDto>> Decide(int id, [FromBody] LeaveDecisionDto dto)
    {
        var updated = await _leaveService.DecideAsync(id, dto.Approve);
        if (updated == null) return NotFound(new { message = "Leave request not found." });
        return Ok(updated);
    }
}
