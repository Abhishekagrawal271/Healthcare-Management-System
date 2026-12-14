using HealthCare.Application.DTOs;

namespace HealthCare.Application.Interfaces;

public interface IAiRegistrationService
{
    Task<AiExtractResponse> ExtractPatientInfoAsync(string rawText);
}
