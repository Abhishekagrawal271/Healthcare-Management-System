using HealthCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Patient> Patients => Set<Patient>();
    public DbSet<PreAuthorization> PreAuthorizations => Set<PreAuthorization>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    // HRMS Tables
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<AttendanceRecord> AttendanceRecords => Set<AttendanceRecord>();
    public DbSet<LeaveRequest> LeaveRequests => Set<LeaveRequest>();
    public DbSet<PayrollSetting> PayrollSettings => Set<PayrollSetting>();
    public DbSet<SalaryComponent> SalaryComponents => Set<SalaryComponent>();
    public DbSet<PayrollRun> PayrollRuns => Set<PayrollRun>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(u => u.Role).HasMaxLength(30);
        });

        modelBuilder.Entity<Patient>(entity =>
        {
            entity.HasIndex(p => p.PatientCode).IsUnique();
            entity.Property(p => p.FullName).HasMaxLength(150);
            entity.Property(p => p.RegistrationType).HasMaxLength(20);
        });

        modelBuilder.Entity<PreAuthorization>(entity =>
        {
            entity.HasIndex(pa => pa.RequestCode).IsUnique();
            entity.Property(pa => pa.EstimatedCost).HasColumnType("decimal(18,2)");
            entity.HasOne(pa => pa.Patient)
                  .WithMany(p => p.PreAuthorizations)
                  .HasForeignKey(pa => pa.PatientId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Employee>(entity =>
        {
            entity.HasIndex(e => e.EmpCode).IsUnique();
            entity.Property(e => e.MonthlyGross).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<AttendanceRecord>(entity =>
        {
            entity.HasIndex(a => new { a.EmployeeId, a.Date }).IsUnique();
            entity.HasOne(a => a.Employee)
                  .WithMany(e => e.AttendanceRecords)
                  .HasForeignKey(a => a.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<LeaveRequest>(entity =>
        {
            entity.HasOne(l => l.Employee)
                  .WithMany(e => e.LeaveRequests)
                  .HasForeignKey(l => l.EmployeeId)
                  .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<PayrollSetting>(entity =>
        {
            entity.Property(s => s.BasicPercent).HasColumnType("decimal(18,2)");
            entity.Property(s => s.HraPercent).HasColumnType("decimal(18,2)");
            entity.Property(s => s.OtMultiplier).HasColumnType("decimal(18,2)");
            entity.Property(s => s.NightAllowance).HasColumnType("decimal(18,2)");
            entity.Property(s => s.PfPercent).HasColumnType("decimal(18,2)");
            entity.Property(s => s.PfCap).HasColumnType("decimal(18,2)");
            entity.Property(s => s.EsiPercent).HasColumnType("decimal(18,2)");
            entity.Property(s => s.EsiLimit).HasColumnType("decimal(18,2)");
            entity.Property(s => s.PtAmount).HasColumnType("decimal(18,2)");
            entity.Property(s => s.PtMinEarnings).HasColumnType("decimal(18,2)");
            entity.Property(s => s.StdDeduction).HasColumnType("decimal(18,2)");
            entity.Property(s => s.CessPercent).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<SalaryComponent>(entity =>
        {
            entity.Property(c => c.Value).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<PayrollRun>(entity =>
        {
            entity.HasIndex(r => r.MonthKey).IsUnique();
        });

        modelBuilder.Entity<Appointment>(entity =>
        {
            entity.HasIndex(a => a.AppointmentCode).IsUnique();
            entity.HasOne(a => a.Patient)
                  .WithMany()
                  .HasForeignKey(a => a.PatientId)
                  .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
