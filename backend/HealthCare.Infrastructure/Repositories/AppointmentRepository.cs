using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;
using HealthCare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Infrastructure.Repositories;

public class AppointmentRepository : IAppointmentRepository
{
    private readonly AppDbContext _context;

    public AppointmentRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Appointment>> GetAllAsync(string? status = null)
    {
        var query = _context.Appointments
            .Include(a => a.Patient)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(status) && status != "All")
        {
            query = query.Where(a => a.Status == status);
        }

        return await query.OrderBy(a => a.AppointmentDate).ThenBy(a => a.Id).ToListAsync();
    }

    public Task<List<Appointment>> GetByPatientIdAsync(int patientId)
        => _context.Appointments
            .Include(a => a.Patient)
            .Where(a => a.PatientId == patientId)
            .OrderByDescending(a => a.AppointmentDate)
            .ToListAsync();

    public Task<Appointment?> GetByIdAsync(int id)
        => _context.Appointments
            .Include(a => a.Patient)
            .FirstOrDefaultAsync(a => a.Id == id);

    public async Task<int> GetNextAppointmentNumberAsync()
    {
        var maxId = await _context.Appointments.MaxAsync(a => (int?)a.Id) ?? 0;
        var candidate = maxId + 3001;
        while (await _context.Appointments.AnyAsync(a => a.AppointmentCode == $"APT-{candidate}"))
        {
            candidate++;
        }
        return candidate;
    }

    public async Task<Appointment> AddAsync(Appointment appointment)
    {
        _context.Appointments.Add(appointment);
        await _context.SaveChangesAsync();
        return appointment;
    }

    public async Task<Appointment> UpdateAsync(Appointment appointment)
    {
        await _context.SaveChangesAsync();
        return appointment;
    }
}
