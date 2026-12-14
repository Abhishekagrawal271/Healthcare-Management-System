using System.ComponentModel.DataAnnotations;

namespace HealthCare.Application.DTOs;

public class PreAuthCreateDto
{
    [Required]
    public int PatientId { get; set; }

    [Required]
    public string InsuranceProvider { get; set; } = string.Empty;

    [Required]
    public string PolicyNumber { get; set; } = string.Empty;

    [Required]
    public string ProcedureName { get; set; } = string.Empty;

    public string DiagnosisCode { get; set; } = string.Empty;

    [Range(0, 10000000)]
    public decimal EstimatedCost { get; set; }

    public string UrgencyLevel { get; set; } = "Routine";
    public string ClinicalNotes { get; set; } = string.Empty;
}

public class PreAuthDto
{
    public int Id { get; set; }
    public string RequestCode { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public string PatientName { get; set; } = string.Empty;
    public string PatientCode { get; set; } = string.Empty;
    public string InsuranceProvider { get; set; } = string.Empty;
    public string PolicyNumber { get; set; } = string.Empty;
    public string ProcedureName { get; set; } = string.Empty;
    public string DiagnosisCode { get; set; } = string.Empty;
    public decimal EstimatedCost { get; set; }
    public string UrgencyLevel { get; set; } = string.Empty;
    public string ClinicalNotes { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string SubmittedBy { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class FrontDeskDashboardDto
{
    public int TotalPatients { get; set; }
    public int RegisteredToday { get; set; }
    public int ManualRegistrations { get; set; }
    public int AiRegistrations { get; set; }
    public int TotalPreAuthorizations { get; set; }
    public int PendingPreAuthorizations { get; set; }
    public int ApprovedPreAuthorizations { get; set; }
    public List<RecentPatientDto> RecentPatients { get; set; } = new();
    public List<PreAuthDto> RecentPreAuthorizations { get; set; } = new();
}

public class RecentPatientDto
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string RegistrationType { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}
