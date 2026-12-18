using HealthCare.Application.Services;
using HealthCare.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace HealthCare.Infrastructure.Data;

/// <summary>
/// Creates the SQL Server database if needed and seeds minimal starter data.
/// </summary>
public static class DbInitializer
{
    public static void Initialize(AppDbContext context)
    {
        context.Database.EnsureCreated();
        EnsureHrmsTablesExist(context);

        SyncStarterUsers(context);

        if (!context.Patients.Any())
        {
            var now = DateTime.UtcNow;
            var patients = new List<Patient>
            {
                new()
                {
                    PatientCode = "PAT-1001",
                    FullName = "Ananya Gupta",
                    DateOfBirth = new DateTime(1995, 6, 18),
                    Age = 31,
                    Gender = "Female",
                    Phone = "+91 98765 43210",
                    Email = "ananya.gupta@email.com",
                    Address = "24 Vijay Nagar, Indore, MP 452010",
                    EmergencyContact = "Vikas Gupta - +91 98765 11223",
                    BloodGroup = "O+",
                    InsuranceProvider = "Star Health Insurance",
                    InsurancePolicyNumber = "STAR-884920",
                    RegistrationType = "Manual",
                    CreatedAt = now.AddDays(-2),
                    UpdatedAt = now.AddDays(-2)
                },
                new()
                {
                    PatientCode = "PAT-1002",
                    FullName = "Rohan Kulkarni",
                    DateOfBirth = new DateTime(1984, 11, 5),
                    Age = 42,
                    Gender = "Male",
                    Phone = "+91 98220 33441",
                    Email = "rohan.kulkarni@email.com",
                    Address = "18 Kothrud Road, Pune, MH 411038",
                    EmergencyContact = "Meera Kulkarni - +91 98220 99001",
                    BloodGroup = "A+",
                    InsuranceProvider = "HDFC ERGO Health",
                    InsurancePolicyNumber = "HDFC-441092",
                    RegistrationType = "AI",
                    AiRawNotes = "Referral note for Rohan Kulkarni, 42yo male, DOB 1984-11-05...",
                    CreatedAt = now.AddHours(-2),
                    UpdatedAt = now.AddHours(-2)
                }
            };

            context.Patients.AddRange(patients);
            context.SaveChanges();

            context.PreAuthorizations.AddRange(
                new PreAuthorization
                {
                    RequestCode = "PA-2001",
                    PatientId = patients[0].Id,
                    InsuranceProvider = patients[0].InsuranceProvider,
                    PolicyNumber = patients[0].InsurancePolicyNumber,
                    ProcedureName = "Knee MRI Scan (Right)",
                    DiagnosisCode = "M25.561",
                    EstimatedCost = 8500.00m,
                    UrgencyLevel = "Routine",
                    ClinicalNotes = "Persistent right knee pain for 4 weeks; orthopedic consult requested imaging.",
                    Status = "Approved",
                    SubmittedBy = "Priya Sharma",
                    CreatedAt = now.AddDays(-1)
                },
                new PreAuthorization
                {
                    RequestCode = "PA-2002",
                    PatientId = patients[1].Id,
                    InsuranceProvider = patients[1].InsuranceProvider,
                    PolicyNumber = patients[1].InsurancePolicyNumber,
                    ProcedureName = "Cardiac Stress Echocardiogram",
                    DiagnosisCode = "R07.9",
                    EstimatedCost = 12000.00m,
                    UrgencyLevel = "Urgent",
                    ClinicalNotes = "Chest discomfort on exertion; cardiology pre-auth initiated.",
                    Status = "Pending",
                    SubmittedBy = "Priya Sharma",
                    CreatedAt = now.AddHours(-1)
                }
            );
            context.SaveChanges();
        }

        SeedMinimalHrmsData(context);
        SeedAppointments(context);
    }

