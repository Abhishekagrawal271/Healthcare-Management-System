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
    }
}
