/* ================================
   Employees — טבלת עובדים
   ================================ */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Employees' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[Employees](
        [Id]        UNIQUEIDENTIFIER NOT NULL DEFAULT (NEWID()), -- מפתח GUID
        [FullName]  NVARCHAR(100)    NOT NULL,                   -- שם מלא
        [Email]     NVARCHAR(200)    NOT NULL,                   -- אימייל (ייחודי)
        [Phone]     NVARCHAR(30)     NULL,                       -- טלפון
        [Role]      NVARCHAR(30)     NOT NULL,                   -- תפקיד
        [HireDate]  DATE             NULL,                       -- תאריך קליטה
        [Active]    BIT              NOT NULL DEFAULT (1),       -- פעיל/לא פעיל
        CONSTRAINT [PK_Employees] PRIMARY KEY CLUSTERED ([Id] ASC),
        CONSTRAINT [UQ_Employees_Email] UNIQUE NONCLUSTERED ([Email] ASC)
    );
    CREATE NONCLUSTERED INDEX [IX_Employees_FullName] ON [dbo].[Employees]([FullName] ASC);
END
GO

/* ================================
   Shifts — סוגי משמרות
   ================================ */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Shifts' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[Shifts](
        [ShiftId]      INT IDENTITY(1,1) NOT NULL,  -- מזהה רץ
        [Name]         NVARCHAR(50)      NOT NULL,  -- שם משמרת (בוקר/ערב/לילה)
        [StartTime]    TIME              NOT NULL,  -- שעת התחלה
        [EndTime]      TIME              NOT NULL,  -- שעת סיום
        [DefaultHours] DECIMAL(4,2)      NOT NULL,  -- שעות דיפולט (למשל 8.00)
        CONSTRAINT [PK_Shifts] PRIMARY KEY CLUSTERED ([ShiftId] ASC),
        CONSTRAINT [UQ_Shifts_Name] UNIQUE ([Name])
    );
END
GO

/* ================================
   ShiftAssignments — שיבוצים ביומן
   עובד יכול להיות משובץ פעם אחת ביום
   ================================ */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ShiftAssignments' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[ShiftAssignments](
        [AssignId]   INT IDENTITY(1,1)  NOT NULL,  -- מזהה רץ
        [EmployeeId] UNIQUEIDENTIFIER    NOT NULL,  -- FK -> Employees(Id)
        [ShiftId]    INT                 NOT NULL,  -- FK -> Shifts(ShiftId)
        [WorkDate]   DATE                NOT NULL,  -- תאריך שיבוץ
        [Approved]   BIT                 NOT NULL DEFAULT (0), -- אושר?
        CONSTRAINT [PK_ShiftAssignments] PRIMARY KEY CLUSTERED ([AssignId] ASC),
        CONSTRAINT [FK_Assign_Emp]   FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([Id]),
        CONSTRAINT [FK_Assign_Shift] FOREIGN KEY ([ShiftId])    REFERENCES [dbo].[Shifts]([ShiftId]),
        CONSTRAINT [UQ_Assign_Unique] UNIQUE ([EmployeeId], [WorkDate]) -- עובד פעם ביום
    );
    CREATE NONCLUSTERED INDEX [IX_Assign_WorkDate] ON [dbo].[ShiftAssignments]([WorkDate] ASC);
END
GO

