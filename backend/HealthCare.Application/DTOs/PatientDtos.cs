using System.ComponentModel.DataAnnotations;

namespace HealthCare.Application.DTOs;

public class PatientCreateDto
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    [Range(0, 130)]
    public int Age { get; set; }

    [Required]
    public string Gender { get; set; } = string.Empty;

    [Required]
    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string EmergencyContact { get; set; } = string.Empty;
    public string BloodGroup { get; set; } = string.Empty;
    public string InsuranceProvider { get; set; } = string.Empty;
    public string InsurancePolicyNumber { get; set; } = string.Empty;
    public string RegistrationType { get; set; } = "Manual";
    public string? AiRawNotes { get; set; }
}

public class PatientUpdateDto
{
    [Required]
    public string FullName { get; set; } = string.Empty;

    public DateTime? DateOfBirth { get; set; }

    [Range(0, 130)]
    public int Age { get; set; }

    [Required]
    public string Gender { get; set; } = string.Empty;

    [Required]
    public string Phone { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string EmergencyContact { get; set; } = string.Empty;
    public string BloodGroup { get; set; } = string.Empty;
    public string InsuranceProvider { get; set; } = string.Empty;
    public string InsurancePolicyNumber { get; set; } = string.Empty;
}

public class AiExtractRequest
{
    [Required]
    public string RawText { get; set; } = string.Empty;
}

public class AiExtractResponse
{
    public string FullName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public int Age { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string EmergencyContact { get; set; } = string.Empty;
    public string BloodGroup { get; set; } = string.Empty;
    public string InsuranceProvider { get; set; } = string.Empty;
    public string InsurancePolicyNumber { get; set; } = string.Empty;
    public string ExtractionMode { get; set; } = "Built-in Smart AI Parser";
    public int DetectedFieldsCount { get; set; }
    public List<string> DetectedFields { get; set; } = new();
}

public class PatientAiAgentRequest
{
    [Required]
    public string Message { get; set; } = string.Empty;

    public AiExtractResponse? CurrentDraft { get; set; }
}

public class PatientAiAgentResponse
{
    public string AgentReply { get; set; } = string.Empty;
    public bool IsReadyToRegister { get; set; }
    public List<string> MissingRequiredFields { get; set; } = new();
    public AiExtractResponse Draft { get; set; } = new();
}
