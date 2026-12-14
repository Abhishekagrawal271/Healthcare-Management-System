namespace HealthCare.Domain.Entities;

public class PreAuthorization
{
    public int Id { get; set; }
    public string RequestCode { get; set; } = string.Empty; // e.g., PA-2001

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public string InsuranceProvider { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public string DiagnosisCode { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public string UrgencyLevel { get; set; } = "Routine"; // Routine, Urgent, Emergency
    public string ClinicalNotes { get; set; } = string.Empty;
    public string Status { get; set; } = "Pending"; // Pending, Approved, Denied
    public string SubmittedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
