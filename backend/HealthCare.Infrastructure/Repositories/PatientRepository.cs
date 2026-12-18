using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;
using HealthCare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Infrastructure.Repositories;

public class PatientRepository : IPatientRepository
{
    private readonly AppDbContext _context;

    public PatientRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Patient>> GetAllAsync(string? search = null)
    {
        var query = _context.Patients.AsQueryable();

        if (!string.IsNullOrWhiteSpace(search))
        {
            var term = search.Trim().ToLower();
            query = query.Where(p =>
                p.FullName.ToLower().Contains(term) ||
                p.PatientCode.ToLower().Contains(term) ||
                p.Phone.ToLower().Contains(term) ||
                p.Email.ToLower().Contains(term));
        }

        return await query.OrderByDescending(p => p.CreatedAt).ToListAsync();
    }

    public Task<Patient?> GetByIdAsync(int id)
        => _context.Patients.FindAsync(id).AsTask();

    public async Task<Patient?> GetByEmailOrNameAsync(string email, string fullName)
    {
        var lowerEmail = email.Trim().ToLower();
        var lowerName = fullName.Trim().ToLower();

        return await _context.Patients.FirstOrDefaultAsync(p =>
            (!string.IsNullOrEmpty(lowerEmail) && p.Email.ToLower() == lowerEmail) ||
            (!string.IsNullOrEmpty(lowerName) && p.FullName.ToLower() == lowerName))
            ?? await _context.Patients.OrderBy(p => p.Id).FirstOrDefaultAsync();
    }

    public async Task<int> GetNextPatientNumberAsync()
        => (await _context.Patients.MaxAsync(p => (int?)p.Id) ?? 0) + 1001;

    public async Task<Patient> AddAsync(Patient patient)
    {
        _context.Patients.Add(patient);
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task<Patient> UpdateAsync(Patient patient)
    {
        await _context.SaveChangesAsync();
        return patient;
    }

    public async Task DeleteAsync(Patient patient)
    {
        _context.Patients.Remove(patient);
        await _context.SaveChangesAsync();
    }

    public Task<int> CountAsync()
        => _context.Patients.CountAsync();

    public Task<int> CountRegisteredSinceAsync(DateTime dateUtc)
        => _context.Patients.CountAsync(p => p.CreatedAt >= dateUtc);

    public Task<int> CountByRegistrationTypeAsync(string registrationType)
        => _context.Patients.CountAsync(p => p.RegistrationType == registrationType);

    public Task<List<Patient>> GetRecentAsync(int count)
        => _context.Patients.OrderByDescending(p => p.CreatedAt).Take(count).ToListAsync();
}
