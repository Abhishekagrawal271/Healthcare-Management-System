using HealthCare.Application.DTOs;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services;

/// <summary>
/// Shared calendar rules and attendance day computation matching the HRMS prototype.
/// </summary>
public static class HrmsCalendarHelper
{
    public static readonly DateTime ReferenceToday = new(2026, 12, 8);

    public static readonly Dictionary<string, string> Holidays = new()
    {
        ["2026-10-02"] = "Gandhi Jayanti",
        ["2026-10-20"] = "Dussehra",
        ["2026-11-08"] = "Diwali",
        ["2026-12-25"] = "Christmas"
    };

    public static (int Year, int Month) ParseMonthKey(string monthKey)
    {
        var parts = monthKey.Split('-');
        if (parts.Length == 2 && int.TryParse(parts[0], out var y) && int.TryParse(parts[1], out var m))
        {
            return (y, m);
        }
        return (2026, 12);
    }

    public static EmployeeAttendanceRowDto BuildEmployeeMonthRow(
        Employee employee,
        string monthKey,
        IEnumerable<AttendanceRecord> storedRecords,
        double otAfterHours)
    {
        var (year, month) = ParseMonthKey(monthKey);
        var daysInMonth = DateTime.DaysInMonth(year, month);

        var byDate = storedRecords
            .Where(r => r.EmployeeId == employee.Id && r.Date.Year == year && r.Date.Month == month)
            .ToDictionary(r => r.Date.Date, r => r);

        var row = new EmployeeAttendanceRowDto
        {
            Employee = new EmployeeDto
            {
                Id = employee.Id,
                EmpCode = employee.EmpCode,
                FullName = employee.FullName,
                Department = employee.Department,
                RoleTitle = employee.RoleTitle,
                Shift = employee.Shift,
                MonthlyGross = employee.MonthlyGross
            },
            TotalDaysInMonth = daysInMonth
        };

        for (int day = 1; day <= daysInMonth; day++)
        {
            var date = new DateTime(year, month, day);
            var dateStr = date.ToString("yyyy-MM-dd");
            var dayDto = ResolveDay(employee, date, dateStr, byDate.GetValueOrDefault(date));
            row.Days.Add(dayDto);

            switch (dayDto.Status)
            {
                case "P":
                    row.PresentCount++;
                    row.OvertimeHours += Math.Max(0, dayDto.HoursWorked - otAfterHours);
                    if (employee.Shift == "Night") row.NightShifts++;
                    break;
                case "H":
                    row.HalfDayCount++;
                    break;
                case "L":
                    row.LeaveCount++;
                    break;
                case "A":
                    row.AbsentCount++;
                    break;
            }

            if (dayDto.IsLate) row.LateCount++;
        }

        row.OvertimeHours = Math.Round(row.OvertimeHours, 1);
        row.LopDays = row.AbsentCount + row.HalfDayCount * 0.5;
        row.PaidDays = daysInMonth - row.LopDays;
        return row;
    }

    public static AttendanceDayDto ResolveDay(Employee emp, DateTime date, string dateStr, AttendanceRecord? stored)
    {
        if (date.DayOfWeek == DayOfWeek.Sunday)
        {
            return new AttendanceDayDto { Date = dateStr, Status = "WO" };
        }

        if (Holidays.TryGetValue(dateStr, out var holidayName))
        {
            return new AttendanceDayDto { Date = dateStr, Status = "HO", HolidayName = holidayName };
        }

        if (date.Date > ReferenceToday)
        {
            return new AttendanceDayDto { Date = dateStr, Status = "F" };
        }

        if (stored != null)
        {
            return new AttendanceDayDto
            {
                Date = dateStr,
                Status = stored.Status,
                InTime = stored.InTime,
                OutTime = stored.OutTime,
                HoursWorked = stored.HoursWorked,
                IsLate = stored.IsLate,
                IsManual = stored.IsManual
            };
        }

        // Default fallback for newly added employees before explicit attendance records exist
        double defaultIn = emp.Shift == "Night" ? 20.0 : 9.0;
        return new AttendanceDayDto
        {
            Date = dateStr,
            Status = "P",
            InTime = defaultIn,
            OutTime = (defaultIn + 9.0) % 24.0,
            HoursWorked = 9.0,
            IsLate = false,
            IsManual = false
        };
    }
}
