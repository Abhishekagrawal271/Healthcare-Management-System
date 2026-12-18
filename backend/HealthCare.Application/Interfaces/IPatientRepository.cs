using HealthCare.Domain.Entities;

namespace HealthCare.Application.Interfaces;

public interface IPatientRepository
{
    Task<List<Patient>> GetAllAsync(string? search = null);
    Task<Patient?> GetByIdAsync(int id);
    Task<Patient?> GetByEmailOrNameAsync(string email, string fullName);
    Task<int> GetNextPatientNumberAsync();
    Task<Patient> AddAsync(Patient patient);
    Task<Patient> UpdateAsync(Patient patient);
    Task DeleteAsync(Patient patient);
    Task<int> CountAsync();
    Task<int> CountRegisteredSinceAsync(DateTime dateUtc);
    Task<int> CountByRegistrationTypeAsync(string registrationType);
    Task<List<Patient>> GetRecentAsync(int count);
}
