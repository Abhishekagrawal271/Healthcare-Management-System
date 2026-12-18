using HealthCare.Application.Interfaces;
using HealthCare.Domain.Entities;
using HealthCare.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Infrastructure.Repositories;

public class EmployeeRepository : IEmployeeRepository
{
    private readonly AppDbContext _context;

    public EmployeeRepository(AppDbContext context) => _context = context;

    public Task<List<Employee>> GetAllAsync()
        => _context.Employees.OrderBy(e => e.EmpCode).ToListAsync();

    public Task<Employee?> GetByIdAsync(int id)
        => _context.Employees.FindAsync(id).AsTask();

    public Task<Employee?> GetByCodeAsync(string empCode)
        => _context.Employees.FirstOrDefaultAsync(e => e.EmpCode.ToLower() == empCode.ToLower());

    public async Task<Employee> AddAsync(Employee employee)
    {
        _context.Employees.Add(employee);
        await _context.SaveChangesAsync();
        return employee;
    }

    public async Task<Employee> UpdateAsync(Employee employee)
    {
        await _context.SaveChangesAsync();
        return employee;
    }

    public Task<int> CountAsync() => _context.Employees.CountAsync();
}

public class AttendanceRepository : IAttendanceRepository
{
    private readonly AppDbContext _context;

    public AttendanceRepository(AppDbContext context) => _context = context;

    public Task<List<AttendanceRecord>> GetByMonthAsync(int year, int month)
        => _context.AttendanceRecords
            .Where(a => a.Date.Year == year && a.Date.Month == month)
            .ToListAsync();

    public Task<List<AttendanceRecord>> GetByDateAsync(DateTime date)
        => _context.AttendanceRecords
            .Where(a => a.Date.Date == date.Date)
            .ToListAsync();

    public Task<AttendanceRecord?> GetByEmployeeAndDateAsync(int employeeId, DateTime date)
        => _context.AttendanceRecords
            .FirstOrDefaultAsync(a => a.EmployeeId == employeeId && a.Date.Date == date.Date);

    public async Task UpsertAsync(AttendanceRecord record)
    {
        var existing = await _context.AttendanceRecords
            .FirstOrDefaultAsync(a => a.EmployeeId == record.EmployeeId && a.Date.Date == record.Date.Date);

        if (existing == null)
        {
            _context.AttendanceRecords.Add(record);
        }
        else
        {
            existing.Status = record.Status;
            existing.InTime = record.InTime;
            existing.OutTime = record.OutTime;
            existing.HoursWorked = record.HoursWorked;
            existing.IsLate = record.IsLate;
            existing.IsManual = record.IsManual;
        }

        await _context.SaveChangesAsync();
    }
}

public class LeaveRepository : ILeaveRepository
{
    private readonly AppDbContext _context;

    public LeaveRepository(AppDbContext context) => _context = context;

    public Task<List<LeaveRequest>> GetAllAsync()
        => _context.LeaveRequests
            .Include(l => l.Employee)
            .OrderByDescending(l => l.Id)
            .ToListAsync();

    public Task<LeaveRequest?> GetByIdAsync(int id)
        => _context.LeaveRequests
            .Include(l => l.Employee)
            .FirstOrDefaultAsync(l => l.Id == id);

    public async Task<LeaveRequest> AddAsync(LeaveRequest leaveRequest)
    {
        _context.LeaveRequests.Add(leaveRequest);
        await _context.SaveChangesAsync();
        return leaveRequest;
    }

    public async Task<LeaveRequest> UpdateAsync(LeaveRequest leaveRequest)
    {
        await _context.SaveChangesAsync();
        return leaveRequest;
    }

    public Task<int> CountPendingAsync()
        => _context.LeaveRequests.CountAsync(l => l.Status == "Pending");
}

public class PayrollRepository : IPayrollRepository
{
    private readonly AppDbContext _context;

    public PayrollRepository(AppDbContext context) => _context = context;

    public async Task<PayrollSetting> GetSettingAsync()
    {
        var setting = await _context.PayrollSettings.FirstOrDefaultAsync();
        if (setting == null)
        {
            setting = new PayrollSetting();
            _context.PayrollSettings.Add(setting);
            await _context.SaveChangesAsync();
        }
        return setting;
    }

    public async Task<PayrollSetting> SaveSettingAsync(PayrollSetting setting)
    {
        await _context.SaveChangesAsync();
        return setting;
    }

    public Task<List<SalaryComponent>> GetComponentsAsync()
        => _context.SalaryComponents.OrderBy(c => c.Id).ToListAsync();

    public async Task<SalaryComponent> AddComponentAsync(SalaryComponent component)
    {
        _context.SalaryComponents.Add(component);
        await _context.SaveChangesAsync();
        return component;
    }

    public async Task<bool> DeleteComponentAsync(int id)
    {
        var item = await _context.SalaryComponents.FindAsync(id);
        if (item == null) return false;
        _context.SalaryComponents.Remove(item);
        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<PayrollRun> GetOrCreateRunAsync(string monthKey)
    {
        var run = await _context.PayrollRuns.FirstOrDefaultAsync(r => r.MonthKey == monthKey);
        if (run == null)
        {
            run = new PayrollRun { MonthKey = monthKey, Status = "draft", UpdatedAt = DateTime.UtcNow };
            _context.PayrollRuns.Add(run);
            await _context.SaveChangesAsync();
        }
        return run;
    }

    public async Task<PayrollRun> UpdateRunAsync(PayrollRun run)
    {
        await _context.SaveChangesAsync();
        return run;
    }
}
