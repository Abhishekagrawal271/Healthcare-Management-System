USE HealthCareAppDb;
GO

-- Run this optional script in SSMS if you want to clear old large sample data
-- and restart the .NET API so DbInitializer seeds the minimal Indian starter data.

DELETE FROM Appointments;
DELETE FROM PreAuthorizations;
DELETE FROM Patients;
DELETE FROM LeaveRequests;
DELETE FROM AttendanceRecords;
DELETE FROM Employees;
DELETE FROM PayrollRuns;
DELETE FROM Users;

DBCC CHECKIDENT ('Appointments', RESEED, 0);
DBCC CHECKIDENT ('Patients', RESEED, 0);
DBCC CHECKIDENT ('PreAuthorizations', RESEED, 0);
DBCC CHECKIDENT ('Employees', RESEED, 0);
DBCC CHECKIDENT ('LeaveRequests', RESEED, 0);
GO
