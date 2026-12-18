namespace HealthCare.Domain.Entities;

public class Appointment
{
    public int Id { get; set; }
    public string AppointmentCode { get; set; } = string.Empty; // e.g., APT-3001

    public int PatientId { get; set; }
    public Patient? Patient { get; set; }

    public string DoctorName { get; set; } = "Dr. Rajesh Verma";
    public string Department { get; set; } = "Medical";
    public DateTime AppointmentDate { get; set; }
    public string TimeSlot { get; set; } = "10:00 AM";
    public string Reason { get; set; } = string.Empty;
    public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Cancelled
    public string DoctorNotes { get; set; } = string.Empty;
    public string Prescription { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
