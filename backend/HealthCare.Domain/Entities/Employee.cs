namespace HealthCare.Domain.Entities;

public class Employee
{
    public int Id { get; set; }
    public string EmpCode { get; set; } = string.Empty; // e.g., E101
    public string FullName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string RoleTitle { get; set; } = string.Empty;
    public string Shift { get; set; } = "Day"; // Day | Night
    public decimal MonthlyGross { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<AttendanceRecord> AttendanceRecords { get; set; } = new List<AttendanceRecord>();
    public ICollection<LeaveRequest> LeaveRequests { get; set; } = new List<LeaveRequest>();
}
