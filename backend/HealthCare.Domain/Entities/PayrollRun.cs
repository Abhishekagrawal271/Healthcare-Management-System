namespace HealthCare.Domain.Entities;

public class PayrollRun
{
    public int Id { get; set; }
    public string MonthKey { get; set; } = string.Empty; // e.g., 2026-11
    public string Status { get; set; } = "draft"; // draft | locked | approved | paid
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
