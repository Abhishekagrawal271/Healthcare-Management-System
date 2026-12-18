using HealthCare.Domain.Entities;

namespace HealthCare.Application.Interfaces;

public interface IEmployeeRepository
{
    Task<List<Employee>> GetAllAsync();
    Task<Employee?> GetByIdAsync(int id);
    Task<Employee?> GetByCodeAsync(string empCode);
    Task<Employee> AddAsync(Employee employee);
    Task<Employee> UpdateAsync(Employee employee);
    Task<int> CountAsync();
}

public interface IAttendanceRepository
{
    Task<List<AttendanceRecord>> GetByMonthAsync(int year, int month);
    Task<List<AttendanceRecord>> GetByDateAsync(DateTime date);
    Task<AttendanceRecord?> GetByEmployeeAndDateAsync(int employeeId, DateTime date);
    Task UpsertAsync(AttendanceRecord record);
}

public interface ILeaveRepository
{
    Task<List<LeaveRequest>> GetAllAsync();
    Task<LeaveRequest?> GetByIdAsync(int id);
    Task<LeaveRequest> AddAsync(LeaveRequest leaveRequest);
    Task<LeaveRequest> UpdateAsync(LeaveRequest leaveRequest);
    Task<int> CountPendingAsync();
}

public interface IPayrollRepository
{
    Task<PayrollSetting> GetSettingAsync();
    Task<PayrollSetting> SaveSettingAsync(PayrollSetting setting);
    Task<List<SalaryComponent>> GetComponentsAsync();
    Task<SalaryComponent> AddComponentAsync(SalaryComponent component);
    Task<bool> DeleteComponentAsync(int id);
    Task<PayrollRun> GetOrCreateRunAsync(string monthKey);
    Task<PayrollRun> UpdateRunAsync(PayrollRun run);
}
