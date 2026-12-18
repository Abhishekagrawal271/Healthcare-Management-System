using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services;

public class AppointmentService
{
    private readonly IAppointmentRepository _appointmentRepository;
    private readonly IPatientRepository _patientRepository;
    private readonly IPreAuthorizationRepository _preAuthRepository;

    public AppointmentService(
        IAppointmentRepository appointmentRepository,
        IPatientRepository patientRepository,
        IPreAuthorizationRepository preAuthRepository)
    {
        _appointmentRepository = appointmentRepository;
        _patientRepository = patientRepository;
        _preAuthRepository = preAuthRepository;
    }

    public async Task<DoctorDashboardDto> GetDoctorDashboardAsync()
    {
        var appointments = await _appointmentRepository.GetAllAsync();
        var preAuths = await _preAuthRepository.GetAllAsync();
        var totalPatients = await _patientRepository.CountAsync();

        return new DoctorDashboardDto
        {
            ScheduledCount = appointments.Count(a => a.Status == "Scheduled"),
            CompletedCount = appointments.Count(a => a.Status == "Completed"),
            PendingPreAuthCount = preAuths.Count(p => p.Status == "Pending"),
            TotalPatientsCount = totalPatients,
            Appointments = appointments.Select(MapToDto).ToList(),
            PreAuthorizations = preAuths.Select(PreAuthorizationService.MapToDto).ToList()
        };
    }

    public async Task<PatientPortalDto> GetPatientPortalAsync(string userEmail, string userName)
    {
        var patient = await _patientRepository.GetByEmailOrNameAsync(userEmail, userName);
        if (patient == null)
        {
            return new PatientPortalDto();
        }

        var appointments = await _appointmentRepository.GetByPatientIdAsync(patient.Id);
        var preAuths = await _preAuthRepository.GetByPatientIdAsync(patient.Id);

        return new PatientPortalDto
        {
            Profile = MapPatient(patient),
            UpcomingAppointmentsCount = appointments.Count(a => a.Status == "Scheduled"),
            CompletedVisitsCount = appointments.Count(a => a.Status == "Completed"),
            ActivePreAuthCount = preAuths.Count(p => p.Status == "Pending"),
            Appointments = appointments.Select(MapToDto).ToList(),
            PreAuthorizations = preAuths.Select(PreAuthorizationService.MapToDto).ToList()
        };
    }

    public async Task<PatientDto?> UpdateMyProfileAsync(string userEmail, string userName, PatientSelfUpdateDto dto)
    {
        var patient = await _patientRepository.GetByEmailOrNameAsync(userEmail, userName);
        if (patient == null) return null;

        patient.Phone = dto.Phone.Trim();
        patient.Address = dto.Address.Trim();
        patient.EmergencyContact = dto.EmergencyContact.Trim();
        patient.UpdatedAt = DateTime.UtcNow;

        await _patientRepository.UpdateAsync(patient);
        return MapPatient(patient);
    }

    public async Task<(AppointmentDto? Created, string? Error)> CreateAsync(
        AppointmentCreateDto dto,
        string userRole,
        string userEmail,
        string userName)
    {
        Patient? patient = null;

        if (userRole == "Patient")
        {
            patient = await _patientRepository.GetByEmailOrNameAsync(userEmail, userName);
        }
        else if (dto.PatientId.HasValue)
        {
            patient = await _patientRepository.GetByIdAsync(dto.PatientId.Value);
        }

        if (patient == null)
        {
            return (null, "Patient record not found.");
        }

        if (!DateTime.TryParse(dto.AppointmentDate, out var parsedDate))
        {
            return (null, "Please choose a valid appointment date.");
        }

        var nextNum = await _appointmentRepository.GetNextAppointmentNumberAsync();
        var appointment = new Appointment
        {
            AppointmentCode = $"APT-{nextNum}",
            PatientId = patient.Id,
            DoctorName = dto.DoctorName.Trim(),
            Department = string.IsNullOrWhiteSpace(dto.Department) ? "Medical" : dto.Department.Trim(),
            AppointmentDate = parsedDate.Date,
            TimeSlot = dto.TimeSlot.Trim(),
            Reason = dto.Reason.Trim(),
            Status = "Scheduled",
            CreatedAt = DateTime.UtcNow
        };

        var saved = await _appointmentRepository.AddAsync(appointment);
        saved.Patient = patient;
        return (MapToDto(saved), null);
    }

    public async Task<AppointmentDto?> ConsultAsync(int id, AppointmentConsultDto dto)
    {
        var apt = await _appointmentRepository.GetByIdAsync(id);
        if (apt == null) return null;

        apt.Status = dto.Status is "Completed" or "Cancelled" or "Scheduled" ? dto.Status : "Completed";
        apt.DoctorNotes = dto.DoctorNotes.Trim();
        apt.Prescription = dto.Prescription.Trim();

        await _appointmentRepository.UpdateAsync(apt);
        return MapToDto(apt);
    }

    public async Task<(bool Ok, string Message)> CancelAsync(int id, string userRole, string userEmail, string userName)
    {
        var apt = await _appointmentRepository.GetByIdAsync(id);
        if (apt == null) return (false, "Appointment not found.");

        if (userRole == "Patient")
        {
            var patient = await _patientRepository.GetByEmailOrNameAsync(userEmail, userName);
            if (patient == null || apt.PatientId != patient.Id)
            {
                return (false, "You can only cancel your own appointments.");
            }
        }

        apt.Status = "Cancelled";
        await _appointmentRepository.UpdateAsync(apt);
        return (true, $"Appointment {apt.AppointmentCode} cancelled.");
    }

    private static AppointmentDto MapToDto(Appointment a) => new()
    {
        Id = a.Id,
        AppointmentCode = a.AppointmentCode,
        PatientId = a.PatientId,
        PatientCode = a.Patient?.PatientCode ?? "",
        PatientName = a.Patient?.FullName ?? "Unknown",
        PatientAge = a.Patient?.Age ?? 0,
        PatientGender = a.Patient?.Gender ?? "",
        DoctorName = a.DoctorName,
        Department = a.Department,
        AppointmentDate = a.AppointmentDate.ToString("yyyy-MM-dd"),
        TimeSlot = a.TimeSlot,
        Reason = a.Reason,
        Status = a.Status,
        DoctorNotes = a.DoctorNotes,
        Prescription = a.Prescription
    };

    private static PatientDto MapPatient(Patient p) => new()
    {
        Id = p.Id,
        PatientCode = p.PatientCode,
        FullName = p.FullName,
        DateOfBirth = p.DateOfBirth,
        Age = p.Age,
        Gender = p.Gender,
        Phone = p.Phone,
        Email = p.Email,
        Address = p.Address,
        EmergencyContact = p.EmergencyContact,
        BloodGroup = p.BloodGroup,
        InsuranceProvider = p.InsuranceProvider,
        InsurancePolicyNumber = p.InsurancePolicyNumber
    };
}
