using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services;

public class PayrollService
{
    private readonly IPayrollRepository _payrollRepository;
    private readonly IEmployeeRepository _employeeRepository;
    private readonly IAttendanceRepository _attendanceRepository;

    public PayrollService(
        IPayrollRepository payrollRepository,
        IEmployeeRepository employeeRepository,
        IAttendanceRepository attendanceRepository)
    {
        _payrollRepository = payrollRepository;
        _employeeRepository = employeeRepository;
        _attendanceRepository = attendanceRepository;
    }

    public async Task<PayrollSettingDto> GetSettingsAsync()
    {
        var s = await _payrollRepository.GetSettingAsync();
        var components = await _payrollRepository.GetComponentsAsync();
        return MapSettingsToDto(s, components);
    }

    public async Task<PayrollSettingDto> SaveSettingsAsync(PayrollSettingDto dto)
    {
        var existing = await _payrollRepository.GetSettingAsync();
        existing.BasicPercent = Math.Max(0, dto.BasicPercent);
        existing.HraPercent = Math.Max(0, dto.HraPercent);
        existing.OtAfterHours = Math.Max(0, dto.OtAfterHours);
        existing.OtMultiplier = Math.Max(0, dto.OtMultiplier);
        existing.NightAllowance = Math.Max(0, dto.NightAllowance);

        existing.PfEnabled = dto.PfEnabled;
        existing.PfPercent = Math.Max(0, dto.PfPercent);
        existing.PfCap = Math.Max(0, dto.PfCap);

        existing.EsiEnabled = dto.EsiEnabled;
        existing.EsiPercent = Math.Max(0, dto.EsiPercent);
        existing.EsiLimit = Math.Max(0, dto.EsiLimit);

        existing.PtEnabled = dto.PtEnabled;
        existing.PtAmount = Math.Max(0, dto.PtAmount);
        existing.PtMinEarnings = Math.Max(0, dto.PtMinEarnings);

        existing.TdsEnabled = dto.TdsEnabled;
        existing.StdDeduction = Math.Max(0, dto.StdDeduction);
        existing.CessPercent = Math.Max(0, dto.CessPercent);

        var saved = await _payrollRepository.SaveSettingAsync(existing);
        var components = await _payrollRepository.GetComponentsAsync();
        return MapSettingsToDto(saved, components);
    }

    public async Task<PayrollSettingDto> ResetSettingsAsync()
    {
        return await SaveSettingsAsync(new PayrollSettingDto());
    }

    public async Task<SalaryComponentDto> AddComponentAsync(CreateSalaryComponentDto dto)
    {
        var saved = await _payrollRepository.AddComponentAsync(new SalaryComponent
        {
            Name = dto.Name.Trim(),
            ComponentType = dto.ComponentType == "D" ? "D" : "E",
            CalcMode = dto.CalcMode == "pct" ? "pct" : "fix",
            Value = dto.Value
        });

        return new SalaryComponentDto
        {
            Id = saved.Id,
            Name = saved.Name,
            ComponentType = saved.ComponentType,
            CalcMode = saved.CalcMode,
            Value = saved.Value
        };
    }

    public Task<bool> DeleteComponentAsync(int id)
        => _payrollRepository.DeleteComponentAsync(id);

    public async Task<MonthlyPayrollDto> GetMonthlyPayrollAsync(string monthKey)
    {
        var (year, month) = HrmsCalendarHelper.ParseMonthKey(monthKey);
        var employees = await _employeeRepository.GetAllAsync();
        var records = await _attendanceRepository.GetByMonthAsync(year, month);
        var setting = await _payrollRepository.GetSettingAsync();
        var components = await _payrollRepository.GetComponentsAsync();
        var run = await _payrollRepository.GetOrCreateRunAsync(monthKey);

        var rows = employees.Select(emp =>
        {
            var att = HrmsCalendarHelper.BuildEmployeeMonthRow(emp, monthKey, records, setting.OtAfterHours);
            return ComputeEmployeePayroll(emp, att, setting, components);
        }).ToList();

        var refMonth = HrmsCalendarHelper.ReferenceToday.ToString("yyyy-MM");

        return new MonthlyPayrollDto
        {
            MonthKey = monthKey,
            Status = run.Status,
            IsCurrentOrFutureMonth = string.CompareOrdinal(monthKey, refMonth) >= 0,
            TotalGrossEarnings = rows.Sum(r => r.GrossEarnings),
            TotalDeductions = rows.Sum(r => r.TotalDeductions),
            TotalNetPay = rows.Sum(r => r.NetPay),
            TotalLopAmount = rows.Sum(r => r.LopAmount),
            TotalLopDays = rows.Sum(r => r.LopDays),
            TotalPf = rows.Sum(r => r.Pf),
            TotalTds = rows.Sum(r => r.Tds),
            Rows = rows
        };
    }

    public async Task<(bool Ok, string Message, string Status)> UpdateRunStatusAsync(string monthKey, string nextStatus)
    {
        var valid = new[] { "draft", "locked", "approved", "paid" };
        if (!valid.Contains(nextStatus))
            return (false, "Invalid payroll status.", "draft");

        var refMonth = HrmsCalendarHelper.ReferenceToday.ToString("yyyy-MM");
        var run = await _payrollRepository.GetOrCreateRunAsync(monthKey);

        if (run.Status == "draft" && nextStatus == "locked" && string.CompareOrdinal(monthKey, refMonth) >= 0)
            return (false, "Payroll cannot be locked until the month ends.", run.Status);

        run.Status = nextStatus;
        run.UpdatedAt = DateTime.UtcNow;
        await _payrollRepository.UpdateRunAsync(run);
        return (true, $"Payroll status updated to {nextStatus}.", run.Status);
    }

