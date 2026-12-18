CREATE DATABASE HealthCareAppDb;
GO

USE HealthCareAppDb;
GO

-- Users table
CREATE TABLE Users (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    FullName NVARCHAR(150) NOT NULL,
    Email NVARCHAR(200) NOT NULL UNIQUE,
    PasswordHash NVARCHAR(500) NOT NULL,
    Role NVARCHAR(30) NOT NULL DEFAULT 'Patient',
    Title NVARCHAR(150) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

-- Patients table
CREATE TABLE Patients (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    PatientCode NVARCHAR(50) NOT NULL UNIQUE,
    FullName NVARCHAR(150) NOT NULL,
    DateOfBirth DATETIME2 NULL,
    Age INT NOT NULL,
    Gender NVARCHAR(20) NOT NULL,
    Phone NVARCHAR(50) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    Address NVARCHAR(300) NOT NULL,
    EmergencyContact NVARCHAR(200) NOT NULL,
    BloodGroup NVARCHAR(10) NOT NULL,
    InsuranceProvider NVARCHAR(150) NOT NULL,
    InsurancePolicyNumber NVARCHAR(100) NOT NULL,
    RegistrationType NVARCHAR(20) NOT NULL DEFAULT 'Manual',
    AiRawNotes NVARCHAR(MAX) NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

-- PreAuthorizations table
CREATE TABLE PreAuthorizations (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    RequestCode NVARCHAR(50) NOT NULL UNIQUE,
    PatientId INT NOT NULL,
    InsuranceProvider NVARCHAR(150) NOT NULL,
    PolicyNumber NVARCHAR(100) NOT NULL,
    ProcedureName NVARCHAR(200) NOT NULL,
    DiagnosisCode NVARCHAR(50) NOT NULL,
    EstimatedCost DECIMAL(18, 2) NOT NULL,
    UrgencyLevel NVARCHAR(20) NOT NULL DEFAULT 'Routine',
    ClinicalNotes NVARCHAR(MAX) NOT NULL,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Pending',
    SubmittedBy NVARCHAR(150) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE(),

    FOREIGN KEY (PatientId) REFERENCES Patients(Id) ON DELETE CASCADE
);
GO

-- HRMS Employees table
CREATE TABLE Employees (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmpCode NVARCHAR(50) NOT NULL UNIQUE,
    FullName NVARCHAR(150) NOT NULL,
    Department NVARCHAR(100) NOT NULL,
    RoleTitle NVARCHAR(100) NOT NULL,
    Shift NVARCHAR(20) NOT NULL DEFAULT 'Day',
    MonthlyGross DECIMAL(18, 2) NOT NULL,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

-- HRMS Attendance Records table
CREATE TABLE AttendanceRecords (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    EmployeeId INT NOT NULL,
    Date DATETIME2 NOT NULL,
    Status NVARCHAR(10) NOT NULL,
    InTime FLOAT NULL,
    OutTime FLOAT NULL,
    HoursWorked FLOAT NOT NULL DEFAULT 0,
    IsLate BIT NOT NULL DEFAULT 0,
    IsManual BIT NOT NULL DEFAULT 0,

    FOREIGN KEY (EmployeeId) REFERENCES Employees(Id) ON DELETE CASCADE,
    UNIQUE (EmployeeId, Date)
);
GO

-- HRMS Leave Requests table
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
GO

-- HRMS Payroll Settings table
CREATE TABLE PayrollSettings (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    BasicPercent DECIMAL(18, 2) NOT NULL,
    HraPercent DECIMAL(18, 2) NOT NULL,
    OtAfterHours FLOAT NOT NULL,
    OtMultiplier DECIMAL(18, 2) NOT NULL,
    NightAllowance DECIMAL(18, 2) NOT NULL,
    PfEnabled BIT NOT NULL,
    PfPercent DECIMAL(18, 2) NOT NULL,
    PfCap DECIMAL(18, 2) NOT NULL,
    EsiEnabled BIT NOT NULL,
    EsiPercent DECIMAL(18, 2) NOT NULL,
    EsiLimit DECIMAL(18, 2) NOT NULL,
    PtEnabled BIT NOT NULL,
    PtAmount DECIMAL(18, 2) NOT NULL,
    PtMinEarnings DECIMAL(18, 2) NOT NULL,
    TdsEnabled BIT NOT NULL,
    StdDeduction DECIMAL(18, 2) NOT NULL,
    CessPercent DECIMAL(18, 2) NOT NULL
);
GO

-- HRMS Custom Salary Components table
CREATE TABLE SalaryComponents (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    ComponentType NVARCHAR(10) NOT NULL,
    CalcMode NVARCHAR(10) NOT NULL,
    Value DECIMAL(18, 2) NOT NULL
);
GO

-- HRMS Monthly Payroll Runs table
CREATE TABLE PayrollRuns (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MonthKey NVARCHAR(20) NOT NULL UNIQUE,
    Status NVARCHAR(20) NOT NULL DEFAULT 'draft',
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO

-- Appointments table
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
GO
