using HealthCare.Domain.Entities;

namespace HealthCare.Application.Interfaces;

public interface IPreAuthorizationRepository
{
    Task<List<PreAuthorization>> GetAllAsync(string? status = null);
    Task<List<PreAuthorization>> GetByPatientIdAsync(int patientId);
    Task<PreAuthorization?> GetByIdAsync(int id);
    Task<int> GetNextRequestNumberAsync();
    Task<PreAuthorization> AddAsync(PreAuthorization preAuthorization);
    Task<PreAuthorization> UpdateAsync(PreAuthorization preAuthorization);
    Task<int> CountAsync();
    Task<int> CountByStatusAsync(string status);
    Task<List<PreAuthorization>> GetRecentAsync(int count);
}
