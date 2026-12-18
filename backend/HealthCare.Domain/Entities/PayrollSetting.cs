namespace HealthCare.Domain.Entities;

public class PayrollSetting
{
    public int Id { get; set; }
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
}
