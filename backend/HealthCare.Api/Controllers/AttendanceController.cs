using HealthCare.Application.DTOs;
using HealthCare.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class AttendanceController : ControllerBase
{
    private readonly AttendanceService _attendanceService;

    public AttendanceController(AttendanceService attendanceService)
    {
        _attendanceService = attendanceService;
    }

    [HttpGet]
    public async Task<ActionResult<AttendanceGridDto>> GetMonthly(
        [FromQuery] string month = "2026-12",
        [FromQuery] string? dept = "All",
        [FromQuery] string? search = null)
    {
        return Ok(await _attendanceService.GetMonthlyGridAsync(month, dept, search));
    }

    [HttpPut("cell")]
    public async Task<IActionResult> UpdateCell([FromBody] UpdateAttendanceCellDto dto)
    {
        var (ok, message) = await _attendanceService.UpdateCellAsync(dto);
        if (!ok) return BadRequest(new { message });
        return Ok(new { message });
    }

    [HttpPost("upload")]
    public async Task<ActionResult<BulkUploadResultDto>> BulkUpload([FromBody] BulkAttendanceUploadDto dto)
    {
        return Ok(await _attendanceService.BulkUploadAsync(dto));
    }
}
