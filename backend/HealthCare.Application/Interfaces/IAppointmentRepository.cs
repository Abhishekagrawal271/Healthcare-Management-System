using HealthCare.Domain.Entities;

namespace HealthCare.Application.Interfaces;

public interface IAppointmentRepository
{
    Task<List<Appointment>> GetAllAsync(string? status = null);
    Task<List<Appointment>> GetByPatientIdAsync(int patientId);
    Task<Appointment?> GetByIdAsync(int id);
    Task<int> GetNextAppointmentNumberAsync();
    Task<Appointment> AddAsync(Appointment appointment);
    Task<Appointment> UpdateAsync(Appointment appointment);
}
