/* =========================
   יצירת בסיס נתונים
   ========================= */
IF DB_ID(N'ShiftDutyDB') IS NULL
BEGIN
    CREATE DATABASE ShiftDutyDB;
END
GO
USE ShiftDutyDB;
GO

/* =========================
   הגדרות כלליות
   ========================= */
SET ANSI_NULLS ON;
SET QUOTED_IDENTIFIER ON;
GO

/* =========================
   ניקוי סכימה (אופציונלי להרצה חוזרת)
   ========================= */
-- מחיקה לפי סדר תלות
IF OBJECT_ID('dbo.AuditLogs', 'U') IS NOT NULL DROP TABLE dbo.AuditLogs;
IF OBJECT_ID('dbo.Requests', 'U') IS NOT NULL DROP TABLE dbo.Requests;
IF OBJECT_ID('dbo.ShiftAssignments', 'U') IS NOT NULL DROP TABLE dbo.ShiftAssignments;
IF OBJECT_ID('dbo.Shifts', 'U') IS NOT NULL DROP TABLE dbo.Shifts;
IF OBJECT_ID('dbo.ShiftTemplates', 'U') IS NOT NULL DROP TABLE dbo.ShiftTemplates;
IF OBJECT_ID('dbo.Employees', 'U') IS NOT NULL DROP TABLE dbo.Employees;
IF OBJECT_ID('dbo.Roles', 'U') IS NOT NULL DROP TABLE dbo.Roles;
IF OBJECT_ID('dbo.Departments', 'U') IS NOT NULL DROP TABLE dbo.Departments;
IF OBJECT_ID('dbo.Locations', 'U') IS NOT NULL DROP TABLE dbo.Locations;
IF OBJECT_ID('dbo.Settings', 'U') IS NOT NULL DROP TABLE dbo.Settings;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

/* =========================
   טבלת משתמשי מערכת (למסך התחברות פשוט)
   ========================= */
CREATE TABLE dbo.Users
(
    Id            UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    UserName      NVARCHAR(50)     NOT NULL,
    PasswordHash  NVARCHAR(200)    NOT NULL, -- שמור כ‑Hash/SHA-256/BCrypt (כרגע טקסט)
    DisplayName   NVARCHAR(100)    NULL,
    IsAdmin       BIT              NOT NULL DEFAULT(0),
    IsActive      BIT              NOT NULL DEFAULT(1),
    CreatedAt     DATETIME2(0)     NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Users PRIMARY KEY (Id),
    CONSTRAINT UQ_Users_UserName UNIQUE (UserName)
);
GO

/* =========================
   ישויות ארגון בסיסיות
   ========================= */
CREATE TABLE dbo.Departments
(
    Id          UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    Name        NVARCHAR(100)    NOT NULL,
    IsActive    BIT              NOT NULL DEFAULT(1),
    CONSTRAINT PK_Departments PRIMARY KEY (Id),
    CONSTRAINT UQ_Departments_Name UNIQUE (Name)
);

CREATE TABLE dbo.Roles
(
    Id          UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    Name        NVARCHAR(100)    NOT NULL,
    IsActive    BIT              NOT NULL DEFAULT(1),
    CONSTRAINT PK_Roles PRIMARY KEY (Id),
    CONSTRAINT UQ_Roles_Name UNIQUE (Name)
);

CREATE TABLE dbo.Locations
(
    Id          UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    Name        NVARCHAR(120)    NOT NULL,
    Address     NVARCHAR(200)    NULL,
    IsActive    BIT              NOT NULL DEFAULT(1),
    CONSTRAINT PK_Locations PRIMARY KEY (Id),
    CONSTRAINT UQ_Locations_Name UNIQUE (Name)
);
GO

/* =========================
   עובדים
   ========================= */
CREATE TABLE dbo.Employees
(
    Id            UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    FullName      NVARCHAR(100)    NOT NULL,
    Phone         NVARCHAR(30)     NULL,
    Email         NVARCHAR(120)    NULL,
    DepartmentId  UNIQUEIDENTIFIER NULL,
    RoleId        UNIQUEIDENTIFIER NULL,
    HireDate      DATE             NULL,
    IsActive      BIT              NOT NULL DEFAULT(1),
    Notes         NVARCHAR(400)    NULL,
    CONSTRAINT PK_Employees PRIMARY KEY (Id),
    CONSTRAINT FK_Employees_Departments FOREIGN KEY (DepartmentId) REFERENCES dbo.Departments(Id),
    CONSTRAINT FK_Employees_Roles       FOREIGN KEY (RoleId)       REFERENCES dbo.Roles(Id)
);
GO

