using System.ComponentModel.DataAnnotations;

namespace HealthCare.Application.DTOs;

public class EmployeeDto
{
    public int Id { get; set; }
    public string EmpCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string RoleTitle { get; set; } = string.Empty;
    public string Shift { get; set; } = string.Empty;
    public decimal MonthlyGross { get; set; }
}

public class EmployeeSaveDto
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    [Required]
    public string Department { get; set; } = "Nursing";

    [Required]
    public string RoleTitle { get; set; } = string.Empty;

    [Required]
    public string Shift { get; set; } = "Day";

    [Range(1, 10000000)]
    public decimal MonthlyGross { get; set; }
}

public class EmployeeAiDraftDto
{
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = "Nursing";
    public string RoleTitle { get; set; } = string.Empty;
    public string Shift { get; set; } = "Day";
    public decimal MonthlyGross { get; set; }
    public string ExtractionMode { get; set; } = "Built-in AI Registration Agent";
}

public class EmployeeAiAgentRequest
{
    [Required]
    public string Message { get; set; } = string.Empty;

    public EmployeeAiDraftDto? CurrentDraft { get; set; }
}

public class EmployeeAiAgentResponse
{
    public string AgentReply { get; set; } = string.Empty;
    public bool IsReadyToRegister { get; set; }
    public List<string> MissingRequiredFields { get; set; } = new();
    public EmployeeAiDraftDto Draft { get; set; } = new();
}

public class AttendanceDayDto
{
    public string Date { get; set; } = string.Empty; // YYYY-MM-DD
    public string Status { get; set; } = string.Empty; // P, A, H, L, WO, HO, F
    public double? InTime { get; set; }
    public double? OutTime { get; set; }
    public double HoursWorked { get; set; }
    public bool IsLate { get; set; }
    public bool IsManual { get; set; }
    public string? HolidayName { get; set; }
}

public class EmployeeAttendanceRowDto
{
    public EmployeeDto Employee { get; set; } = new();
    public List<AttendanceDayDto> Days { get; set; } = new();
    public int PresentCount { get; set; }
    public int HalfDayCount { get; set; }
    public int LeaveCount { get; set; }
    public int AbsentCount { get; set; }
    public double LopDays { get; set; }
    public double OvertimeHours { get; set; }
    public int NightShifts { get; set; }
    public int LateCount { get; set; }
    public double PaidDays { get; set; }
    public int TotalDaysInMonth { get; set; }
}

public class AttendanceGridDto
{
    public string MonthKey { get; set; } = string.Empty;
    public string PayrollStatus { get; set; } = "draft";
    public int DaysInMonth { get; set; }
    public List<EmployeeAttendanceRowDto> Employees { get; set; } = new();
}

public class UpdateAttendanceCellDto
{
    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public string Date { get; set; } = string.Empty; // YYYY-MM-DD

    [Required]
    public string Status { get; set; } = "P"; // P, H, L, A
}

public class BulkAttendanceItemDto
{
    public string EmpCode { get; set; } = string.Empty;
    public string Date { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class BulkAttendanceUploadDto
{
    public List<BulkAttendanceItemDto> Records { get; set; } = new();
}

public class BulkUploadResultDto
{
    public int AppliedCount { get; set; }
    public int SkippedCount { get; set; }
    public List<string> Errors { get; set; } = new();
}

public class PunchRequestDto
{
    [Required]
    public string Action { get; set; } = "in"; // in | out
}

public class LeaveRequestDto
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public string EmpCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string LeaveType { get; set; } = string.Empty;
    public string FromDate { get; set; } = string.Empty;
    public string ToDate { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
}

public class CreateLeaveRequestDto
{
    [Required]
    public int EmployeeId { get; set; }

    [Required]
    public string LeaveType { get; set; } = "Casual";

    [Required]
    public string FromDate { get; set; } = string.Empty;

    [Required]
    public string ToDate { get; set; } = string.Empty;

    [Required]
    public string Reason { get; set; } = string.Empty;
}

public class LeaveDecisionDto
{
    public bool Approve { get; set; }
}

public class SalaryComponentDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ComponentType { get; set; } = "E"; // E | D
    public string CalcMode { get; set; } = "fix"; // fix | pct
    public decimal Value { get; set; }
}

public class CreateSalaryComponentDto
{
    [Required]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string ComponentType { get; set; } = "E";

