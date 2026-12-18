using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services;

public class AttendanceService
{
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IAttendanceRepository _attendanceRepository;
    private readonly ILeaveRepository _leaveRepository;
    private readonly IPayrollRepository _payrollRepository;

    private static readonly Dictionary<string, string> StatusAliases = new(StringComparer.OrdinalIgnoreCase)
    {
        ["p"] = "P", ["present"] = "P",
        ["a"] = "A", ["absent"] = "A",
        ["h"] = "H", ["half"] = "H", ["half day"] = "H", ["halfday"] = "H",
        ["l"] = "L", ["leave"] = "L", ["paid leave"] = "L", ["pl"] = "L", ["cl"] = "L", ["sl"] = "L", ["el"] = "L"
    };

    public AttendanceService(
        IEmployeeRepository employeeRepository,
        IAttendanceRepository attendanceRepository,
        ILeaveRepository leaveRepository,
        IPayrollRepository payrollRepository)
    {
        _employeeRepository = employeeRepository;
        _attendanceRepository = attendanceRepository;
        _leaveRepository = leaveRepository;
        _payrollRepository = payrollRepository;
    }

    public async Task<HrmsDashboardDto> GetDashboardAsync(string payMonth = "2026-11")
    {
        var employees = await _employeeRepository.GetAllAsync();
        var todayRecords = await _attendanceRepository.GetByDateAsync(HrmsCalendarHelper.ReferenceToday);
        var byEmp = todayRecords.ToDictionary(r => r.EmployeeId, r => r);
        var todayStr = HrmsCalendarHelper.ReferenceToday.ToString("yyyy-MM-dd");

        var resolved = employees
            .Select(e => new
            {
                Emp = e,
                Day = HrmsCalendarHelper.ResolveDay(e, HrmsCalendarHelper.ReferenceToday, todayStr, byEmp.GetValueOrDefault(e.Id))
            })
            .ToList();

        var run = await _payrollRepository.GetOrCreateRunAsync(payMonth);
        var pendingLeaves = await _leaveRepository.CountPendingAsync();

        var deptStats = resolved
            .GroupBy(x => x.Emp.Department)
            .Select(g => new DepartmentAttendanceDto
            {
                Department = g.Key,
                PresentCount = g.Count(x => x.Day.Status is "P" or "H"),
                TotalCount = g.Count()
            })
            .ToList();

        var attention = resolved
            .Where(x => x.Day.Status == "A" || x.Day.IsLate)
            .Select(x => new AttentionItemDto
            {
                EmpCode = x.Emp.EmpCode,
                EmployeeName = x.Emp.FullName,
                Department = x.Emp.Department,
                Shift = x.Emp.Shift,
                StatusLabel = x.Day.Status == "A" ? "Absent" : $"Late {FormatTime(x.Day.InTime)}",
                Severity = x.Day.Status == "A" ? "bad" : "warn"
            })
            .ToList();

        var me = resolved.FirstOrDefault();

        return new HrmsDashboardDto
        {
            ReferenceDate = todayStr,
            PresentToday = resolved.Count(x => x.Day.Status is "P" or "H"),
            TotalEmployees = employees.Count,
            LateToday = resolved.Count(x => x.Day.IsLate),
            OnLeaveToday = resolved.Count(x => x.Day.Status == "L"),
            AbsentToday = resolved.Count(x => x.Day.Status == "A"),
            PendingLeaves = pendingLeaves,
            PayrollMonth = payMonth,
            PayrollStatus = run.Status,
            MyEmployee = me == null ? null : new EmployeeDto
            {
                Id = me.Emp.Id,
                EmpCode = me.Emp.EmpCode,
                FullName = me.Emp.FullName,
                Department = me.Emp.Department,
                RoleTitle = me.Emp.RoleTitle,
                Shift = me.Emp.Shift,
                MonthlyGross = me.Emp.MonthlyGross
            },
            MyTodayAttendance = me?.Day,
            DepartmentStats = deptStats,
            AttentionList = attention
        };
    }

