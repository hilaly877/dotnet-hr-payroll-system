# HR & Payroll Management System

A Windows Forms desktop application built with **.NET 10 (`net10.0-windows`)** and **MySQL / MariaDB** for managing employees, departments, attendance, leave workflows, payroll processing, and reporting.

---

## Features

### Authentication & Role-Based Access
- **Login System (`LoginForm`)**: Supports `Admin` and `Employee` roles with `SHA-256` password verification (`PasswordHasher`), `LastLoginAt` tracking, and centralized session state (`UserSession`).
- **Audit Logging (`AuditLogger`)**: Records key system actions (`LOGIN`, `CREATE`/`UPDATE` employee, `SAVE` attendance, `APPROVE`/`REJECT` leave, `PROCESS` payroll) into `AuditLogs`.

### Admin Modules
- **Admin Dashboard (`DashboardForm`)**: Displays real-time KPI cards (Total Employees, Today's Present Count, Pending Leave Requests, Total Departments, Monthly Net Payroll) and a Recent Activities feed.
- **Employee Registration (`EmployeeRegistrationForm`)**: Creates/updates employee profiles, auto-generates `EmployeeCode` (`EMP-000X`), provisions hashed `Users` login credentials, and initializes `LeaveBalances`.
- **Employee Directory (`EmployeeDirectoryForm`)**: Search, filter by department/status, view, edit, or delete employee records.
- **Departments & Designations (`DepartmentDesignationForm`)**: Manage company departments and job designations.
- **Attendance Management (`AttendanceManagementForm`)**: Mark or update daily attendance (`Present`, `Absent`, `Late`, `On Leave`) per department with `CheckIn`, `CheckOut`, and `TotalHours` tracking.
- **Leave Approval (`LeaveApprovalForm`)**: Review pending leave requests, approve or reject with comments, record `ApprovedBy` (`Users.UserID`), and automatically deduct approved days from `LeaveBalances`.
- **Payroll Processing (`PayrollProcessingForm`)**: Load active employees by month/year/department, compute `WorkingDays`, `PresentDays`, `AbsentDays` from `Attendance`, calculate `GrossSalary`, Employee EPF (`8%`), Employer EPF (`12%`), ETF (`3%`), `OtherDeductions`, and `NetSalary`, and preview payslips.
- **Reports Viewer (`ReportViewerForm`)**: Generate Employee List, Attendance, Leave, Payroll, and Payslip reports with date/department/employee filters and CSV export.

### Employee Self-Service Portal
- **Employee Portal (`EmployeePortalForm`)**: Dedicated 3-tab portal for employees:
  - **My Leave**: View remaining Annual, Casual, and Medical leave balances, apply for leave (`LeaveApplicationForm`), and track request statuses/comments.
  - **My Attendance**: View personal attendance history with check-in/out times and total hours.
  - **My Payslips**: View processed payroll history and preview monthly payslips.

---

## Tech Stack

- **Framework**: .NET 10 Windows Forms (`net10.0-windows`)
- **Language**: C#
- **Database**: MySQL 8.0+ / MariaDB (`MySql.Data` `9.7.0`)
- **Configuration**: `appsettings.json` (`DatabaseConfig`)

---

## Project Structure

```text
HRPayrollManagementSystem/
├── .gitignore
├── README.md
└── HRPayrollManagementSystem/
    ├── HRPayrollManagementSystem.slnx
    ├── Database/
    │   └── Payroll_DB.sql
    └── HRPayrollManagementSystem/
        ├── HRPayrollManagementSystem.csproj
        ├── Program.cs
        ├── appsettings.json
        ├── Data/
        │   ├── AuditLogger.cs
        │   └── DatabaseConfig.cs
        ├── Security/
        │   └── PasswordHasher.cs
        ├── Session/
        │   └── UserSession.cs
        ├── UI/
        │   └── Theme.cs
        ├── Forms/
        │   ├── Attendance/
        │   │   └── AttendanceManagementForm.*
        │   ├── Auth/
        │   │   └── LoginForm.*
        │   ├── Dashboard/
        │   │   └── DashboardForm.*
        │   ├── Employees/
        │   │   ├── DepartmentDesignationForm.*
        │   │   ├── EmployeeDirectoryForm.*
        │   │   ├── EmployeePortalForm.*
        │   │   └── EmployeeRegistrationForm.*
        │   ├── Leave/
        │   │   ├── LeaveApplicationForm.*
        │   │   └── LeaveApprovalForm.*
        │   └── Payroll/
        │       ├── PayrollProcessingForm.*
        │       └── ReportViewerForm.*
        ├── Properties/
        └── Resources/
```

---

## Database Schema

The database script ([Payroll_DB.sql](HRPayrollManagementSystem/Database/Payroll_DB.sql)) creates the `hrpayrolldb` database with 9 tables:

- `Departments` — Department codes, names, and descriptions
- `Designations` — Job titles linked to departments with optional salary bands
- `Employees` — Employee personal, employment, bank, and EPF details
- `Users` — Login credentials (`SHA-256` hashes), roles (`Admin` / `Employee`), and login timestamps
- `Attendance` — Daily check-in/out, total hours, overtime hours, and status
- `LeaveBalances` — Annual, Casual, and Medical leave balances per employee/year
- `LeaveRequests` — Leave applications, approval status, approver, and comments
- `Payroll` — Monthly salary calculations, EPF/ETF, deductions, net salary, and status
- `AuditLogs` — Activity trail for authentication and data modifications

---

## Setup & Running Locally

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/10.0) (includes Windows Desktop Runtime)
- **MySQL 8.0+** or **MariaDB** (e.g., via XAMPP) running on `localhost:3306`

### 1. Import the Database
Start MySQL, then import `Payroll_DB.sql`:

```powershell
Get-Content "HRPayrollManagementSystem\Database\Payroll_DB.sql" | mysql -u root
```
*(If using XAMPP on Windows without `mysql` in `PATH`, replace `mysql` with `"C:\xampp\mysql\bin\mysql.exe"`.)*

### 2. Configure Connection String (Optional)
Update [appsettings.json](HRPayrollManagementSystem/HRPayrollManagementSystem/appsettings.json) if your MySQL host, username, or password differs from the default:

```json
{
  "ConnectionStrings": {
    "HRPayrollDB": "server=localhost;database=hrpayrolldb;uid=root;pwd=;"
  }
}
```

### 3. Build & Run
Using the .NET CLI:
```powershell
cd HRPayrollManagementSystem\HRPayrollManagementSystem
dotnet run
```
Or open `HRPayrollManagementSystem\HRPayrollManagementSystem.slnx` in **Visual Studio** and press **F5**.

---

## Default Login Credentials

| Role | Username | Password | Linked Employee |
| :--- | :--- | :--- | :--- |
| **Admin** | `admin` | `Admin@123` | `EMP-0001` (Sarah Fernando) |
| **Employee** | `john` | `User@123` | `EMP-0002` (John Doe) |
