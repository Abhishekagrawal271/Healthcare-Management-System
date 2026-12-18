using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services;

public class EmployeeService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IAiRegistrationService _aiService;

    public EmployeeService(IEmployeeRepository employeeRepository, IAiRegistrationService aiService)
    {
        _employeeRepository = employeeRepository;
        _aiService = aiService;
    }

    public Task<EmployeeAiAgentResponse> RunAiAgentAsync(string message, EmployeeAiDraftDto? currentDraft = null)
        => _aiService.RunEmployeeAgentAsync(message, currentDraft);

    public async Task<List<EmployeeDto>> GetAllAsync()
    {
        var employees = await _employeeRepository.GetAllAsync();
        return employees.Select(MapToDto).ToList();
    }

    public async Task<EmployeeDto> CreateAsync(EmployeeSaveDto dto)
    {
        var count = await _employeeRepository.CountAsync();
        var employee = new Employee
        {
            EmpCode = $"E{101 + count}",
            FullName = dto.FullName.Trim(),
            Department = dto.Department.Trim(),
            RoleTitle = dto.RoleTitle.Trim(),
            Shift = dto.Shift == "Night" ? "Night" : "Day",
            MonthlyGross = dto.MonthlyGross,
            CreatedAt = DateTime.UtcNow
        };

        var saved = await _employeeRepository.AddAsync(employee);
        return MapToDto(saved);
    }

    public async Task<EmployeeDto?> UpdateAsync(int id, EmployeeSaveDto dto)
    {
        var employee = await _employeeRepository.GetByIdAsync(id);
        if (employee == null) return null;

        employee.FullName = dto.FullName.Trim();
        employee.Department = dto.Department.Trim();
        employee.RoleTitle = dto.RoleTitle.Trim();
        employee.Shift = dto.Shift == "Night" ? "Night" : "Day";
        employee.MonthlyGross = dto.MonthlyGross;

        var updated = await _employeeRepository.UpdateAsync(employee);
        return MapToDto(updated);
    }

    private static EmployeeDto MapToDto(Employee e) => new()
    {
        Id = e.Id,
        EmpCode = e.EmpCode,
        FullName = e.FullName,
        Department = e.Department,
        RoleTitle = e.RoleTitle,
        Shift = e.Shift,
        MonthlyGross = e.MonthlyGross
    };
}
