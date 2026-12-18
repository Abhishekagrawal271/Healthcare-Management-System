using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services;

public class LeaveService
{
    private readonly ILeaveRepository _leaveRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IAttendanceRepository _attendanceRepository;

    public LeaveService(
        ILeaveRepository leaveRepository,
        IEmployeeRepository employeeRepository,
        IAttendanceRepository attendanceRepository)
    {
        _leaveRepository = leaveRepository;
        _employeeRepository = employeeRepository;
        _attendanceRepository = attendanceRepository;
    }

    public async Task<List<LeaveRequestDto>> GetAllAsync()
    {
        var list = await _leaveRepository.GetAllAsync();
        return list.Select(MapToDto).ToList();
    }

    public async Task<(LeaveRequestDto? Created, string? Error)> CreateAsync(CreateLeaveRequestDto dto)
    {
        var emp = await _employeeRepository.GetByIdAsync(dto.EmployeeId);
        if (emp == null) return (null, "Employee not found.");

        if (!DateTime.TryParse(dto.FromDate, out var from) || !DateTime.TryParse(dto.ToDate, out var to))
            return (null, "Please enter valid From and To dates.");

        if (to < from)
            return (null, "To date cannot be earlier than From date.");

        var leave = new LeaveRequest
        {
            EmployeeId = emp.Id,
            LeaveType = dto.LeaveType.Trim(),
            FromDate = from.Date,
            ToDate = to.Date,
            Reason = dto.Reason.Trim(),
            Status = "Pending",
            CreatedAt = DateTime.UtcNow
        };

        var saved = await _leaveRepository.AddAsync(leave);
        saved.Employee = emp;
        return (MapToDto(saved), null);
    }

    public async Task<LeaveRequestDto?> DecideAsync(int id, bool approve)
    {
        var leave = await _leaveRepository.GetByIdAsync(id);
        if (leave == null) return null;

        leave.Status = approve ? "Approved" : "Rejected";
        await _leaveRepository.UpdateAsync(leave);

        if (approve)
        {
            string statusToMark = leave.LeaveType.Equals("Unpaid", StringComparison.OrdinalIgnoreCase) ? "A" : "L";
            for (var d = leave.FromDate.Date; d <= leave.ToDate.Date; d = d.AddDays(1))
            {
                var dateStr = d.ToString("yyyy-MM-dd");
                if (d.DayOfWeek != DayOfWeek.Sunday && !HrmsCalendarHelper.Holidays.ContainsKey(dateStr))
                {
                    await _attendanceRepository.UpsertAsync(new AttendanceRecord
                    {
                        EmployeeId = leave.EmployeeId,
                        Date = d,
                        Status = statusToMark,
                        InTime = null,
                        OutTime = null,
                        HoursWorked = 0,
                        IsLate = false,
                        IsManual = true
                    });
                }
            }
        }

        return MapToDto(leave);
    }

    private static LeaveRequestDto MapToDto(LeaveRequest l) => new()
    {
        Id = l.Id,
        EmployeeId = l.EmployeeId,
        EmpCode = l.Employee?.EmpCode ?? "",
        EmployeeName = l.Employee?.FullName ?? "Unknown",
        Department = l.Employee?.Department ?? "",
        LeaveType = l.LeaveType,
        FromDate = l.FromDate.ToString("yyyy-MM-dd"),
        ToDate = l.ToDate.ToString("yyyy-MM-dd"),
        Reason = l.Reason,
        Status = l.Status
    };
}