    private static void SeedAppointments(AppDbContext context)
    {
        if (context.Appointments.Any()) return;

        var firstPatient = context.Patients.OrderBy(p => p.Id).FirstOrDefault();
        var secondPatient = context.Patients.OrderBy(p => p.Id).Skip(1).FirstOrDefault() ?? firstPatient;
        if (firstPatient == null) return;

        context.Appointments.AddRange(
            new Appointment
            {
                AppointmentCode = "APT-3001",
                PatientId = firstPatient.Id,
                DoctorName = "Dr. Rajesh Verma",
                Department = "Medical",
                AppointmentDate = DateTime.Today.AddDays(-2),
                TimeSlot = "10:30 AM",
                Reason = "Right knee pain follow-up",
                Status = "Completed",
                DoctorNotes = "Mild inflammation observed; advised knee MRI and physiotherapy.",
                Prescription = "Tab. Paracetamol 500mg SOS, Ice pack twice daily"
            },
            new Appointment
            {
                AppointmentCode = "APT-3002",
                PatientId = firstPatient.Id,
                DoctorName = "Dr. Rajesh Verma",
                Department = "Medical",
                AppointmentDate = DateTime.Today.AddDays(1),
                TimeSlot = "11:00 AM",
                Reason = "MRI report review",
                Status = "Scheduled"
            },
            new Appointment
            {
                AppointmentCode = "APT-3003",
                PatientId = secondPatient!.Id,
                DoctorName = "Dr. Rajesh Verma",
                Department = "Medical",
                AppointmentDate = DateTime.Today,
                TimeSlot = "04:00 PM",
                Reason = "Chest discomfort evaluation",
                Status = "Scheduled"
            }
        );
        context.SaveChanges();
    }

    /// <summary>
    /// Seeds or updates the 4 starter role users so Admin (abhi@123 / abhi@123)
    /// and Indian demo names are always available even on an existing database.
    /// </summary>
    private static void SyncStarterUsers(AppDbContext context)
    {
        var starterUsers = new[]
        {
            (Role: "Admin", FullName: "Abhishek Agrawal", Email: "abhi@123", Password: "abhi@123", Title: "HR & System Administrator", OldEmail: "admin@healthcare.local"),
            (Role: "FrontDesk", FullName: "Priya Sharma", Email: "frontdesk@healthcare.local", Password: "FrontDesk@123", Title: "Front Desk Coordinator", OldEmail: "frontdesk@healthcare.local"),
            (Role: "Doctor", FullName: "Dr. Rajesh Verma", Email: "doctor@healthcare.local", Password: "Doctor@123", Title: "Chief Medical Officer", OldEmail: "doctor@healthcare.local"),
            (Role: "Patient", FullName: "Ananya Gupta", Email: "patient@healthcare.local", Password: "Patient@123", Title: "Registered Patient", OldEmail: "patient@healthcare.local")
        };

        bool changed = false;
        foreach (var item in starterUsers)
        {
            var existing = context.Users.FirstOrDefault(u => u.Role == item.Role || u.Email == item.OldEmail || u.Email == item.Email);
            if (existing == null)
            {
                context.Users.Add(new User
                {
                    FullName = item.FullName,
                    Email = item.Email,
                    PasswordHash = PasswordHelper.HashPassword(item.Password),
                    Role = item.Role,
                    Title = item.Title
                });
                changed = true;
            }
            else if (existing.Email != item.Email || existing.FullName != item.FullName || existing.Title != item.Title)
            {
                existing.FullName = item.FullName;
                existing.Email = item.Email;
                existing.PasswordHash = PasswordHelper.HashPassword(item.Password);
                existing.Title = item.Title;
                changed = true;
            }
        }

        if (changed) context.SaveChanges();
    }

