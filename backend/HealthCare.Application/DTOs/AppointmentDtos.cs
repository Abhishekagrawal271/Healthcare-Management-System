using System.ComponentModel.DataAnnotations;

namespace HealthCare.Application.DTOs;

public class AppointmentDto
{
    public int Id { get; set; }
    public string AppointmentCode { get; set; } = string.Empty;
    public int PatientId { get; set; }
    public string PatientCode { get; set; } = string.Empty;
    public string PatientName { get; set; } = string.Empty;
    public int PatientAge { get; set; }
    public string PatientGender { get; set; } = string.Empty;
    public string DoctorName { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string AppointmentDate { get; set; } = string.Empty;
    public string TimeSlot { get; set; } = string.Empty;
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string DoctorNotes { get; set; } = string.Empty;
    public string Prescription { get; set; } = string.Empty;
}

public class AppointmentCreateDto
{
    public int? PatientId { get; set; }

    [Required]
    public string DoctorName { get; set; } = "Dr. Rajesh Verma";

    public string Department { get; set; } = "Medical";

    [Required]
    public string AppointmentDate { get; set; } = string.Empty;

    [Required]
    public string TimeSlot { get; set; } = "10:00 AM";

    [Required]
    public string Reason { get; set; } = string.Empty;
}

public class AppointmentConsultDto
{
    [Required]
    public string Status { get; set; } = "Completed"; // Completed, Scheduled, Cancelled

    public string DoctorNotes { get; set; } = string.Empty;
    public string Prescription { get; set; } = string.Empty;
}

public class PatientSelfUpdateDto
{
    [Required]
    public string Phone { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;
    public string EmergencyContact { get; set; } = string.Empty;
}

public class PreAuthDecisionDto
{
    public bool Approve { get; set; }
}

public class DoctorDashboardDto
{
    public int ScheduledCount { get; set; }
    public int CompletedCount { get; set; }
    public int PendingPreAuthCount { get; set; }
    public int TotalPatientsCount { get; set; }
    public List<AppointmentDto> Appointments { get; set; } = new();
    public List<PreAuthDto> PreAuthorizations { get; set; } = new();
}

public class PatientPortalDto
{
    public PatientDto? Profile { get; set; }
    public int UpcomingAppointmentsCount { get; set; }
    public int CompletedVisitsCount { get; set; }
    public int ActivePreAuthCount { get; set; }
    public List<AppointmentDto> Appointments { get; set; } = new();
    public List<PreAuthDto> PreAuthorizations { get; set; } = new();
}

public class PatientDto
{
    public int Id { get; set; }
    public string PatientCode { get; set; } = string.Empty;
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
}
