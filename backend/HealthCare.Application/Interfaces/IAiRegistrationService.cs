using HealthCare.Application.DTOs;

namespace HealthCare.Application.Interfaces;

public interface IAiRegistrationService
{
    Task<AiExtractResponse> ExtractPatientInfoAsync(string rawText);
    Task<PatientAiAgentResponse> RunPatientAgentAsync(string message, AiExtractResponse? currentDraft = null);
    Task<EmployeeAiAgentResponse> RunEmployeeAgentAsync(string message, EmployeeAiDraftDto? currentDraft = null);
}
