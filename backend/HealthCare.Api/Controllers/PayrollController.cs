using HealthCare.Application.DTOs;
using HealthCare.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin")]
public class PayrollController : ControllerBase
{
    private readonly PayrollService _payrollService;

    public PayrollController(PayrollService payrollService)
    {
        _payrollService = payrollService;
    }

    [HttpGet]
    public async Task<ActionResult<MonthlyPayrollDto>> GetMonthly([FromQuery] string month = "2026-11")
    {
        return Ok(await _payrollService.GetMonthlyPayrollAsync(month));
    }

    [HttpPatch("{month}/status")]
    public async Task<IActionResult> UpdateStatus(string month, [FromBody] Dictionary<string, string> body)
    {
        var nextStatus = body.TryGetValue("status", out var s) ? s : "";
        var (ok, message, status) = await _payrollService.UpdateRunStatusAsync(month, nextStatus);
        if (!ok) return BadRequest(new { message });
        return Ok(new { message, status });
    }

    [HttpGet("settings")]
    public async Task<ActionResult<PayrollSettingDto>> GetSettings()
    {
        return Ok(await _payrollService.GetSettingsAsync());
    }

    [HttpPut("settings")]
    public async Task<ActionResult<PayrollSettingDto>> SaveSettings([FromBody] PayrollSettingDto dto)
    {
        return Ok(await _payrollService.SaveSettingsAsync(dto));
    }

    [HttpPost("settings/reset")]
    public async Task<ActionResult<PayrollSettingDto>> ResetSettings()
    {
        return Ok(await _payrollService.ResetSettingsAsync());
    }

    [HttpPost("components")]
    public async Task<ActionResult<SalaryComponentDto>> AddComponent([FromBody] CreateSalaryComponentDto dto)
    {
        return Ok(await _payrollService.AddComponentAsync(dto));
    }

    [HttpDelete("components/{id:int}")]
    public async Task<IActionResult> DeleteComponent(int id)
    {
        var deleted = await _payrollService.DeleteComponentAsync(id);
        if (!deleted) return NotFound(new { message = "Component not found." });
        return NoContent();
    }
}
