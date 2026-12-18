USE HealthCareAppDb;
GO

-- Run this script if HealthCareAppDb already exists and only needs HRMS tables.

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

CREATE TABLE SalaryComponents (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name NVARCHAR(150) NOT NULL,
    ComponentType NVARCHAR(10) NOT NULL,
    CalcMode NVARCHAR(10) NOT NULL,
    Value DECIMAL(18, 2) NOT NULL
);
GO

CREATE TABLE PayrollRuns (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    MonthKey NVARCHAR(20) NOT NULL UNIQUE,
    Status NVARCHAR(20) NOT NULL DEFAULT 'draft',
    UpdatedAt DATETIME2 NOT NULL DEFAULT GETUTCDATE()
);
GO
