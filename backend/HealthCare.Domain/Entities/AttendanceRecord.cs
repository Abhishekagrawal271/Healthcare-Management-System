namespace HealthCare.Domain.Entities;

public class AttendanceRecord
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public Employee? Employee { get; set; }

    public DateTime Date { get; set; }
    public string Status { get; set; } = "P"; // P, A, H, L
    public double? InTime { get; set; }
    public double? OutTime { get; set; }
    public double HoursWorked { get; set; }
    public bool IsLate { get; set; }
    public bool IsManual { get; set; }
}
