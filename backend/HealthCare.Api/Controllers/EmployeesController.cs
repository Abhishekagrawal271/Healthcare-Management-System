using HealthCare.Application.DTOs;
using HealthCare.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HealthCare.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Doctor,FrontDesk")]
public class EmployeesController : ControllerBase
{
    private readonly EmployeeService _employeeService;

    public EmployeesController(EmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    [HttpGet]
    public async Task<ActionResult<List<EmployeeDto>>> GetAll()
    {
        return Ok(await _employeeService.GetAllAsync());
    }

    [HttpPost]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeDto>> Create([FromBody] EmployeeSaveDto dto)
    {
        var created = await _employeeService.CreateAsync(dto);
        return Ok(created);
    }

    [HttpPost("ai-agent")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeAiAgentResponse>> RunAiAgent([FromBody] EmployeeAiAgentRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest(new { message = "Please enter a message for the AI Registration Agent." });
        }

        return Ok(await _employeeService.RunAiAgentAsync(request.Message, request.CurrentDraft));
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<EmployeeDto>> Update(int id, [FromBody] EmployeeSaveDto dto)
    {
        var updated = await _employeeService.UpdateAsync(id, dto);
        if (updated == null) return NotFound(new { message = "Employee not found." });
        return Ok(updated);
    }
}
