USE HealthCareAppDb;
GO

-- Sample Patients (minimal starter data)
INSERT INTO Patients (
    PatientCode, FullName, DateOfBirth, Age, Gender,
    Phone, Email, Address, EmergencyContact, BloodGroup,
    InsuranceProvider, InsurancePolicyNumber, RegistrationType, AiRawNotes
)
VALUES
('PAT-1001', 'Ananya Gupta', '1995-06-18', 31, 'Female', '+91 98765 43210', 'ananya.gupta@email.com', '24 Vijay Nagar, Indore, MP 452010', 'Vikas Gupta - +91 98765 11223', 'O+', 'Star Health Insurance', 'STAR-884920', 'Manual', NULL),
('PAT-1002', 'Rohan Kulkarni', '1984-11-05', 42, 'Male', '+91 98220 33441', 'rohan.kulkarni@email.com', '18 Kothrud Road, Pune, MH 411038', 'Meera Kulkarni - +91 98220 99001', 'A+', 'HDFC ERGO Health', 'HDFC-441092', 'AI', 'Referral note for Rohan Kulkarni, 42yo male, DOB 1984-11-05...');
GO

-- Sample Pre-Authorizations
INSERT INTO PreAuthorizations (
    RequestCode, PatientId, InsuranceProvider, PolicyNumber,
    ProcedureName, DiagnosisCode, EstimatedCost, UrgencyLevel,
    ClinicalNotes, Status, SubmittedBy
)
VALUES
('PA-2001', 1, 'Star Health Insurance', 'STAR-884920', 'Knee MRI Scan (Right)', 'M25.561', 8500.00, 'Routine', 'Persistent right knee pain for 4 weeks; orthopedic consult requested imaging.', 'Approved', 'Priya Sharma'),
('PA-2002', 2, 'HDFC ERGO Health', 'HDFC-441092', 'Cardiac Stress Echocardiogram', 'R07.9', 12000.00, 'Urgent', 'Chest discomfort on exertion; cardiology pre-auth initiated.', 'Pending', 'Priya Sharma');
GO

-- Sample HRMS Employees (minimal starter data)
INSERT INTO Employees (EmpCode, FullName, Department, RoleTitle, Shift, MonthlyGross)
VALUES
('E101', 'Abhishek Agrawal', 'Admin', 'HR & System Admin', 'Day', 95000),
('E102', 'Dr. Rajesh Verma', 'Medical', 'Senior Consultant', 'Day', 150000),
('E103', 'Priya Nair', 'Nursing', 'Head Nurse', 'Day', 48000),
('E104', 'Mohit Jain', 'Pharmacy', 'Pharmacist', 'Day', 38000),
('E105', 'Neha Kapoor', 'Laboratory', 'Lab Technician', 'Night', 34000);
GO

-- Sample Leave Requests
INSERT INTO LeaveRequests (EmployeeId, LeaveType, FromDate, ToDate, Reason, Status)
VALUES
(4, 'Casual', '2026-12-14', '2026-12-14', 'Family function', 'Pending'),
(3, 'Casual', '2026-12-03', '2026-12-03', 'Personal work', 'Approved');
GO

-- Default Payroll Settings
INSERT INTO PayrollSettings (
    BasicPercent, HraPercent, OtAfterHours, OtMultiplier, NightAllowance,
    PfEnabled, PfPercent, PfCap, EsiEnabled, EsiPercent, EsiLimit,
    PtEnabled, PtAmount, PtMinEarnings, TdsEnabled, StdDeduction, CessPercent
)
VALUES (50, 20, 9, 2, 300, 1, 12, 1800, 1, 0.75, 21000, 1, 200, 15000, 1, 75000, 4);
GO

-- Sample Payroll Runs
INSERT INTO PayrollRuns (MonthKey, Status)
VALUES
('2026-11', 'draft'),
('2026-12', 'draft');
GO

-- Sample Appointments
INSERT INTO Appointments (
    AppointmentCode, PatientId, DoctorName, Department,
    AppointmentDate, TimeSlot, Reason, Status, DoctorNotes, Prescription
)
VALUES
('APT-3001', 1, 'Dr. Rajesh Verma', 'Medical', DATEADD(DAY, -2, GETDATE()), '10:30 AM', 'Right knee pain follow-up', 'Completed', 'Mild inflammation observed; advised knee MRI and physiotherapy.', 'Tab. Paracetamol 500mg SOS, Ice pack twice daily'),
('APT-3002', 1, 'Dr. Rajesh Verma', 'Medical', DATEADD(DAY, 1, GETDATE()), '11:00 AM', 'MRI report review', 'Scheduled', '', ''),
('APT-3003', 2, 'Dr. Rajesh Verma', 'Medical', GETDATE(), '04:00 PM', 'Chest discomfort evaluation', 'Scheduled', '', '');
GO
