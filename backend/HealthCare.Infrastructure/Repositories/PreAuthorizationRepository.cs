using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;
using HealthCare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Infrastructure.Repositories;

public class PreAuthorizationRepository : IPreAuthorizationRepository
{
    private readonly AppDbContext _context;

    public PreAuthorizationRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<PreAuthorization>> GetAllAsync(string? status = null)
    {
        var query = _context.PreAuthorizations
            .Include(pa => pa.Patient)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
        {
            query = query.Where(pa => pa.Status == status);
        }

        return await query.OrderByDescending(pa => pa.CreatedAt).ToListAsync();
    }

    public Task<List<PreAuthorization>> GetByPatientIdAsync(int patientId)
        => _context.PreAuthorizations
            .Include(pa => pa.Patient)
            .Where(pa => pa.PatientId == patientId)
            .OrderByDescending(pa => pa.CreatedAt)
            .ToListAsync();

    public Task<PreAuthorization?> GetByIdAsync(int id)
        => _context.PreAuthorizations
            .Include(pa => pa.Patient)
            .FirstOrDefaultAsync(pa => pa.Id == id);

    public async Task<int> GetNextRequestNumberAsync()
        => (await _context.PreAuthorizations.MaxAsync(pa => (int?)pa.Id) ?? 0) + 2001;

    public async Task<PreAuthorization> AddAsync(PreAuthorization preAuthorization)
    {
        _context.PreAuthorizations.Add(preAuthorization);
        await _context.SaveChangesAsync();
        return preAuthorization;
    }

    public async Task<PreAuthorization> UpdateAsync(PreAuthorization preAuthorization)
    {
        await _context.SaveChangesAsync();
        return preAuthorization;
    }

    public Task<int> CountAsync()
        => _context.PreAuthorizations.CountAsync();

    public Task<int> CountByStatusAsync(string status)
        => _context.PreAuthorizations.CountAsync(pa => pa.Status == status);

    public Task<List<PreAuthorization>> GetRecentAsync(int count)
        => _context.PreAuthorizations
            .Include(pa => pa.Patient)
            .OrderByDescending(pa => pa.CreatedAt)
            .Take(count)
            .ToListAsync();
}
