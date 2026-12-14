using HealthCare.Application.Services;
using HealthCare.Domain.Entities;

namespace HealthCare.Infrastructure.Data;

/// <summary>
/// Creates the SQL Server database if needed and seeds starter users,
/// sample patients, and sample pre-authorizations.
/// </summary>
public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();

        if (!context.Users.Any())
        {
            var users = new List<User>
            {
                new()
                {
                    FullName = "Sarah Jenkins",
                    Email = "frontdesk@healthcare.local",
                    PasswordHash = PasswordHelper.HashPassword("FrontDesk@123"),
                    Role = "FrontDesk",
                    Title = "Front Desk Coordinator"
                },
                new()
                {
                    FullName = "Dr. Michael Chen",
                    Email = "doctor@healthcare.local",
                    PasswordHash = PasswordHelper.HashPassword("Doctor@123"),
                    Role = "Doctor",
                    Title = "Chief Medical Officer"
                },
                new()
                {
                    FullName = "Emily Carter",
                    Email = "patient@healthcare.local",
                    PasswordHash = PasswordHelper.HashPassword("Patient@123"),
                    Role = "Patient",
                    Title = "Registered Patient"
                },
                new()
                {
                    FullName = "David Miller",
                    Email = "admin@healthcare.local",
                    PasswordHash = PasswordHelper.HashPassword("Admin@123"),
                    Role = "Admin",
                    Title = "System Administrator"
                }
            };

            context.Users.AddRange(users);
            context.SaveChanges();
        }

        if (!context.Patients.Any())
        {
            var now = DateTime.UtcNow;
            var patients = new List<Patient>
            {
                new()
                {
                    PatientCode = "PAT-1001",
                    FullName = "Emily Carter",
                    DateOfBirth = new DateTime(1992, 4, 15),
                    Age = 34,
                    Gender = "Female",
                    Phone = "(555) 234-8910",
                    Email = "emily.carter@email.com",
                    Address = "412 Maplewood Ave, Austin, TX 78701",
                    EmergencyContact = "John Carter - (555) 234-1122",
                    BloodGroup = "O+",
                    InsuranceProvider = "BlueCross BlueShield",
                    InsurancePolicyNumber = "BCBS-884920",
                    RegistrationType = "Manual",
                    CreatedAt = now.AddDays(-3),
                    UpdatedAt = now.AddDays(-3)
                },
                new()
                {
                    PatientCode = "PAT-1002",
                    FullName = "Marcus Alvarez",
                    DateOfBirth = new DateTime(1980, 11, 2),
                    Age = 46,
                    Gender = "Male",
                    Phone = "(555) 782-3341",
                    Email = "m.alvarez@email.com",
                    Address = "89 Oakridge Dr, Austin, TX 78704",
                    EmergencyContact = "Elena Alvarez - (555) 782-9900",
                    BloodGroup = "A+",
                    InsuranceProvider = "Aetna Health",
                    InsurancePolicyNumber = "AET-441092",
                    RegistrationType = "AI",
                    AiRawNotes = "Referral note for Marcus Alvarez, 46yo male, DOB 1980-11-02...",
                    CreatedAt = now.AddDays(-1),
                    UpdatedAt = now.AddDays(-1)
                },
                new()
                {
                    PatientCode = "PAT-1003",
                    FullName = "Priya Nair",
                    DateOfBirth = new DateTime(1998, 7, 21),
                    Age = 28,
                    Gender = "Female",
                    Phone = "(555) 609-4421",
                    Email = "priya.nair@email.com",
                    Address = "1205 Cedar Park Blvd, Austin, TX 78717",
                    EmergencyContact = "Raj Nair - (555) 609-8877",
                    BloodGroup = "B+",
                    InsuranceProvider = "UnitedHealthcare",
                    InsurancePolicyNumber = "UHC-771204",
                    RegistrationType = "Manual",
                    CreatedAt = now.AddHours(-3),
                    UpdatedAt = now.AddHours(-3)
                },
                new()
                {
                    PatientCode = "PAT-1004",
                    FullName = "Robert Thompson",
                    DateOfBirth = new DateTime(1965, 2, 10),
                    Age = 61,
                    Gender = "Male",
                    Phone = "(555) 391-5508",
                    Email = "r.thompson@email.com",
                    Address = "77 Sunset Lane, Round Rock, TX 78664",
                    EmergencyContact = "Linda Thompson - (555) 391-5509",
                    BloodGroup = "AB+",
                    InsuranceProvider = "Medicare Plus",
                    InsurancePolicyNumber = "MED-992184",
                    RegistrationType = "AI",
                    AiRawNotes = "Intake message from Robert Thompson, age 61, Male...",
                    CreatedAt = now.AddHours(-1),
                    UpdatedAt = now.AddHours(-1)
                }
            };

            context.Patients.AddRange(patients);
            context.SaveChanges();

            var preAuths = new List<PreAuthorization>
            {
                new()
                {
                    RequestCode = "PA-2001",
                    PatientId = patients[0].Id,
                    InsuranceProvider = patients[0].InsuranceProvider,
                    PolicyNumber = patients[0].InsurancePolicyNumber,
                    ProcedureName = "Knee MRI Scan (Right)",
                    DiagnosisCode = "M25.561",
                    EstimatedCost = 1450.00m,
                    UrgencyLevel = "Routine",
                    ClinicalNotes = "Persistent right knee pain for 6 weeks; orthopedic consult requested imaging.",
                    Status = "Approved",
                    SubmittedBy = "Sarah Jenkins",
                    CreatedAt = now.AddDays(-2)
                },
                new()
                {
                    RequestCode = "PA-2002",
                    PatientId = patients[1].Id,
                    InsuranceProvider = patients[1].InsuranceProvider,
                    PolicyNumber = patients[1].InsurancePolicyNumber,
                    ProcedureName = "Cardiac Stress Echocardiogram",
                    DiagnosisCode = "R07.9",
                    EstimatedCost = 2200.00m,
                    UrgencyLevel = "Urgent",
                    ClinicalNotes = "Chest tightness on exertion; cardiology pre-auth initiated.",
                    Status = "Pending",
                    SubmittedBy = "Sarah Jenkins",
                    CreatedAt = now.AddHours(-4)
                },
                new()
                {
                    RequestCode = "PA-2003",
                    PatientId = patients[3].Id,
                    InsuranceProvider = patients[3].InsuranceProvider,
                    PolicyNumber = patients[3].InsurancePolicyNumber,
                    ProcedureName = "Physical Therapy (12 Sessions)",
                    DiagnosisCode = "M54.5",
                    EstimatedCost = 1800.00m,
                    UrgencyLevel = "Routine",
                    ClinicalNotes = "Lower back rehabilitation plan post-evaluation.",
                    Status = "Pending",
                    SubmittedBy = "Sarah Jenkins",
                    CreatedAt = now.AddHours(-1)
                }
            };

            context.PreAuthorizations.AddRange(preAuths);
            context.SaveChanges();
        }
    }
}
