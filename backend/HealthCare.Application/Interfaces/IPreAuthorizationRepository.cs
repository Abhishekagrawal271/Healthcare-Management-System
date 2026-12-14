using HealthCare.Domain.Entities;

namespace HealthCare.Application.Interfaces;

public interface IPreAuthorizationRepository
{
    Task<List<PreAuthorization>> GetAllAsync(string? status = null);
    Task<int> GetNextRequestNumberAsync();
    Task<PreAuthorization> AddAsync(PreAuthorization preAuthorization);
    Task<int> CountAsync();
    Task<int> CountByStatusAsync(string status);
    Task<List<PreAuthorization>> GetRecentAsync(int count);
}