CREATE INDEX IX_Employees_Department ON dbo.Employees(DepartmentId);
CREATE INDEX IX_Employees_Role       ON dbo.Employees(RoleId);
GO

/* =========================
   תבניות משמרת (שם, שעות, צבע)
   ========================= */
CREATE TABLE dbo.ShiftTemplates
(
    Id             UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    Name           NVARCHAR(80)     NOT NULL,   -- למשל: "בוקר", "ערב"
    StartTime      TIME(0)          NOT NULL,   -- שעת התחלה
    EndTime        TIME(0)          NOT NULL,   -- שעת סיום (יכול לגלוש לחצות; טיפול ברמת לוגיקה)
    DurationHours  DECIMAL(4,2)     NOT NULL,   -- אורך משמרת (לנוחות חישובית)
    ColorHex       CHAR(7)          NULL,       -- למשל #3B82F6
    IsActive       BIT              NOT NULL DEFAULT(1),
    CONSTRAINT PK_ShiftTemplates PRIMARY KEY (Id),
    CONSTRAINT CK_ShiftTemplates_Duration CHECK (DurationHours > 0)
);
GO

/* =========================
   משמרות בפועל (תאריך, תבנית, אתר)
   ========================= */
CREATE TABLE dbo.Shifts
(
    Id            UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    ShiftDate     DATE             NOT NULL,
    TemplateId    UNIQUEIDENTIFIER NOT NULL,
    LocationId    UNIQUEIDENTIFIER NULL,
    Notes         NVARCHAR(300)    NULL,
    IsCancelled   BIT              NOT NULL DEFAULT(0),
    CreatedAt     DATETIME2(0)     NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Shifts PRIMARY KEY (Id),
    CONSTRAINT FK_Shifts_ShiftTemplates FOREIGN KEY (TemplateId) REFERENCES dbo.ShiftTemplates(Id),
    CONSTRAINT FK_Shifts_Locations      FOREIGN KEY (LocationId)  REFERENCES dbo.Locations(Id)
);
GO

CREATE INDEX IX_Shifts_Date ON dbo.Shifts(ShiftDate);
CREATE INDEX IX_Shifts_Template ON dbo.Shifts(TemplateId);
CREATE INDEX IX_Shifts_Location ON dbo.Shifts(LocationId);
GO

/* =========================
   שיבוץ עובדים למשמרות
   ========================= */
CREATE TABLE dbo.ShiftAssignments
(
    Id          UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    ShiftId     UNIQUEIDENTIFIER NOT NULL,
    EmployeeId  UNIQUEIDENTIFIER NOT NULL,
    AssignedAt  DATETIME2(0)     NOT NULL DEFAULT SYSUTCDATETIME(),
    AssignedBy  UNIQUEIDENTIFIER NULL, -- Users.Id
    Notes       NVARCHAR(200)    NULL,
    CONSTRAINT PK_ShiftAssignments PRIMARY KEY (Id),
    CONSTRAINT FK_ShiftAssignments_Shifts    FOREIGN KEY (ShiftId)    REFERENCES dbo.Shifts(Id) ON DELETE CASCADE,
    CONSTRAINT FK_ShiftAssignments_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees(Id) ON DELETE CASCADE,
    CONSTRAINT FK_ShiftAssignments_Users     FOREIGN KEY (AssignedBy) REFERENCES dbo.Users(Id)
);
GO

-- אסור אותו עובד פעמיים באותה משמרת
CREATE UNIQUE INDEX UX_ShiftAssignments_Shift_Employee
ON dbo.ShiftAssignments(ShiftId, EmployeeId);
GO

/* =========================
   בקשות עובדים (חופשה/היעדרות/החלפה)
   ========================= */
