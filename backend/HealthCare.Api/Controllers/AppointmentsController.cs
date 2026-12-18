using System.Security.Claims;
using HealthCare.Application.DTOs;
using HealthCare.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class AppointmentsController : ControllerBase
{
    private readonly AppointmentService _appointmentService;

    public AppointmentsController(AppointmentService appointmentService)
    {
        _appointmentService = appointmentService;
    }

    [HttpGet("doctor-dashboard")]
    [Authorize(Roles = "Doctor,Admin")]
    public async Task<ActionResult<DoctorDashboardDto>> GetDoctorDashboard()
    {
        return Ok(await _appointmentService.GetDoctorDashboardAsync());
    }

    [HttpGet("patient-portal")]
    [Authorize(Roles = "Patient")]
    public async Task<ActionResult<PatientPortalDto>> GetPatientPortal()
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
        var name = User.FindFirstValue(ClaimTypes.Name) ?? "";
        return Ok(await _appointmentService.GetPatientPortalAsync(email, name));
    }

    [HttpPut("patient-profile")]
    [Authorize(Roles = "Patient")]
    public async Task<ActionResult<PatientDto>> UpdatePatientProfile([FromBody] PatientSelfUpdateDto dto)
    {
        var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
        var name = User.FindFirstValue(ClaimTypes.Name) ?? "";
        var updated = await _appointmentService.UpdateMyProfileAsync(email, name, dto);
        if (updated == null) return NotFound(new { message = "Patient profile not found." });
        return Ok(updated);
    }

    [HttpPost]
    [Authorize(Roles = "Patient,Doctor,FrontDesk,Admin")]
    public async Task<ActionResult<AppointmentDto>> Create([FromBody] AppointmentCreateDto dto)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "";
        var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
        var name = User.FindFirstValue(ClaimTypes.Name) ?? "";

        var (created, error) = await _appointmentService.CreateAsync(dto, role, email, name);
        if (error != null) return BadRequest(new { message = error });
        return Ok(created);
    }

    [HttpPatch("{id:int}/consult")]
    [Authorize(Roles = "Doctor,Admin")]
    public async Task<ActionResult<AppointmentDto>> Consult(int id, [FromBody] AppointmentConsultDto dto)
    {
        var updated = await _appointmentService.ConsultAsync(id, dto);
        if (updated == null) return NotFound(new { message = "Appointment not found." });
        return Ok(updated);
    }

    [HttpPatch("{id:int}/cancel")]
    [Authorize(Roles = "Patient,Doctor,FrontDesk,Admin")]
    public async Task<IActionResult> Cancel(int id)
    {
        var role = User.FindFirstValue(ClaimTypes.Role) ?? "";
        var email = User.FindFirstValue(ClaimTypes.Email) ?? "";
        var name = User.FindFirstValue(ClaimTypes.Name) ?? "";

        var (ok, message) = await _appointmentService.CancelAsync(id, role, email, name);
        if (!ok) return BadRequest(new { message });
        return Ok(new { message });
    }
}