    private static EmployeePayrollRowDto ComputeEmployeePayroll(
        Employee emp,
        EmployeeAttendanceRowDto att,
        PayrollSetting c,
        List<SalaryComponent> components)
    {
        decimal factor = att.TotalDaysInMonth > 0 ? (decimal)(att.PaidDays / att.TotalDaysInMonth) : 1m;
        decimal specialPct = 100m - c.BasicPercent - c.HraPercent;

        decimal basic = emp.MonthlyGross * c.BasicPercent / 100m * factor;
        decimal hra = emp.MonthlyGross * c.HraPercent / 100m * factor;
        decimal special = emp.MonthlyGross * specialPct / 100m * factor;

        decimal hourlyRate = att.TotalDaysInMonth > 0 ? emp.MonthlyGross / att.TotalDaysInMonth / 8m : 0m;
        decimal otPay = (decimal)att.OvertimeHours * hourlyRate * c.OtMultiplier;
        decimal nightPay = att.NightShifts * c.NightAllowance;

        var extraEarnings = new List<PayslipLineItemDto>();
        var extraDeductions = new List<PayslipLineItemDto>();

        foreach (var comp in components)
        {
            decimal amount = comp.CalcMode == "pct"
                ? emp.MonthlyGross * comp.Value / 100m * factor
                : comp.Value;

            var line = new PayslipLineItemDto { Name = comp.Name, Amount = Math.Round(amount, 2) };
            if (comp.ComponentType == "E") extraEarnings.Add(line);
            else extraDeductions.Add(line);
        }

        decimal earn = basic + hra + special + otPay + nightPay + extraEarnings.Sum(x => x.Amount);

        decimal pf = c.PfEnabled ? Math.Min(basic * c.PfPercent / 100m, c.PfCap) : 0m;
        decimal esi = c.EsiEnabled && emp.MonthlyGross <= c.EsiLimit ? earn * c.EsiPercent / 100m : 0m;
        decimal pt = c.PtEnabled && earn > c.PtMinEarnings ? c.PtAmount : 0m;

        decimal tds = 0m;
        if (c.TdsEnabled)
        {
            decimal annualTaxable = Math.Max(0m, (earn - pf - pt) * 12m - c.StdDeduction);
            tds = Math.Max(0m, ComputeAnnualTax(annualTaxable, c.CessPercent) / 12m);
        }

        decimal totalDed = pf + esi + pt + tds + extraDeductions.Sum(x => x.Amount);
        decimal net = earn - totalDed;
        decimal lopAmt = emp.MonthlyGross - (basic + hra + special);

        string? flag = att.LopDays >= 3 ? "High LOP" : att.LateCount >= 4 ? "Frequent late" : null;

        return new EmployeePayrollRowDto
        {
            EmployeeId = emp.Id,
            EmpCode = emp.EmpCode,
            EmployeeName = emp.FullName,
            Department = emp.Department,
            RoleTitle = emp.RoleTitle,
            PaidDays = att.PaidDays,
            TotalDays = att.TotalDaysInMonth,
            LopDays = att.LopDays,
            OvertimeHours = att.OvertimeHours,
            NightShifts = att.NightShifts,
            Basic = Math.Round(basic, 2),
            Hra = Math.Round(hra, 2),
            SpecialAllowance = Math.Round(special, 2),
            OvertimePay = Math.Round(otPay, 2),
            NightAllowancePay = Math.Round(nightPay, 2),
            GrossEarnings = Math.Round(earn, 2),
            Pf = Math.Round(pf, 2),
            Esi = Math.Round(esi, 2),
            Pt = Math.Round(pt, 2),
            Tds = Math.Round(tds, 2),
            TotalDeductions = Math.Round(totalDed, 2),
            NetPay = Math.Round(net, 2),
            LopAmount = Math.Round(lopAmt, 2),
            Flag = flag,
            ExtraEarnings = extraEarnings,
            ExtraDeductions = extraDeductions
        };
    }

    private static decimal ComputeAnnualTax(decimal taxableIncome, decimal cessPercent)
    {
        (decimal limit, decimal rate)[] slabs =
        [
            (300000m, 0m),
            (700000m, 0.05m),
            (1000000m, 0.10m),
            (1200000m, 0.15m),
            (1500000m, 0.20m),
            (decimal.MaxValue, 0.30m)
        ];

        decimal tax = 0m;
        decimal prev = 0m;
        foreach (var (limit, rate) in slabs)
        {
            if (taxableIncome > prev)
            {
                tax += (Math.Min(taxableIncome, limit) - prev) * rate;
            }
            prev = limit;
        }
        return tax * (1m + cessPercent / 100m);
    }

    private static PayrollSettingDto MapSettingsToDto(PayrollSetting s, List<SalaryComponent> components) => new()
    {
        BasicPercent = s.BasicPercent,
        HraPercent = s.HraPercent,
        OtAfterHours = s.OtAfterHours,
        OtMultiplier = s.OtMultiplier,
        NightAllowance = s.NightAllowance,
        PfEnabled = s.PfEnabled,
        PfPercent = s.PfPercent,
        PfCap = s.PfCap,
        EsiEnabled = s.EsiEnabled,
        EsiPercent = s.EsiPercent,
        EsiLimit = s.EsiLimit,
        PtEnabled = s.PtEnabled,
        PtAmount = s.PtAmount,
        PtMinEarnings = s.PtMinEarnings,
        TdsEnabled = s.TdsEnabled,
        StdDeduction = s.StdDeduction,
        CessPercent = s.CessPercent,
        CustomComponents = components.Select(c => new SalaryComponentDto
        {
            Id = c.Id,
            Name = c.Name,
            ComponentType = c.ComponentType,
            CalcMode = c.CalcMode,
            Value = c.Value
        }).ToList()
    };
}