    private static void SeedMinimalHrmsData(AppDbContext context)
    {
        var existingAdminEmp = context.Employees.FirstOrDefault(e => e.EmpCode == "E101");
        if (existingAdminEmp != null && existingAdminEmp.FullName != "Abhishek Agrawal")
        {
            existingAdminEmp.FullName = "Abhishek Agrawal";
            existingAdminEmp.Department = "Admin";
            existingAdminEmp.RoleTitle = "HR & System Admin";
            context.SaveChanges();
        }

        if (!context.Employees.Any())
        {
            var employees = new List<Employee>
            {
                new() { EmpCode = "E101", FullName = "Abhishek Agrawal", Department = "Admin", RoleTitle = "HR & System Admin", Shift = "Day", MonthlyGross = 95000 },
                new() { EmpCode = "E102", FullName = "Dr. Rajesh Verma", Department = "Medical", RoleTitle = "Senior Consultant", Shift = "Day", MonthlyGross = 150000 },
                new() { EmpCode = "E103", FullName = "Priya Nair", Department = "Nursing", RoleTitle = "Head Nurse", Shift = "Day", MonthlyGross = 48000 },
                new() { EmpCode = "E104", FullName = "Mohit Jain", Department = "Pharmacy", RoleTitle = "Pharmacist", Shift = "Day", MonthlyGross = 38000 },
                new() { EmpCode = "E105", FullName = "Neha Kapoor", Department = "Laboratory", RoleTitle = "Lab Technician", Shift = "Night", MonthlyGross = 34000 }
            };
            context.Employees.AddRange(employees);
            context.SaveChanges();

            // Seed only December 2026 (1..8 Dec) to keep the database lightweight
            var records = new List<AttendanceRecord>();
            for (int d = 1; d <= 8; d++)
            {
                var date = new DateTime(2026, 12, d);
                if (date.DayOfWeek == DayOfWeek.Sunday) continue;

                foreach (var emp in employees)
                {
                    bool isLate = d == 4 && emp.EmpCode == "E104";
                    bool isAbsent = d == 8 && emp.EmpCode == "E105";
                    bool isLeave = d == 3 && emp.EmpCode == "E103";

                    if (isAbsent || isLeave)
                    {
                        records.Add(new AttendanceRecord
                        {
                            EmployeeId = emp.Id,
                            Date = date,
                            Status = isAbsent ? "A" : "L",
                            HoursWorked = 0
                        });
                    }
                    else
                    {
                        double inT = emp.Shift == "Night" ? 20.0 : (isLate ? 9.6 : 9.0);
                        records.Add(new AttendanceRecord
                        {
                            EmployeeId = emp.Id,
                            Date = date,
                            Status = "P",
                            InTime = inT,
                            OutTime = (inT + 9.0) % 24.0,
                            HoursWorked = 9.0,
                            IsLate = isLate
                        });
                    }
                }
            }

            context.AttendanceRecords.AddRange(records);
            context.SaveChanges();

            var empByCode = employees.ToDictionary(e => e.EmpCode, e => e.Id);
            context.LeaveRequests.AddRange(
                new LeaveRequest { EmployeeId = empByCode["E104"], LeaveType = "Casual", FromDate = new DateTime(2026, 12, 14), ToDate = new DateTime(2026, 12, 14), Reason = "Family function", Status = "Pending" },
                new LeaveRequest { EmployeeId = empByCode["E103"], LeaveType = "Casual", FromDate = new DateTime(2026, 12, 3), ToDate = new DateTime(2026, 12, 3), Reason = "Personal work", Status = "Approved" }
            );
            context.SaveChanges();
        }

        if (!context.PayrollSettings.Any())
        {
            context.PayrollSettings.Add(new PayrollSetting());
            context.SaveChanges();
        }

        if (!context.PayrollRuns.Any())
        {
            context.PayrollRuns.AddRange(
                new PayrollRun { MonthKey = "2026-11", Status = "draft" },
                new PayrollRun { MonthKey = "2026-12", Status = "draft" }
            );
            context.SaveChanges();
        }
    }

