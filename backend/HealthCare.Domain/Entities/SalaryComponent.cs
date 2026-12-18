namespace HealthCare.Domain.Entities;

public class SalaryComponent
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ComponentType { get; set; } = "E"; // E = Earning, D = Deduction
    public string CalcMode { get; set; } = "fix"; // fix | pct
    public decimal Value { get; set; }
}
