using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;

namespace HealthCare.Application.Services;

public class PreAuthorizationService
{
    private readonly IPreAuthorizationRepository _preAuthRepository;
    private readonly IPatientRepository _patientRepository;

    public PreAuthorizationService(
        IPreAuthorizationRepository preAuthRepository,
        IPatientRepository patientRepository)
    {
        _preAuthRepository = preAuthRepository;
        _patientRepository = patientRepository;
    }

    public async Task<List<PreAuthDto>> GetAllAsync(string? status = null)
    {
        var items = await _preAuthRepository.GetAllAsync(status);
        return items.Select(MapToDto).ToList();
    }

    public async Task<PreAuthDto?> CreateAsync(PreAuthCreateDto dto, string submittedBy)
    {
        var patient = await _patientRepository.GetByIdAsync(dto.PatientId);
        if (patient == null) return null;

        var nextNumber = await _preAuthRepository.GetNextRequestNumberAsync();

        var preAuth = new PreAuthorization
        {
            RequestCode = $"PA-{nextNumber}",
            PatientId = dto.PatientId,
            InsuranceProvider = dto.InsuranceProvider.Trim(),
            PolicyNumber = dto.PolicyNumber.Trim(),
            ProcedureName = dto.ProcedureName.Trim(),
            DiagnosisCode = dto.DiagnosisCode.Trim(),
            EstimatedCost = dto.EstimatedCost,
            UrgencyLevel = string.IsNullOrWhiteSpace(dto.UrgencyLevel) ? "Routine" : dto.UrgencyLevel,
            ClinicalNotes = dto.ClinicalNotes.Trim(),
            Status = "Pending",
            SubmittedBy = submittedBy,
            CreatedAt = DateTime.UtcNow
        };

        var saved = await _preAuthRepository.AddAsync(preAuth);
        saved.Patient = patient;
        return MapToDto(saved);
    }

    public async Task<PreAuthDto?> DecideAsync(int id, bool approve)
    {
        var item = await _preAuthRepository.GetByIdAsync(id);
        if (item == null) return null;

        item.Status = approve ? "Approved" : "Denied";
        await _preAuthRepository.UpdateAsync(item);
        return MapToDto(item);
    }

    internal static PreAuthDto MapToDto(PreAuthorization pa) => new()
    {
        Id = pa.Id,
        RequestCode = pa.RequestCode,
        PatientId = pa.PatientId,
        PatientName = pa.Patient?.FullName ?? "Unknown",
        PatientCode = pa.Patient?.PatientCode ?? "",
        InsuranceProvider = pa.InsuranceProvider,
        PolicyNumber = pa.PolicyNumber,
        ProcedureName = pa.ProcedureName,
        DiagnosisCode = pa.DiagnosisCode,
        EstimatedCost = pa.EstimatedCost,
        UrgencyLevel = pa.UrgencyLevel,
        ClinicalNotes = pa.ClinicalNotes,
        Status = pa.Status,
        SubmittedBy = pa.SubmittedBy,
        CreatedAt = pa.CreatedAt
    };
}
