namespace HealthCare.Domain.Entities;

/// <summary>
/// Represents a registered patient and their demographic details.
/// </summary>
public class Patient
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty; // e.g., PAT-1001
    public string FullName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty; // Male, Female, Other
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string EmergencyContact { get; set; } = string.Empty;
    public string BloodGroup { get; set; } = string.Empty;
    public string InsuranceProvider { get; set; } = string.Empty;
    public string InsurancePolicyNumber { get; set; } = string.Empty;

    // Tracks whether the patient was registered manually or via AI extraction
    public string RegistrationType { get; set; } = "Manual"; // Manual | AI
    public string? AiRawNotes { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<PreAuthorization> PreAuthorizations { get; set; } = new List<PreAuthorization>();
}
