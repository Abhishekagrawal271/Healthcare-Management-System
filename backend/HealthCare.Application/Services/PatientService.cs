using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services;

public class PatientService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IAiRegistrationService _aiService;

    public PatientService(IPatientRepository patientRepository, IAiRegistrationService aiService)
    {
        _patientRepository = patientRepository;
        _aiService = aiService;
    }

    public Task<List<Patient>> GetAllAsync(string? search = null)
        => _patientRepository.GetAllAsync(search);

    public Task<Patient?> GetByIdAsync(int id)
        => _patientRepository.GetByIdAsync(id);

    public async Task<Patient> CreateAsync(PatientCreateDto dto)
    {
        var computedAge = dto.Age;
        if (computedAge == 0 && dto.DateOfBirth.HasValue)
        {
            var today = DateTime.Today;
            computedAge = today.Year - dto.DateOfBirth.Value.Year;
            if (dto.DateOfBirth.Value.Date > today.AddYears(-computedAge)) computedAge--;
            computedAge = Math.Max(0, computedAge);
        }

        var nextNumber = await _patientRepository.GetNextPatientNumberAsync();

        var patient = new Patient
        {
            PatientCode = $"PAT-{nextNumber}",
            FullName = dto.FullName.Trim(),
            DateOfBirth = dto.DateOfBirth,
            Age = computedAge,
            Gender = dto.Gender.Trim(),
            Phone = dto.Phone.Trim(),
            Email = dto.Email.Trim(),
            Address = dto.Address.Trim(),
            EmergencyContact = dto.EmergencyContact.Trim(),
            BloodGroup = dto.BloodGroup.Trim(),
            InsuranceProvider = dto.InsuranceProvider.Trim(),
            InsurancePolicyNumber = dto.InsurancePolicyNumber.Trim(),
            RegistrationType = dto.RegistrationType == "AI" ? "AI" : "Manual",
            AiRawNotes = dto.AiRawNotes,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        return await _patientRepository.AddAsync(patient);
    }

    public async Task<Patient?> UpdateAsync(int id, PatientUpdateDto dto)
    {
        var patient = await _patientRepository.GetByIdAsync(id);
        if (patient == null) return null;

        patient.FullName = dto.FullName.Trim();
        patient.DateOfBirth = dto.DateOfBirth;
        patient.Age = dto.Age;
        patient.Gender = dto.Gender.Trim();
        patient.Phone = dto.Phone.Trim();
        patient.Email = dto.Email.Trim();
        patient.Address = dto.Address.Trim();
        patient.EmergencyContact = dto.EmergencyContact.Trim();
        patient.BloodGroup = dto.BloodGroup.Trim();
        patient.InsuranceProvider = dto.InsuranceProvider.Trim();
        patient.InsurancePolicyNumber = dto.InsurancePolicyNumber.Trim();
        patient.UpdatedAt = DateTime.UtcNow;

        return await _patientRepository.UpdateAsync(patient);
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var patient = await _patientRepository.GetByIdAsync(id);
        if (patient == null) return false;

        await _patientRepository.DeleteAsync(patient);
        return true;
    }

    public Task<AiExtractResponse> ExtractWithAiAsync(string rawText)
        => _aiService.ExtractPatientInfoAsync(rawText);

    public Task<PatientAiAgentResponse> RunAiAgentAsync(string message, AiExtractResponse? currentDraft = null)
        => _aiService.RunPatientAgentAsync(message, currentDraft);
}