    private static void EnsureHrmsTablesExist(AppDbContext context)
    {
        const string sql = """
            IF OBJECT_ID('dbo.Employees', 'U') IS NULL
            BEGIN
                CREATE TABLE Employees (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    EmpCode NVARCHAR(50) NOT NULL UNIQUE,
                    FullName NVARCHAR(150) NOT NULL,
                    Department NVARCHAR(100) NOT NULL,
                    RoleTitle NVARCHAR(100) NOT NULL,
                    Shift NVARCHAR(20) NOT NULL DEFAULT 'Day',
                    MonthlyGross DECIMAL(18,2) NOT NULL,
                    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
                );
            END

            IF OBJECT_ID('dbo.AttendanceRecords', 'U') IS NULL
            BEGIN
                CREATE TABLE AttendanceRecords (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    EmployeeId INT NOT NULL,
                    [Date] DATETIME2 NOT NULL,
                    Status NVARCHAR(10) NOT NULL,
                    InTime FLOAT NULL,
                    OutTime FLOAT NULL,
                    HoursWorked FLOAT NOT NULL DEFAULT 0,
                    IsLate BIT NOT NULL DEFAULT 0,
                    IsManual BIT NOT NULL DEFAULT 0,
                    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE
                );
                CREATE UNIQUE INDEX IX_AttendanceRecords_EmployeeId_Date ON AttendanceRecords(EmployeeId, [Date]);
            END

            IF OBJECT_ID('dbo.LeaveRequests', 'U') IS NULL
            BEGIN
                CREATE TABLE LeaveRequests (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    EmployeeId INT NOT NULL,
                    LeaveType NVARCHAR(30) NOT NULL,
                    FromDate DATETIME2 NOT NULL,
                    ToDate DATETIME2 NOT NULL,
                    Reason NVARCHAR(300) NOT NULL,
                    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
                    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
                    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE
                );
            END

            IF OBJECT_ID('dbo.PayrollSettings', 'U') IS NULL
            BEGIN
                CREATE TABLE PayrollSettings (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    BasicPercent DECIMAL(18,2) NOT NULL,
                    HraPercent DECIMAL(18,2) NOT NULL,
                    OtAfterHours FLOAT NOT NULL,
                    OtMultiplier DECIMAL(18,2) NOT NULL,
                    NightAllowance DECIMAL(18,2) NOT NULL,
                    PfEnabled BIT NOT NULL,
                    PfPercent DECIMAL(18,2) NOT NULL,
                    PfCap DECIMAL(18,2) NOT NULL,
                    EsiEnabled BIT NOT NULL,
                    EsiPercent DECIMAL(18,2) NOT NULL,
                    EsiLimit DECIMAL(18,2) NOT NULL,
                    PtEnabled BIT NOT NULL,
                    PtAmount DECIMAL(18,2) NOT NULL,
                    PtMinEarnings DECIMAL(18,2) NOT NULL,
                    TdsEnabled BIT NOT NULL,
                    StdDeduction DECIMAL(18,2) NOT NULL,
                    CessPercent DECIMAL(18,2) NOT NULL
                );
            END

            IF OBJECT_ID('dbo.SalaryComponents', 'U') IS NULL
            BEGIN
                CREATE TABLE SalaryComponents (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    Name NVARCHAR(150) NOT NULL,
                    ComponentType NVARCHAR(10) NOT NULL,
                    CalcMode NVARCHAR(10) NOT NULL,
                    Value DECIMAL(18,2) NOT NULL
                );
            END

            IF OBJECT_ID('dbo.PayrollRuns', 'U') IS NULL
            BEGIN
                CREATE TABLE PayrollRuns (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    MonthKey NVARCHAR(20) NOT NULL UNIQUE,
                    Status NVARCHAR(20) NOT NULL DEFAULT 'draft',
                    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
                );
            END

            IF OBJECT_ID('dbo.Appointments', 'U') IS NULL
            BEGIN
                CREATE TABLE Appointments (
                    Id INT IDENTITY(1,1) PRIMARY KEY,
                    AppointmentCode NVARCHAR(50) NOT NULL UNIQUE,
                    PatientId INT NOT NULL,
                    DoctorName NVARCHAR(150) NOT NULL,
                    Department NVARCHAR(100) NOT NULL,
                    AppointmentDate DATETIME2 NOT NULL,
                    TimeSlot NVARCHAR(50) NOT NULL,
                    Reason NVARCHAR(300) NOT NULL,
                    Status NVARCHAR(20) NOT NULL DEFAULT 'Scheduled',
                    DoctorNotes NVARCHAR(MAX) NOT NULL DEFAULT '',
                    Prescription NVARCHAR(MAX) NOT NULL DEFAULT '',
                    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
                    FOREIGN KEY (PatientId) REFERENCES Patients(Id) ON DELETE CASCADE
                );
            END
            """;

        context.Database.ExecuteSqlRaw(sql);
    }
}
