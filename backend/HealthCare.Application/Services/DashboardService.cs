using HealthCare.Application.DTOs;
using HealthCare.Application.Interfaces;

namespace HealthCare.Application.Services;

public class DashboardService
{
    private readonly IPatientRepository _patientRepository;
    private readonly IPreAuthorizationRepository _preAuthRepository;

    public DashboardService(
        IPatientRepository patientRepository,
        IPreAuthorizationRepository preAuthRepository)
    {
        _patientRepository = patientRepository;
        _preAuthRepository = preAuthRepository;
    }

    public async Task<FrontDeskDashboardDto> GetFrontDeskDashboardAsync()
    {
        var today = DateTime.UtcNow.Date;

        var totalPatients = await _patientRepository.CountAsync();
        var registeredToday = await _patientRepository.CountRegisteredSinceAsync(today);
        var manualCount = await _patientRepository.CountByRegistrationTypeAsync("Manual");
        var aiCount = await _patientRepository.CountByRegistrationTypeAsync("AI");

        var totalPreAuths = await _preAuthRepository.CountAsync();
        var pendingPreAuths = await _preAuthRepository.CountByStatusAsync("Pending");
        var approvedPreAuths = await _preAuthRepository.CountByStatusAsync("Approved");

        var recentPatients = (await _patientRepository.GetRecentAsync(5))
            .Select(p => new RecentPatientDto
            {
                Id = p.Id,
                PatientCode = p.PatientCode,
                FullName = p.FullName,
                Age = p.Age,
                Gender = p.Gender,
                Phone = p.Phone,
                RegistrationType = p.RegistrationType,
                CreatedAt = p.CreatedAt
            })
            .ToList();

        var recentPreAuths = (await _preAuthRepository.GetRecentAsync(5))
            .Select(PreAuthorizationService.MapToDto)
            .ToList();

        return new FrontDeskDashboardDto
        {
            TotalPatients = totalPatients,
            RegisteredToday = registeredToday,
            ManualRegistrations = manualCount,
            AiRegistrations = aiCount,
            TotalPreAuthorizations = totalPreAuths,
            PendingPreAuthorizations = pendingPreAuths,
            ApprovedPreAuthorizations = approvedPreAuths,
            RecentPatients = recentPatients,
            RecentPreAuthorizations = recentPreAuths
        };
    }
}
