USE HealthCareAppDb;
GO

-- Sample Patients
INSERT INTO Patients (
    PatientCode, FullName, DateOfBirth, Age, Gender,
    Phone, Email, Address, EmergencyContact, BloodGroup,
    InsuranceProvider, InsurancePolicyNumber, RegistrationType, AiRawNotes
)
VALUES
('PAT-1001', 'Emily Carter', '1992-04-15', 34, 'Female', '(555) 234-8910', 'emily.carter@email.com', '412 Maplewood Ave, Austin, TX 78701', 'John Carter - (555) 234-1122', 'O+', 'BlueCross BlueShield', 'BCBS-884920', 'Manual', NULL),
('PAT-1002', 'Marcus Alvarez', '1980-11-02', 46, 'Male', '(555) 782-3341', 'm.alvarez@email.com', '89 Oakridge Dr, Austin, TX 78704', 'Elena Alvarez - (555) 782-9900', 'A+', 'Aetna Health', 'AET-441092', 'AI', 'Referral note for Marcus Alvarez, 46yo male, DOB 1980-11-02...'),
('PAT-1003', 'Priya Nair', '1998-07-21', 28, 'Female', '(555) 609-4421', 'priya.nair@email.com', '1205 Cedar Park Blvd, Austin, TX 78717', 'Raj Nair - (555) 609-8877', 'B+', 'UnitedHealthcare', 'UHC-771204', 'Manual', NULL),
('PAT-1004', 'Robert Thompson', '1965-02-10', 61, 'Male', '(555) 391-5508', 'r.thompson@email.com', '77 Sunset Lane, Round Rock, TX 78664', 'Linda Thompson - (555) 391-5509', 'AB+', 'Medicare Plus', 'MED-992184', 'AI', 'Intake message from Robert Thompson, age 61, Male...');
GO

-- Sample Pre-Authorizations
INSERT INTO PreAuthorizations (
    RequestCode, PatientId, InsuranceProvider, PolicyNumber,
    ProcedureName, DiagnosisCode, EstimatedCost, UrgencyLevel,
    ClinicalNotes, Status, SubmittedBy
)
VALUES
('PA-2001', 1, 'BlueCross BlueShield', 'BCBS-884920', 'Knee MRI Scan (Right)', 'M25.561', 1450.00, 'Routine', 'Persistent right knee pain for 6 weeks; orthopedic consult requested imaging.', 'Approved', 'Sarah Jenkins'),
('PA-2002', 2, 'Aetna Health', 'AET-441092', 'Cardiac Stress Echocardiogram', 'R07.9', 2200.00, 'Urgent', 'Chest tightness on exertion; cardiology pre-auth initiated.', 'Pending', 'Sarah Jenkins'),
('PA-2003', 4, 'Medicare Plus', 'MED-992184', 'Physical Therapy (12 Sessions)', 'M54.5', 1800.00, 'Routine', 'Lower back rehabilitation plan post-evaluation.', 'Pending', 'Sarah Jenkins');
GO
