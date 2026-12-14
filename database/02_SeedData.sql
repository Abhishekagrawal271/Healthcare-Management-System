
USE [HealthCareAppDb];
GO

-- Seed Patients
IF NOT EXISTS (SELECT 1 FROM [dbo].[Patients])
BEGIN
    INSERT INTO [dbo].[Patients] (
        [PatientCode], [FullName], [DateOfBirth], [Age], [Gender],
        [Phone], [Email], [Address], [EmergencyContact], [BloodGroup],
        [InsuranceProvider], [InsurancePolicyNumber], [RegistrationType], [AiRawNotes],
        [CreatedAt], [UpdatedAt]
    )
    VALUES
    (
        N'PAT-1001', N'Emily Carter', '1992-04-15', 34, N'Female',
        N'(555) 234-8910', N'emily.carter@email.com', N'412 Maplewood Ave, Austin, TX 78701',
        N'John Carter - (555) 234-1122', N'O+', N'BlueCross BlueShield', N'BCBS-884920',
        N'Manual', NULL, DATEADD(DAY, -3, GETUTCDATE()), DATEADD(DAY, -3, GETUTCDATE())
    ),
    (
        N'PAT-1002', N'Marcus Alvarez', '1980-11-02', 46, N'Male',
        N'(555) 782-3341', N'm.alvarez@email.com', N'89 Oakridge Dr, Austin, TX 78704',
        N'Elena Alvarez - (555) 782-9900', N'A+', N'Aetna Health', N'AET-441092',
        N'AI', N'Referral note for Marcus Alvarez, 46yo male, DOB 1980-11-02...',
        DATEADD(DAY, -1, GETUTCDATE()), DATEADD(DAY, -1, GETUTCDATE())
    ),
    (
        N'PAT-1003', N'Priya Nair', '1998-07-21', 28, N'Female',
        N'(555) 609-4421', N'priya.nair@email.com', N'1205 Cedar Park Blvd, Austin, TX 78717',
        N'Raj Nair - (555) 609-8877', N'B+', N'UnitedHealthcare', N'UHC-771204',
        N'Manual', NULL, DATEADD(HOUR, -3, GETUTCDATE()), DATEADD(HOUR, -3, GETUTCDATE())
    ),
    (
        N'PAT-1004', N'Robert Thompson', '1965-02-10', 61, N'Male',
        N'(555) 391-5508', N'r.thompson@email.com', N'77 Sunset Lane, Round Rock, TX 78664',
        N'Linda Thompson - (555) 391-5509', N'AB+', N'Medicare Plus', N'MED-992184',
        N'AI', N'Intake message from Robert Thompson, age 61, Male...',
        DATEADD(HOUR, -1, GETUTCDATE()), DATEADD(HOUR, -1, GETUTCDATE())
    );
END
GO

-- Seed Pre-Authorizations
IF NOT EXISTS (SELECT 1 FROM [dbo].[PreAuthorizations])
BEGIN
    DECLARE @Pat1 INT = (SELECT [Id] FROM [dbo].[Patients] WHERE [PatientCode] = N'PAT-1001');
    DECLARE @Pat2 INT = (SELECT [Id] FROM [dbo].[Patients] WHERE [PatientCode] = N'PAT-1002');
    DECLARE @Pat4 INT = (SELECT [Id] FROM [dbo].[Patients] WHERE [PatientCode] = N'PAT-1004');

    INSERT INTO [dbo].[PreAuthorizations] (
        [RequestCode], [PatientId], [InsuranceProvider], [PolicyNumber],
        [ProcedureName], [DiagnosisCode], [EstimatedCost], [UrgencyLevel],
        [ClinicalNotes], [Status], [SubmittedBy], [CreatedAt]
    )
    VALUES
    (
        N'PA-2001', @Pat1, N'BlueCross BlueShield', N'BCBS-884920',
        N'Knee MRI Scan (Right)', N'M25.561', 1450.00, N'Routine',
        N'Persistent right knee pain for 6 weeks; orthopedic consult requested imaging.',
        N'Approved', N'Sarah Jenkins', DATEADD(DAY, -2, GETUTCDATE())
    ),
    (
        N'PA-2002', @Pat2, N'Aetna Health', N'AET-441092',
        N'Cardiac Stress Echocardiogram', N'R07.9', 2200.00, N'Urgent',
        N'Chest tightness on exertion; cardiology pre-auth initiated.',
        N'Pending', N'Sarah Jenkins', DATEADD(HOUR, -4, GETUTCDATE())
    ),
    (
        N'PA-2003', @Pat4, N'Medicare Plus', N'MED-992184',
        N'Physical Therapy (12 Sessions)', N'M54.5', 1800.00, N'Routine',
        N'Lower back rehabilitation plan post-evaluation.',
        N'Pending', N'Sarah Jenkins', DATEADD(HOUR, -1, GETUTCDATE())
    );
END
GO
