using HealthCare.Application.DTOs;
using HealthCare.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/hrms")]
[Authorize(Roles = "Admin,Doctor,FrontDesk")]
public class HrmsDashboardController : ControllerBase
{
    private readonly AttendanceService _attendanceService;

    public HrmsDashboardController(AttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    [HttpGet("dashboard")]
    public async Task<ActionResult<HrmsDashboardDto>> GetDashboard([FromQuery] string payMonth = "2026-11")
    {
        return Ok(await _attendanceService.GetDashboardAsync(payMonth));
    }

    [HttpPost("punch")]
    public async Task<IActionResult> Punch([FromBody] PunchRequestDto dto)
    {
        var (ok, message) = await _attendanceService.PunchAsync(dto.Action);
        if (!ok) return BadRequest(new { message });
        return Ok(new { message });
    }
}
