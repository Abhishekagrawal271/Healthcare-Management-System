USE HealthCareAppDb;
GO

-- Run this script if HealthCareAppDb already exists and only needs the Appointments table.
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