    [Required]
    public string CalcMode { get; set; } = "fix";

    [Range(0.01, 10000000)]
    public decimal Value { get; set; }
}

public class PayrollSettingDto
{
    public decimal BasicPercent { get; set; } = 50;
    public decimal HraPercent { get; set; } = 20;
    public double OtAfterHours { get; set; } = 9;
    public decimal OtMultiplier { get; set; } = 2;
    public decimal NightAllowance { get; set; } = 300;
    public bool PfEnabled { get; set; } = true;
    public decimal PfPercent { get; set; } = 12;
    public decimal PfCap { get; set; } = 1800;
    public bool EsiEnabled { get; set; } = true;
    public decimal EsiPercent { get; set; } = 0.75m;
    public decimal EsiLimit { get; set; } = 21000;
    public bool PtEnabled { get; set; } = true;
    public decimal PtAmount { get; set; } = 200;
    public decimal PtMinEarnings { get; set; } = 15000;
    public bool TdsEnabled { get; set; } = true;
    public decimal StdDeduction { get; set; } = 75000;
    public decimal CessPercent { get; set; } = 4;
    public List<SalaryComponentDto> CustomComponents { get; set; } = new();
}

public class PayslipLineItemDto
{
    public string Name { get; set; } = string.Empty;
    public decimal Amount { get; set; }
}

public class EmployeePayrollRowDto
{
    public int EmployeeId { get; set; }
    public string EmpCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string RoleTitle { get; set; } = string.Empty;
    public double PaidDays { get; set; }
    public int TotalDays { get; set; }
    public double LopDays { get; set; }
    public double OvertimeHours { get; set; }
    public int NightShifts { get; set; }
    public decimal Basic { get; set; }
    public decimal Hra { get; set; }
    public decimal SpecialAllowance { get; set; }
    public decimal OvertimePay { get; set; }
    public decimal NightAllowancePay { get; set; }
    public decimal GrossEarnings { get; set; }
    public decimal Pf { get; set; }
    public decimal Esi { get; set; }
    public decimal Pt { get; set; }
    public decimal Tds { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal NetPay { get; set; }
    public decimal LopAmount { get; set; }
    public string? Flag { get; set; }
    public List<PayslipLineItemDto> ExtraEarnings { get; set; } = new();
    public List<PayslipLineItemDto> ExtraDeductions { get; set; } = new();
}

public class MonthlyPayrollDto
{
    public string MonthKey { get; set; } = string.Empty;
    public string Status { get; set; } = "draft";
    public bool IsCurrentOrFutureMonth { get; set; }
    public decimal TotalGrossEarnings { get; set; }
    public decimal TotalDeductions { get; set; }
    public decimal TotalNetPay { get; set; }
    public decimal TotalLopAmount { get; set; }
    public double TotalLopDays { get; set; }
    public decimal TotalPf { get; set; }
    public decimal TotalTds { get; set; }
    public List<EmployeePayrollRowDto> Rows { get; set; } = new();
}

public class DepartmentAttendanceDto
{
    public string Department { get; set; } = string.Empty;
    public int PresentCount { get; set; }
    public int TotalCount { get; set; }
}

public class AttentionItemDto
{
    public string EmpCode { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Shift { get; set; } = string.Empty;
    public string StatusLabel { get; set; } = string.Empty;
    public string Severity { get; set; } = "warn"; // bad | warn
}

public class HrmsDashboardDto
{
    public string ReferenceDate { get; set; } = string.Empty;
    public int PresentToday { get; set; }
    public int TotalEmployees { get; set; }
    public int LateToday { get; set; }
    public int OnLeaveToday { get; set; }
    public int AbsentToday { get; set; }
    public int PendingLeaves { get; set; }
    public string PayrollMonth { get; set; } = string.Empty;
    public string PayrollStatus { get; set; } = "draft";
    public EmployeeDto? MyEmployee { get; set; }
    public AttendanceDayDto? MyTodayAttendance { get; set; }
    public List<DepartmentAttendanceDto> DepartmentStats { get; set; } = new();
    public List<AttentionItemDto> AttentionList { get; set; } = new();
}
