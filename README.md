# CareFlow Healthcare Application (.NET + React + SQL Server)

A beginner-friendly healthcare management application built with **ASP.NET Core (.NET 10)**, **React (Vite)**, and **SQL Server**.

## Roles
- **Front Desk** *(Implemented)*:
  1. **Dashboard**: View patient-related stats (total patients, today's registrations, AI vs Manual counts, pending/approved pre-authorizations) and recent activity.
  2. **Patient Registration**:
     - **Manual Registration**: Standard demographic intake form.
     - **AI-Powered Registration**: Paste unstructured intake notes or upload a `.txt` file, extract structured patient fields with AI, review/edit, and save.
  3. **Patient Demographics**: Search patients, view full demographic profiles, and edit patient details.
  4. **Pre-Authorization**: Select a patient (auto-fills insurance info), enter procedure/diagnosis/cost/urgency details, submit requests, and filter submitted requests.
- **Admin (HRMS + Hospital Oversight)** *(Implemented)*:
  1. **HRMS Dashboard**: Live attendance summary, department progress bars, punch in/out clock, and attention alerts.
  2. **Attendance**: Monthly shift register (`P`, `H`, `L`, `A`, `WO`, `HO`), click-to-regularize cells, CSV template download, and bulk CSV upload.
  3. **Leave Requests**: Apply for leave and approve/reject pending requests (automatically updates attendance & LOP).
  4. **Payroll**: 4-step monthly salary processing (`Draft` → `Locked` → `Approved` → `Disbursed`), PF/ESI/PT/TDS computation, bank CSV export, and printable payslips.
  5. **Salary Setup & Employees**: Configure Basic/HRA/OT/Night/Statutory rules, custom earnings/deductions, and manage hospital employee directory.
- **Doctor** *(Implemented)*:
  1. **Doctor Dashboard**: View scheduled/completed appointments, add clinical notes & prescriptions (`Consult`), schedule follow-ups, review and approve/deny `Pending` pre-authorizations, and inspect patient records.
  2. **Leave Requests**: Apply for staff leave.
- **Patient** *(Implemented)*:
  1. **Patient Portal**: View demographic & insurance card, update contact info, book appointments, view doctor prescriptions/notes, cancel scheduled visits, and track pre-authorization status.

---

## Project Structure
- `backend/HealthCare.sln` — .NET 10 Solution (Clean Architecture)
  - `backend/HealthCare.Domain` — Core Entities (`User`, `Patient`, `PreAuthorization`)
  - `backend/HealthCare.Application` — DTOs, Interfaces, and Application Services
  - `backend/HealthCare.Infrastructure` — EF Core SQL Server `AppDbContext`, Repositories, `JwtService`, `AiRegistrationService`
  - `backend/HealthCare.Api` — Thin Web API Controllers & Startup (`Program.cs`)
- `database` — Standalone SQL Server scripts (`01_CreateDatabaseAndTables.sql`, `02_SeedData.sql`, `03_AddHrmsTables.sql`)
- `frontend` — React + Vite SPA

---

## How to Run Locally

### 1. Database Setup (SQL Server / `localhost\SQLEXPRESS`)
You can either run the SQL scripts manually in **SSMS** (or via `sqlcmd`), or let `DbInitializer` create and seed the database automatically when the API starts:
```powershell
sqlcmd -S "localhost\SQLEXPRESS" -C -i database\01_CreateDatabaseAndTables.sql
sqlcmd -S "localhost\SQLEXPRESS" -C -i database\02_SeedData.sql
```
*(Demo login users are seeded with PBKDF2-hashed passwords automatically by `DbInitializer` on API startup.)*

### 2. Start the Backend (.NET + SQL Server)
The connection string in `backend/HealthCare.Api/appsettings.json` points to `localhost\SQLEXPRESS` (Windows Authentication, `HealthCareAppDb`).
```powershell
cd backend\HealthCare.Api
dotnet run
```
The API listens on `http://localhost:5289`.

### 3. Start the Frontend (React + Vite)
In a second terminal:
```powershell
cd frontend
npm install
npm run dev
```
Open `http://localhost:5173` in your browser.

---

## Demo Login Accounts
You can click any role card on the login page or sign in manually:

| Role | Username / Email | Password |
| :--- | :--- | :--- |
| **Admin** | `abhi@123` | `abhi@123` |
| **FrontDesk** | `frontdesk@healthcare.local` | `FrontDesk@123` |
| **Doctor** | `doctor@healthcare.local` | `Doctor@123` |
| **Patient** | `patient@healthcare.local` | `Patient@123` |

> **Note on AI Extraction**: Works out of the box using the built-in smart intake parser (`AiRegistrationService.cs`). You can optionally add an OpenAI key under `AiSettings:OpenAiApiKey` in `backend/HealthCare.Api/appsettings.json`.