    public async Task<AttendanceGridDto> GetMonthlyGridAsync(string monthKey, string? department = null, string? search = null)
    {
        var (year, month) = HrmsCalendarHelper.ParseMonthKey(monthKey);
        var employees = await _employeeRepository.GetAllAsync();
        var records = await _attendanceRepository.GetByMonthAsync(year, month);
        var settings = await _payrollRepository.GetSettingAsync();
        var run = await _payrollRepository.GetOrCreateRunAsync(monthKey);

        if (!string.IsNullOrWhiteSpace(department) && department != "All")
        {
            employees = employees.Where(e => e.Department.Equals(department, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            var q = search.Trim().ToLower();
            employees = employees.Where(e =>
                e.FullName.ToLower().Contains(q) || e.EmpCode.ToLower().Contains(q)).ToList();
        }

        var rows = employees
            .Select(e => HrmsCalendarHelper.BuildEmployeeMonthRow(e, monthKey, records, settings.OtAfterHours))
            .ToList();

        return new AttendanceGridDto
        {
            MonthKey = monthKey,
            PayrollStatus = run.Status,
            DaysInMonth = DateTime.DaysInMonth(year, month),
            Employees = rows
        };
    }

    public async Task<(bool Ok, string Message)> UpdateCellAsync(UpdateAttendanceCellDto dto)
    {
        if (!DateTime.TryParse(dto.Date, out var parsedDate))
            return (false, "Invalid date format.");

        var monthKey = parsedDate.ToString("yyyy-MM");
        var run = await _payrollRepository.GetOrCreateRunAsync(monthKey);
        if (run.Status != "draft")
            return (false, "Attendance is locked – unlock payroll to edit.");

        if (parsedDate.DayOfWeek == DayOfWeek.Sunday || HrmsCalendarHelper.Holidays.ContainsKey(parsedDate.ToString("yyyy-MM-dd")))
            return (false, "Cannot edit weekly off or holiday.");

        if (parsedDate.Date > HrmsCalendarHelper.ReferenceToday)
            return (false, "Cannot edit future dates.");

        var emp = await _employeeRepository.GetByIdAsync(dto.EmployeeId);
        if (emp == null) return (false, "Employee not found.");

        var status = dto.Status.ToUpper();
        if (status is not ("P" or "H" or "L" or "A"))
            return (false, "Status must be P, H, L, or A.");

        var record = BuildManualRecord(emp, parsedDate.Date, status);
        await _attendanceRepository.UpsertAsync(record);
        return (true, $"{emp.FullName} · {dto.Date} updated to {status}.");
    }

    public async Task<BulkUploadResultDto> BulkUploadAsync(BulkAttendanceUploadDto dto)
    {
        var result = new BulkUploadResultDto();

        foreach (var item in dto.Records)
        {
            var emp = await _employeeRepository.GetByCodeAsync(item.EmpCode.Trim());
            if (emp == null)
            {
                result.SkippedCount++;
                result.Errors.Add($"{item.EmpCode}: Unknown employee ID");
                continue;
            }

            if (!DateTime.TryParse(item.Date.Trim(), out var date))
            {
                result.SkippedCount++;
                result.Errors.Add($"{item.EmpCode} ({item.Date}): Invalid date");
                continue;
            }

            if (!StatusAliases.TryGetValue(item.Status.Trim(), out var normalizedStatus))
            {
                result.SkippedCount++;
                result.Errors.Add($"{item.EmpCode} ({item.Date}): Status must be P / A / H / L");
                continue;
            }

            var dateStr = date.ToString("yyyy-MM-dd");
            if (date.Date > HrmsCalendarHelper.ReferenceToday)
            {
                result.SkippedCount++;
                result.Errors.Add($"{item.EmpCode} ({dateStr}): Future date");
                continue;
            }

            var run = await _payrollRepository.GetOrCreateRunAsync(date.ToString("yyyy-MM"));
            if (run.Status != "draft")
            {
                result.SkippedCount++;
                result.Errors.Add($"{item.EmpCode} ({dateStr}): Month is locked for payroll");
                continue;
            }

            if (date.DayOfWeek == DayOfWeek.Sunday || HrmsCalendarHelper.Holidays.ContainsKey(dateStr))
            {
                result.SkippedCount++;
                result.Errors.Add($"{item.EmpCode} ({dateStr}): Weekly off / holiday – skipped");
                continue;
            }

            await _attendanceRepository.UpsertAsync(BuildManualRecord(emp, date.Date, normalizedStatus));
            result.AppliedCount++;
        }

        return result;
    }

    public async Task<(bool Ok, string Message)> PunchAsync(string action)
    {
        var employees = await _employeeRepository.GetAllAsync();
        var me = employees.FirstOrDefault();
        if (me == null) return (false, "No employee record found.");

        var today = HrmsCalendarHelper.ReferenceToday;
        var existing = await _attendanceRepository.GetByEmployeeAndDateAsync(me.Id, today);
        var now = DateTime.Now;
        double currentHour = Math.Round(now.Hour + now.Minute / 60.0, 2);

        if (action.Equals("in", StringComparison.OrdinalIgnoreCase))
        {
            await _attendanceRepository.UpsertAsync(new AttendanceRecord
            {
                EmployeeId = me.Id,
                Date = today,
                Status = "P",
                InTime = currentHour,
                OutTime = 18.0,
                HoursWorked = 9.0,
                IsLate = false,
                IsManual = true
            });
            return (true, $"Punched in at {now:HH:mm}");
        }

        double inTime = existing?.InTime ?? 9.0;
        double worked = Math.Max(1.0, Math.Round(currentHour - inTime, 1));
        await _attendanceRepository.UpsertAsync(new AttendanceRecord
        {
            EmployeeId = me.Id,
            Date = today,
            Status = "P",
            InTime = inTime,
            OutTime = currentHour,
            HoursWorked = worked,
            IsLate = existing?.IsLate ?? false,
            IsManual = true
        });
        return (true, $"Punched out at {now:HH:mm}");
    }

    private static AttendanceRecord BuildManualRecord(Employee emp, DateTime date, string status)
    {
        if (status == "P")
        {
            double inT = emp.Shift == "Night" ? 20.0 : 9.0;
            double outT = emp.Shift == "Night" ? 5.0 : 18.0;
            return new AttendanceRecord
            {
                EmployeeId = emp.Id,
                Date = date,
                Status = "P",
                InTime = inT,
                OutTime = outT,
                HoursWorked = 9.0,
                IsLate = false,
                IsManual = true
            };
        }

        return new AttendanceRecord
        {
            EmployeeId = emp.Id,
            Date = date,
            Status = status,
            InTime = null,
            OutTime = null,
            HoursWorked = status == "H" ? 4.5 : 0.0,
            IsLate = false,
            IsManual = true
        };
    }

    private static string FormatTime(double? decimalHours)
    {
        if (!decimalHours.HasValue) return "";
        int h = (int)Math.Floor(decimalHours.Value);
        int m = (int)Math.Round((decimalHours.Value - h) * 60);
        return $"{h:D2}:{m:D2}";
    }
}