/* ================================
   WorkLogs — נוכחות בפועל (אופציונלי אך שימושי)
   ================================ */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'WorkLogs' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[WorkLogs](
        [LogId]      INT IDENTITY(1,1)  NOT NULL,  -- מזהה רץ
        [EmployeeId] UNIQUEIDENTIFIER    NOT NULL,  -- FK -> Employees
        [WorkDate]   DATE                NOT NULL,  -- תאריך עבודה
        [StartAt]    DATETIME            NULL,      -- התחלה בפועל
        [EndAt]      DATETIME            NULL,      -- סיום בפועל
        [TotalHours] DECIMAL(5,2)        NULL,      -- שעות (אם מחשבים ידנית)
        [IsWeekend]  BIT                 NOT NULL DEFAULT (0), -- שבת/חג
        [IsNight]    BIT                 NOT NULL DEFAULT (0), -- לילה
        [Notes]      NVARCHAR(200)       NULL,      -- הערות
        CONSTRAINT [PK_WorkLogs] PRIMARY KEY CLUSTERED ([LogId] ASC),
        CONSTRAINT [FK_WorkLogs_Emp] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([Id]),
        CONSTRAINT [UQ_WorkLog_Unique] UNIQUE ([EmployeeId], [WorkDate]) -- רישום יחיד ליום
    );
    CREATE NONCLUSTERED INDEX [IX_WorkLogs_Date] ON [dbo].[WorkLogs]([WorkDate] ASC);
END
GO

/* ================================
   AdminUsers — משתמשי מנהל (לכניסה לממשק)
   סיסמה נשמרת כהאש SHA2_256
   ================================ */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AdminUsers' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[AdminUsers](
        [AdminId]      INT IDENTITY(1,1) NOT NULL,  -- מזהה
        [Username]     NVARCHAR(50)      NOT NULL,  -- שם משתמש (ייחודי)
        [PasswordHash] VARBINARY(64)     NOT NULL,  -- HASHBYTES('SHA2_256', ...)
        [IsActive]     BIT               NOT NULL DEFAULT (1),
        CONSTRAINT [PK_AdminUsers] PRIMARY KEY CLUSTERED ([AdminId] ASC),
        CONSTRAINT [UQ_AdminUsers_Username] UNIQUE ([Username])
    );
END
GO

/* יצירת משתמש מנהל ברירת מחדל: admin / admin123  (שנה אחרי הכניסה) */
IF NOT EXISTS (SELECT 1 FROM dbo.AdminUsers WHERE Username = N'admin')
BEGIN
    INSERT INTO dbo.AdminUsers (Username, PasswordHash, IsActive)
    VALUES (N'admin', HASHBYTES('SHA2_256', CONVERT(VARBINARY(200), N'admin123')), 1);
END
GO

/* ================================
   SystemSettings — הגדרות מערכת כלליות
   ================================ */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'SystemSettings' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[SystemSettings](
        [SettingKey]   NVARCHAR(50)  NOT NULL,  -- מפתח (למשל DefaultShiftHours)
        [SettingValue] NVARCHAR(200) NOT NULL,  -- ערך כמחרוזת
        CONSTRAINT [PK_SystemSettings] PRIMARY KEY ([SettingKey])
    );
END
GO

/* ערך דיפולט לאורך משמרת (שעות) */
IF NOT EXISTS (SELECT 1 FROM dbo.SystemSettings WHERE SettingKey = N'DefaultShiftHours')
BEGIN
    INSERT INTO dbo.SystemSettings(SettingKey, SettingValue) VALUES (N'DefaultShiftHours', N'8.00');
END
GO

/* ================================
   UploadedFiles — קבצים שהועלו (אופציונלי)
   ================================ */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'UploadedFiles' AND schema_id = SCHEMA_ID('dbo'))
BEGIN
    CREATE TABLE [dbo].[UploadedFiles](
        [FileId]       INT IDENTITY(1,1) NOT NULL,   -- מזהה קובץ
        [EmployeeId]   UNIQUEIDENTIFIER   NOT NULL,   -- FK -> Employees
        [FileName]     NVARCHAR(200)      NOT NULL,   -- שם תצוגה
        [RelativePath] NVARCHAR(300)      NOT NULL,   -- נתיב יחסי בשרת (~/Uploads/…)
        [UploadedAt]   DATETIME           NOT NULL DEFAULT (GETDATE()),
        CONSTRAINT [PK_UploadedFiles] PRIMARY KEY CLUSTERED ([FileId] ASC),
        CONSTRAINT [FK_UploadedFiles_Employees] FOREIGN KEY ([EmployeeId]) REFERENCES [dbo].[Employees]([Id])
    );
END
GO
