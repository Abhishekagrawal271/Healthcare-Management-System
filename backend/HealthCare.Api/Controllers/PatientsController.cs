using HealthCare.Application.DTOs;
using HealthCare.Application.Services;
using HealthCare.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "FrontDesk,Doctor,Admin")]
public class PatientsController : ControllerBase
{
    private readonly PatientService _patientService;

    public PatientsController(PatientService patientService)
    {
        _patientService = patientService;
    }

    [HttpGet]
    public async Task<ActionResult<List<Patient>>> GetPatients([FromQuery] string? search)
    {
        return Ok(await _patientService.GetAllAsync(search));
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Patient>> GetPatient(int id)
    {
        var patient = await _patientService.GetByIdAsync(id);
        if (patient == null) return NotFound(new { message = "Patient not found." });
        return Ok(patient);
    }

    [HttpPost]
    [Authorize(Roles = "FrontDesk,Admin")]
    public async Task<ActionResult<Patient>> CreatePatient([FromBody] PatientCreateDto dto)
    {
        var patient = await _patientService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetPatient), new { id = patient.Id }, patient);
    }

    [HttpPost("ai-extract")]
    [Authorize(Roles = "FrontDesk,Admin")]
    public async Task<ActionResult<AiExtractResponse>> ExtractWithAi([FromBody] AiExtractRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.RawText))
        {
            return BadRequest(new { message = "Please provide intake text to extract." });
        }

        return Ok(await _patientService.ExtractWithAiAsync(request.RawText));
    }

    [HttpPost("ai-agent")]
    [Authorize(Roles = "FrontDesk,Admin")]
    public async Task<ActionResult<PatientAiAgentResponse>> RunAiAgent([FromBody] PatientAiAgentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { message = "Please enter a message for the AI Registration Agent." });
        }

        return Ok(await _patientService.RunAiAgentAsync(request.Message, request.CurrentDraft));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "FrontDesk,Admin")]
    public async Task<ActionResult<Patient>> UpdatePatient(int id, [FromBody] PatientUpdateDto dto)
    {
        var patient = await _patientService.UpdateAsync(id, dto);
        if (patient == null) return NotFound(new { message = "Patient not found." });
        return Ok(patient);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "FrontDesk,Admin")]
    public async Task<IActionResult> DeletePatient(int id)
    {
        var deleted = await _patientService.DeleteAsync(id);
        if (!deleted) return NotFound(new { message = "Patient not found." });
        return NoContent();
    }
}
