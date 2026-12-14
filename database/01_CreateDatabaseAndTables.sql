-- ============================================================================
-- CareFlow Healthcare Database Schema (SQL Server / SQLEXPRESS)
-- Matches HealthCare.Domain Entities & AppDbContext
-- ============================================================================

IF DB_ID(N'HealthCareAppDb') IS NULL
BEGIN
    CREATE DATABASE [HealthCareAppDb];
END
GO

USE [HealthCareAppDb];
GO

-- 1. Users Table
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Users] (
        [Id]           INT            IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [FullName]     NVARCHAR(MAX)  NOT NULL,
        [Email]        NVARCHAR(450)  NOT NULL,
        [PasswordHash] NVARCHAR(MAX)  NOT NULL,
        [Role]         NVARCHAR(30)   NOT NULL CONSTRAINT [DF_Users_Role] DEFAULT N'Patient',
        [Title]        NVARCHAR(MAX)  NOT NULL,
        [CreatedAt]    DATETIME2      NOT NULL CONSTRAINT [DF_Users_CreatedAt] DEFAULT GETUTCDATE()
    );

    CREATE UNIQUE INDEX [IX_Users_Email] ON [dbo].[Users] ([Email]);
END
GO

-- 2. Patients Table
IF OBJECT_ID(N'dbo.Patients', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[Patients] (
        [Id]                    INT            IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [PatientCode]           NVARCHAR(450)  NOT NULL,
        [FullName]              NVARCHAR(150)  NOT NULL,
        [DateOfBirth]           DATETIME2      NULL,
        [Age]                   INT            NOT NULL,
        [Gender]                NVARCHAR(MAX)  NOT NULL,
        [Phone]                 NVARCHAR(MAX)  NOT NULL,
        [Email]                 NVARCHAR(MAX)  NOT NULL,
        [Address]               NVARCHAR(MAX)  NOT NULL,
        [EmergencyContact]      NVARCHAR(MAX)  NOT NULL,
        [BloodGroup]            NVARCHAR(MAX)  NOT NULL,
        [InsuranceProvider]     NVARCHAR(MAX)  NOT NULL,
        [InsurancePolicyNumber] NVARCHAR(MAX)  NOT NULL,
        [RegistrationType]      NVARCHAR(20)   NOT NULL CONSTRAINT [DF_Patients_RegistrationType] DEFAULT N'Manual',
        [AiRawNotes]            NVARCHAR(MAX)  NULL,
        [CreatedAt]             DATETIME2      NOT NULL CONSTRAINT [DF_Patients_CreatedAt] DEFAULT GETUTCDATE(),
        [UpdatedAt]             DATETIME2      NOT NULL CONSTRAINT [DF_Patients_UpdatedAt] DEFAULT GETUTCDATE()
    );

    CREATE UNIQUE INDEX [IX_Patients_PatientCode] ON [dbo].[Patients] ([PatientCode]);
END
GO

-- 3. PreAuthorizations Table
IF OBJECT_ID(N'dbo.PreAuthorizations', N'U') IS NULL
BEGIN
    CREATE TABLE [dbo].[PreAuthorizations] (
        [Id]                INT             IDENTITY(1,1) NOT NULL PRIMARY KEY,
        [RequestCode]       NVARCHAR(450)   NOT NULL,
        [PatientId]         INT             NOT NULL,
        [InsuranceProvider] NVARCHAR(MAX)   NOT NULL,
        [PolicyNumber]      NVARCHAR(MAX)   NOT NULL,
        [ProcedureName]     NVARCHAR(MAX)   NOT NULL,
        [DiagnosisCode]     NVARCHAR(MAX)   NOT NULL,
        [EstimatedCost]     DECIMAL(18, 2)  NOT NULL,
        [UrgencyLevel]      NVARCHAR(MAX)   NOT NULL CONSTRAINT [DF_PreAuth_Urgency] DEFAULT N'Routine',
        [ClinicalNotes]     NVARCHAR(MAX)   NOT NULL,
        [Status]            NVARCHAR(MAX)   NOT NULL CONSTRAINT [DF_PreAuth_Status] DEFAULT N'Pending',
        [SubmittedBy]       NVARCHAR(MAX)   NOT NULL,
        [CreatedAt]         DATETIME2       NOT NULL CONSTRAINT [DF_PreAuth_CreatedAt] DEFAULT GETUTCDATE(),

        CONSTRAINT [FK_PreAuthorizations_Patients_PatientId]
            FOREIGN KEY ([PatientId]) REFERENCES [dbo].[Patients] ([Id])
            ON DELETE CASCADE
    );

    CREATE UNIQUE INDEX [IX_PreAuthorizations_RequestCode] ON [dbo].[PreAuthorizations] ([RequestCode]);
    CREATE INDEX [IX_PreAuthorizations_PatientId] ON [dbo].[PreAuthorizations] ([PatientId]);
END
GO
