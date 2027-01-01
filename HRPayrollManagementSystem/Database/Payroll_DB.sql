/*=========================================================
    HR & Payroll Management System
    MySQL 8.0+ Real-World Database Schema & Seed Script
=========================================================*/

CREATE DATABASE IF NOT EXISTS hrpayrolldb
    CHARACTER SET utf8mb4
    COLLATE utf8mb4_unicode_ci;

USE hrpayrolldb;

/*=========================================================
    1. DEPARTMENTS
=========================================================*/
CREATE TABLE IF NOT EXISTS Departments (
    DepartmentID INT AUTO_INCREMENT PRIMARY KEY,
    DepartmentCode VARCHAR(10) NULL UNIQUE,
    DepartmentName VARCHAR(100) NOT NULL UNIQUE,
    Description VARCHAR(255) NULL,
    IsActive TINYINT(1) NOT NULL DEFAULT 1,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB;

/*=========================================================
    2. DESIGNATIONS
=========================================================*/
CREATE TABLE IF NOT EXISTS Designations (
    DesignationID INT AUTO_INCREMENT PRIMARY KEY,
    DesignationName VARCHAR(100) NOT NULL,
    DepartmentID INT NOT NULL,
    BaseMinSalary DECIMAL(18,2) NULL,
    BaseMaxSalary DECIMAL(18,2) NULL,
    IsActive TINYINT(1) NOT NULL DEFAULT 1,
    CONSTRAINT FK_Designation_Department
        FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT UQ_Designation_Dept UNIQUE (DesignationName, DepartmentID)
) ENGINE=InnoDB;

/*=========================================================
    3. EMPLOYEES
=========================================================*/
CREATE TABLE IF NOT EXISTS Employees (
    EmployeeID INT AUTO_INCREMENT PRIMARY KEY,
    EmployeeCode VARCHAR(20) NULL UNIQUE,
    FullName VARCHAR(150) NOT NULL,
    DateOfBirth DATE NOT NULL,
    Gender VARCHAR(15) NULL,
    NIC VARCHAR(20) NOT NULL UNIQUE,
    Phone VARCHAR(20) NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    Address VARCHAR(255) NULL,
    DepartmentID INT NOT NULL,
    DesignationID INT NOT NULL,
    JoiningDate DATE NOT NULL,
    EmploymentType VARCHAR(20) NOT NULL DEFAULT 'Permanent',
    BasicSalary DECIMAL(18,2) NOT NULL,
    BankName VARCHAR(100) NULL,
    BankAccountNo VARCHAR(50) NULL,
    EPFNumber VARCHAR(30) NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Active',
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    UpdatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP ON UPDATE CURRENT_TIMESTAMP,
    CONSTRAINT FK_Employee_Department
        FOREIGN KEY (DepartmentID) REFERENCES Departments(DepartmentID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT FK_Employee_Designation
        FOREIGN KEY (DesignationID) REFERENCES Designations(DesignationID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    INDEX IX_Employees_Status (Status),
    INDEX IX_Employees_Dept (DepartmentID)
) ENGINE=InnoDB;

/*=========================================================
    4. USERS (Authentication & Role-Based Access)
=========================================================*/
CREATE TABLE IF NOT EXISTS Users (
    UserID INT AUTO_INCREMENT PRIMARY KEY,
    EmployeeID INT UNIQUE NULL,
    Username VARCHAR(50) NOT NULL UNIQUE,
    PasswordHash VARCHAR(255) NOT NULL,
    Role VARCHAR(20) NOT NULL,
    IsActive TINYINT(1) NOT NULL DEFAULT 1,
    LastLoginAt DATETIME NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT CK_User_Role CHECK (Role IN ('Admin', 'Employee')),
    CONSTRAINT FK_User_Employee
        FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
        ON UPDATE CASCADE ON DELETE SET NULL
) ENGINE=InnoDB;

/*=========================================================
    5. ATTENDANCE
=========================================================*/
CREATE TABLE IF NOT EXISTS Attendance (
    AttendanceID INT AUTO_INCREMENT PRIMARY KEY,
    EmployeeID INT NOT NULL,
    AttendanceDate DATE NOT NULL,
    CheckIn TIME NULL,
    CheckOut TIME NULL,
    TotalHours DECIMAL(5,2) NULL DEFAULT 0.00,
    OvertimeHours DECIMAL(5,2) NULL DEFAULT 0.00,
    Status VARCHAR(20) NOT NULL DEFAULT 'Present',
    Remarks VARCHAR(255) NULL,
    CONSTRAINT FK_Attendance_Employee
        FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT UQ_Attendance UNIQUE (EmployeeID, AttendanceDate),
    INDEX IX_Attendance_Date (AttendanceDate)
) ENGINE=InnoDB;

/*=========================================================
    6. LEAVE BALANCES
=========================================================*/
CREATE TABLE IF NOT EXISTS LeaveBalances (
    BalanceID INT AUTO_INCREMENT PRIMARY KEY,
    EmployeeID INT NOT NULL UNIQUE,
    LeaveYear INT NOT NULL DEFAULT (YEAR(CURDATE())),
    AnnualLeave INT NOT NULL DEFAULT 14,
    CasualLeave INT NOT NULL DEFAULT 7,
    MedicalLeave INT NOT NULL DEFAULT 7,
    CONSTRAINT FK_LeaveBalance_Employee
        FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
        ON UPDATE CASCADE ON DELETE CASCADE
) ENGINE=InnoDB;

/*=========================================================
    7. LEAVE REQUESTS
=========================================================*/
CREATE TABLE IF NOT EXISTS LeaveRequests (
    LeaveID INT AUTO_INCREMENT PRIMARY KEY,
    EmployeeID INT NOT NULL,
    LeaveType VARCHAR(30) NOT NULL,
    FromDate DATE NOT NULL,
    ToDate DATE NOT NULL,
    NumberOfDays INT NOT NULL,
    Reason VARCHAR(500) NULL,
    Status VARCHAR(20) NOT NULL DEFAULT 'Pending',
    ApprovedBy INT NULL,
    ApprovalDate DATE NULL,
    Comments VARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_LeaveRequest_Employee
        FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
        ON UPDATE CASCADE ON DELETE CASCADE,
    CONSTRAINT FK_LeaveRequest_ApprovedBy
        FOREIGN KEY (ApprovedBy) REFERENCES Users(UserID)
        ON UPDATE CASCADE ON DELETE SET NULL,
    INDEX IX_LeaveRequests_Status (Status)
) ENGINE=InnoDB;

/*=========================================================
    8. PAYROLL
=========================================================*/
CREATE TABLE IF NOT EXISTS Payroll (
    PayrollID INT AUTO_INCREMENT PRIMARY KEY,
    EmployeeID INT NOT NULL,
    PayrollMonth INT NOT NULL,
    PayrollYear INT NOT NULL,
    WorkingDays INT NOT NULL DEFAULT 0,
    PresentDays INT NOT NULL DEFAULT 0,
    AbsentDays INT NOT NULL DEFAULT 0,
    BasicSalary DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    Allowance DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    OTAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    EPF DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    EPFEmployer DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    ETF DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    TaxAmount DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    OtherDeductions DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    GrossSalary DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    NetSalary DECIMAL(18,2) NOT NULL DEFAULT 0.00,
    PayrollStatus VARCHAR(20) NOT NULL DEFAULT 'Pending',
    GeneratedBy INT NULL,
    GeneratedDate DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_Payroll_Employee
        FOREIGN KEY (EmployeeID) REFERENCES Employees(EmployeeID)
        ON UPDATE CASCADE ON DELETE RESTRICT,
    CONSTRAINT FK_Payroll_GeneratedBy
        FOREIGN KEY (GeneratedBy) REFERENCES Users(UserID)
        ON UPDATE CASCADE ON DELETE SET NULL,
    CONSTRAINT UQ_Payroll UNIQUE (EmployeeID, PayrollMonth, PayrollYear),
    INDEX IX_Payroll_Period (PayrollYear, PayrollMonth)
) ENGINE=InnoDB;

/*=========================================================
    9. AUDIT LOGS
=========================================================*/
CREATE TABLE IF NOT EXISTS AuditLogs (
    LogID BIGINT AUTO_INCREMENT PRIMARY KEY,
    UserID INT NULL,
    Action VARCHAR(50) NOT NULL,
    EntityName VARCHAR(50) NOT NULL,
    EntityID INT NULL,
    Details VARCHAR(500) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT CURRENT_TIMESTAMP,
    CONSTRAINT FK_AuditLogs_User
        FOREIGN KEY (UserID) REFERENCES Users(UserID)
        ON UPDATE CASCADE ON DELETE SET NULL,
    INDEX IX_AuditLogs_CreatedAt (CreatedAt)
) ENGINE=InnoDB;

/*=========================================================
    SEED DATA
=========================================================*/

INSERT INTO Departments (DepartmentCode, DepartmentName, Description)
VALUES
    ('IT',  'IT',          'Information Technology'),
    ('HR',  'HR',          'Human Resource Department'),
    ('FIN', 'Finance',     'Finance Department'),
    ('ENG', 'Engineering', 'Engineering Department');

INSERT INTO Designations (DesignationName, DepartmentID, BaseMinSalary, BaseMaxSalary)
VALUES
    ('System Analyst',     1, 90000.00, 160000.00),
    ('Software Developer', 1, 75000.00, 150000.00),
    ('HR Executive',       2, 65000.00, 120000.00),
    ('Accountant',         3, 70000.00, 130000.00),
    ('Engineer',           4, 80000.00, 145000.00);

INSERT INTO Employees (
    EmployeeCode, FullName, DateOfBirth, Gender, NIC, Phone, Email, Address,
    DepartmentID, DesignationID, JoiningDate, EmploymentType, BasicSalary,
    BankName, BankAccountNo, EPFNumber, Status
)
VALUES
    (
        'EMP-0001', 'Sarah Fernando', '1992-03-15', 'Female', '925750123V',
        '0772345678', 'sarah.hr@company.com', 'Colombo 03',
        2, 3, CURDATE(), 'Permanent', 95000.00,
        'Commercial Bank', '8001234567', 'EPF-1001', 'Active'
    ),
    (
        'EMP-0002', 'John Doe', '1998-05-10', 'Male', '981231234V',
        '0771234567', 'john.doe@company.com', 'Colombo 05',
        1, 2, CURDATE(), 'Permanent', 75000.00,
        'Sampath Bank', '1009876543', 'EPF-1002', 'Active'
    );

-- Default Login Accounts (Passwords stored as SHA-256 hex digests)
-- Admin:    admin / Admin@123
-- Employee: john  / User@123
INSERT INTO Users (EmployeeID, Username, PasswordHash, Role)
VALUES
    (1, 'admin', SHA2('Admin@123', 256), 'Admin'),
    (2, 'john',  SHA2('User@123',  256), 'Employee');

INSERT INTO LeaveBalances (EmployeeID, LeaveYear, AnnualLeave, CasualLeave, MedicalLeave)
VALUES
    (1, YEAR(CURDATE()), 14, 7, 7),
    (2, YEAR(CURDATE()), 14, 7, 7);