CREATE TABLE dbo.Requests
(
    Id             UNIQUEIDENTIFIER NOT NULL DEFAULT NEWID(),
    EmployeeId     UNIQUEIDENTIFIER NOT NULL,
    RequestType    NVARCHAR(30)     NOT NULL,   -- 'Vacation' / 'Sick' / 'Swap' / 'Other'
    FromDate       DATE             NOT NULL,
    ToDate         DATE             NOT NULL,
    Status         NVARCHAR(20)     NOT NULL DEFAULT N'Pending', -- Pending/Approved/Rejected
    Reason         NVARCHAR(400)    NULL,
    CreatedAt      DATETIME2(0)     NOT NULL DEFAULT SYSUTCDATETIME(),
    ReviewedBy     UNIQUEIDENTIFIER NULL, -- Users.Id
    ReviewedAt     DATETIME2(0)     NULL,
    CONSTRAINT PK_Requests PRIMARY KEY (Id),
    CONSTRAINT FK_Requests_Employees FOREIGN KEY (EmployeeId) REFERENCES dbo.Employees(Id),
    CONSTRAINT FK_Requests_Users     FOREIGN KEY (ReviewedBy)  REFERENCES dbo.Users(Id),
    CONSTRAINT CK_Requests_Dates CHECK (ToDate >= FromDate)
);
GO

CREATE INDEX IX_Requests_Employee ON dbo.Requests(EmployeeId);
CREATE INDEX IX_Requests_Status   ON dbo.Requests(Status);
GO

/* =========================
   הגדרות מערכת
   ========================= */
CREATE TABLE dbo.Settings
(
    Id           INT IDENTITY(1,1) NOT NULL,
    [Key]        NVARCHAR(100)     NOT NULL,
    [Value]      NVARCHAR(400)     NULL,
    UpdatedAt    DATETIME2(0)      NOT NULL DEFAULT SYSUTCDATETIME(),
    CONSTRAINT PK_Settings PRIMARY KEY (Id),
    CONSTRAINT UQ_Settings_Key UNIQUE ([Key])
);
GO

/* =========================
   לוג פעולות (Audit)
   ========================= */
CREATE TABLE dbo.AuditLogs
(
    Id           BIGINT IDENTITY(1,1) NOT NULL,
    EntityName   NVARCHAR(80)   NOT NULL,  -- Employees/Shifts/Assignments/Requests/Users...
    EntityId     NVARCHAR(50)   NULL,      -- שמור GUID כטקסט
    Action       NVARCHAR(20)   NOT NULL,  -- Create/Update/Delete/Login/Approve...
    PerformedBy  UNIQUEIDENTIFIER NULL,    -- Users.Id
    PerformedAt  DATETIME2(0)   NOT NULL DEFAULT SYSUTCDATETIME(),
    Details      NVARCHAR(500)  NULL,
    CONSTRAINT PK_AuditLogs PRIMARY KEY (Id),
    CONSTRAINT FK_AuditLogs_Users FOREIGN KEY (PerformedBy) REFERENCES dbo.Users(Id)
);
GO

/* =========================
   נתוני דוגמה (Seed)
   ========================= */
-- משתמש אדמין (סיסמה לדוגמה "admin" – שים Hash אמיתי בפרודקשן)
INSERT INTO dbo.Users (UserName, PasswordHash, DisplayName, IsAdmin)
VALUES (N'admin', N'admin', N'מנהל מערכת', 1);

INSERT INTO dbo.Departments (Name) VALUES (N'בטחון'), (N'קבלה'), (N'IT');
INSERT INTO dbo.Roles (Name)       VALUES (N'סייר'), (N'משגיח'), (N'אחראי משמרת');
INSERT INTO dbo.Locations (Name, Address) VALUES 
(N'סניף מרכז', N'רח׳ הראשי 1'), (N'סניף דרום', N'רח׳ הנגב 5');

-- עובדים
DECLARE @dep1 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM dbo.Departments WHERE Name=N'בטחון');
DECLARE @role1 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM dbo.Roles WHERE Name=N'סייר');
INSERT INTO dbo.Employees (FullName, Phone, Email, DepartmentId, RoleId, HireDate)
VALUES 
(N'דנה לוי', N'050-1111111', N'dana@example.com', @dep1, @role1, '2024-01-01'),
(N'נבו איילון', N'052-2222222', N'nevo@example.com', @dep1, @role1, '2024-02-01');

-- תבניות משמרת (בוקר/ערב/לילה)
INSERT INTO dbo.ShiftTemplates (Name, StartTime, EndTime, DurationHours, ColorHex)
VALUES 
(N'בוקר', '07:00', '15:00', 8.00, '#3B82F6'),
(N'ערב',  '15:00', '23:00', 8.00, '#10B981'),
(N'לילה', '23:00', '07:00', 8.00, '#F59E0B'); -- גלישה לחצות – נטפל לוגית

-- משמרות לשבוע הקרוב (דוגמה)
DECLARE @loc UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM dbo.Locations ORDER BY Name);
DECLARE @tMorning UNIQUEIDENTIFIER = (SELECT Id FROM dbo.ShiftTemplates WHERE Name=N'בוקר');
DECLARE @tEvening UNIQUEIDENTIFIER = (SELECT Id FROM dbo.ShiftTemplates WHERE Name=N'ערב');

DECLARE @i INT = 0;
WHILE (@i < 7)
BEGIN
    INSERT INTO dbo.Shifts (ShiftDate, TemplateId, LocationId, Notes)
    VALUES (DATEADD(DAY, @i, CAST(GETDATE() AS DATE)), @tMorning, @loc, N'סיור שגרתי'),
           (DATEADD(DAY, @i, CAST(GETDATE() AS DATE)), @tEvening, @loc, N'סיור ערב');
    SET @i += 1;
END

-- שיבוץ דוגמה
DECLARE @emp1 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM dbo.Employees WHERE FullName=N'דנה לוי');
DECLARE @emp2 UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM dbo.Employees WHERE FullName=N'נבו איילון');
DECLARE @admin UNIQUEIDENTIFIER = (SELECT TOP 1 Id FROM dbo.Users WHERE UserName=N'admin');

INSERT INTO dbo.ShiftAssignments (ShiftId, EmployeeId, AssignedBy)
SELECT TOP 1 s.Id, @emp1, @admin FROM dbo.Shifts s WHERE s.TemplateId=@tMorning ORDER BY s.ShiftDate;

INSERT INTO dbo.ShiftAssignments (ShiftId, EmployeeId, AssignedBy)
SELECT TOP 1 s.Id, @emp2, @admin FROM dbo.Shifts s WHERE s.TemplateId=@tEvening ORDER BY s.ShiftDate;

-- בקשת חופשה לדוגמה
INSERT INTO dbo.Requests (EmployeeId, RequestType, FromDate, ToDate, Reason)
VALUES (@emp1, N'Vacation', CAST(GETDATE() AS DATE), DATEADD(DAY, 2, CAST(GETDATE() AS DATE)), N'חופשה משפחתית');

-- הגדרות מערכת
INSERT INTO dbo.Settings ([Key], [Value]) VALUES
(N'DefaultShiftHours', N'8'),
(N'CompanyName', N'ShiftDuty בע״מ');
GO

/* =========================
   תצפיות/תצוגות (Views) לדוחות
   ========================= */
CREATE OR ALTER VIEW dbo.v_ShiftsWithTemplate AS
SELECT
    s.Id            AS ShiftId,
    s.ShiftDate,
    st.Name         AS TemplateName,
    st.StartTime,
    st.EndTime,
    st.DurationHours,
    l.Name          AS LocationName,
    s.IsCancelled,
    s.Notes
FROM dbo.Shifts s
JOIN dbo.ShiftTemplates st ON st.Id = s.TemplateId
LEFT JOIN dbo.Locations l  ON l.Id = s.LocationId;
GO

CREATE OR ALTER VIEW dbo.v_AssignmentsDetailed AS
SELECT
    sa.Id              AS AssignmentId,
    s.ShiftDate,
    st.Name            AS TemplateName,
    e.FullName         AS EmployeeName,
    d.Name             AS DepartmentName,
    r.Name             AS RoleName,
    l.Name             AS LocationName,
    sa.AssignedAt,
    u.UserName         AS AssignedByUser
FROM dbo.ShiftAssignments sa
JOIN dbo.Shifts s           ON s.Id = sa.ShiftId
JOIN dbo.ShiftTemplates st  ON st.Id = s.TemplateId
JOIN dbo.Employees e        ON e.Id = sa.EmployeeId
LEFT JOIN dbo.Departments d ON d.Id = e.DepartmentId
LEFT JOIN dbo.Roles r       ON r.Id = e.RoleId
LEFT JOIN dbo.Locations l   ON l.Id = s.LocationId
LEFT JOIN dbo.Users u       ON u.Id = sa.AssignedBy;
GO
