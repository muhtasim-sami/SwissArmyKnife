/* =========================================================================
   SwissArmyKnife — Complete Database Setup
   -------------------------------------------------------------------------
   Idempotent: safe to run on a fresh database or on an existing one.
   Creates every table, index, FK, and seeds the five application roles
   (Admin, PremiumUser, RegularUser, Viewer, ToolManager) with fixed IDs.

   Usage:
     sqlcmd -S localhost -E -i 00_Setup_Database.sql
   Or:
     Open in SSMS / Azure Data Studio → Execute.

   If the database itself does not exist, uncomment the CREATE DATABASE
   block below (lines 20-25) before running.
   ========================================================================= */

-- Uncomment these five lines if SwissArmyKnife DB does not yet exist:
-- IF NOT EXISTS (SELECT 1 FROM sys.databases WHERE name = 'SwissArmyKnife')
-- BEGIN
--     CREATE DATABASE SwissArmyKnife;
-- END
-- GO

USE SwissArmyKnife;
GO

SET NOCOUNT ON;
GO

/* -------------------------------------------------------------------------
   1. Roles
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Roles')
BEGIN
    CREATE TABLE dbo.Roles (
        RoleId      INT IDENTITY(1,1) PRIMARY KEY,
        Name        NVARCHAR(50) NOT NULL UNIQUE,
        Description NVARCHAR(256) NULL
    );
END
GO

/* -------------------------------------------------------------------------
   2. Users
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Users')
BEGIN
    CREATE TABLE dbo.Users (
        UserId       INT IDENTITY(1,1) PRIMARY KEY,
        Username     NVARCHAR(100) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(256) NOT NULL,
        Email        NVARCHAR(256) NULL,
        RoleId       INT NOT NULL,
        IsActive     BIT NOT NULL DEFAULT(1),
        CreatedAt    DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        LastLogin    DATETIME2 NULL,
        CONSTRAINT FK_Users_Roles FOREIGN KEY (RoleId) REFERENCES dbo.Roles(RoleId)
    );
    CREATE INDEX IX_Users_RoleId ON dbo.Users(RoleId);
END
GO

/* -------------------------------------------------------------------------
   3. Scans
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Scans')
BEGIN
    CREATE TABLE dbo.Scans (
        ScanId          INT IDENTITY(1,1) PRIMARY KEY,
        UserId          INT NULL,
        Type            NVARCHAR(20) NOT NULL,
        Target          NVARCHAR(512) NOT NULL,
        Mode            NVARCHAR(50) NULL,
        Options         NVARCHAR(MAX) NULL,
        StartTime       DATETIME2 NULL,
        EndTime         DATETIME2 NULL,
        Status          NVARCHAR(20) NOT NULL,
        ResultReference NVARCHAR(512) NULL,
        Notes           NVARCHAR(500) NULL,
        CreatedAt       DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Scans_Users FOREIGN KEY (UserId)
            REFERENCES dbo.Users(UserId) ON DELETE SET NULL
    );
    CREATE INDEX IX_Scans_UserId    ON dbo.Scans(UserId);
    CREATE INDEX IX_Scans_Status    ON dbo.Scans(Status);
    CREATE INDEX IX_Scans_StartTime ON dbo.Scans(StartTime);
END
GO

-- If Scans already exists from an older run, ensure Notes column is present
IF NOT EXISTS (
    SELECT 1 FROM sys.columns
    WHERE object_id = OBJECT_ID('dbo.Scans') AND name = 'Notes')
BEGIN
    ALTER TABLE dbo.Scans ADD Notes NVARCHAR(500) NULL;
END
GO

/* -------------------------------------------------------------------------
   4. HostResults
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'HostResults')
BEGIN
    CREATE TABLE dbo.HostResults (
        HostResultId INT IDENTITY(1,1) PRIMARY KEY,
        ScanId       INT NOT NULL,
        IpAddress    NVARCHAR(50) NOT NULL,
        Hostname     NVARCHAR(256) NULL,
        IsAlive      BIT NOT NULL,
        PingMs       INT NULL,
        OsHint       NVARCHAR(128) NULL,
        ScanTime     DATETIME2 NOT NULL,
        CONSTRAINT FK_HostResults_Scans FOREIGN KEY (ScanId)
            REFERENCES dbo.Scans(ScanId) ON DELETE CASCADE
    );
    CREATE INDEX IX_HostResults_ScanId ON dbo.HostResults(ScanId);
END
GO

/* -------------------------------------------------------------------------
   5. PortResults
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'PortResults')
BEGIN
    CREATE TABLE dbo.PortResults (
        PortResultId INT IDENTITY(1,1) PRIMARY KEY,
        HostResultId INT NOT NULL,
        Port         INT NOT NULL,
        Protocol     NVARCHAR(10) NOT NULL,
        ServiceName  NVARCHAR(100) NULL,
        Banner       NVARCHAR(MAX) NULL,
        ResponseMs   INT NULL,
        CONSTRAINT FK_PortResults_HostResults FOREIGN KEY (HostResultId)
            REFERENCES dbo.HostResults(HostResultId) ON DELETE CASCADE
    );
    CREATE INDEX IX_PortResults_HostResultId ON dbo.PortResults(HostResultId);
    CREATE INDEX IX_PortResults_Port         ON dbo.PortResults(Port);
END
GO

/* -------------------------------------------------------------------------
   6. SSHScanResults
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'SSHScanResults')
BEGIN
    CREATE TABLE dbo.SSHScanResults (
        SSHScanId       INT IDENTITY(1,1) PRIMARY KEY,
        ScanId          INT NOT NULL,
        Host            NVARCHAR(128) NOT NULL,
        Port            INT NOT NULL,
        IsOpen          BIT NOT NULL,
        Banner          NVARCHAR(MAX) NULL,
        SoftwareVersion NVARCHAR(256) NULL,
        ProtocolVersion NVARCHAR(50) NULL,
        Implementation  NVARCHAR(128) NULL,
        ResponseMs      INT NULL,
        OsHint          NVARCHAR(128) NULL,
        ScanTime        DATETIME2 NOT NULL,
        Findings        NVARCHAR(MAX) NULL,
        AlgorithmLists  NVARCHAR(MAX) NULL,
        CONSTRAINT FK_SSHScanResults_Scans FOREIGN KEY (ScanId)
            REFERENCES dbo.Scans(ScanId) ON DELETE CASCADE
    );
    CREATE INDEX IX_SSHScanResults_ScanId    ON dbo.SSHScanResults(ScanId);
    CREATE INDEX IX_SSHScanResults_Host_Port ON dbo.SSHScanResults(Host, Port);
END
GO

/* -------------------------------------------------------------------------
   7. WebAuditResults
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'WebAuditResults')
BEGIN
    CREATE TABLE dbo.WebAuditResults (
        WebAuditId  INT IDENTITY(1,1) PRIMARY KEY,
        ScanId      INT NOT NULL,
        Url         NVARCHAR(512) NOT NULL,
        StatusCode  INT NULL,
        Headers     NVARCHAR(MAX) NULL,
        BodySnippet NVARCHAR(MAX) NULL,
        Findings    NVARCHAR(MAX) NULL,
        ScanTime    DATETIME2 NOT NULL,
        CONSTRAINT FK_WebAuditResults_Scans FOREIGN KEY (ScanId)
            REFERENCES dbo.Scans(ScanId) ON DELETE CASCADE
    );
    CREATE INDEX IX_WebAuditResults_ScanId ON dbo.WebAuditResults(ScanId);
    CREATE INDEX IX_WebAuditResults_Url    ON dbo.WebAuditResults(Url);
END
GO

/* -------------------------------------------------------------------------
   8. Findings
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Findings')
BEGIN
    CREATE TABLE dbo.Findings (
        FindingId   INT IDENTITY(1,1) PRIMARY KEY,
        ScanId      INT NOT NULL,
        Severity    NVARCHAR(20) NOT NULL,
        Category    NVARCHAR(50) NULL,
        Description NVARCHAR(MAX) NOT NULL,
        Remediation NVARCHAR(MAX) NULL,
        CreatedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Findings_Scans FOREIGN KEY (ScanId)
            REFERENCES dbo.Scans(ScanId) ON DELETE CASCADE
    );
    CREATE INDEX IX_Findings_ScanId   ON dbo.Findings(ScanId);
    CREATE INDEX IX_Findings_Severity ON dbo.Findings(Severity);
END
GO

/* -------------------------------------------------------------------------
   9. Reports
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Reports')
BEGIN
    CREATE TABLE dbo.Reports (
        ReportId    INT IDENTITY(1,1) PRIMARY KEY,
        ScanId      INT NULL,
        UserId      INT NULL,
        Title       NVARCHAR(256) NOT NULL,
        ContentPath NVARCHAR(512) NULL,
        Content     NVARCHAR(MAX) NULL,
        Format      NVARCHAR(10) NOT NULL,
        CreatedAt   DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_Reports_Scans FOREIGN KEY (ScanId)
            REFERENCES dbo.Scans(ScanId) ON DELETE SET NULL,
        CONSTRAINT FK_Reports_Users FOREIGN KEY (UserId)
            REFERENCES dbo.Users(UserId) ON DELETE SET NULL
    );
    CREATE INDEX IX_Reports_ScanId ON dbo.Reports(ScanId);
    CREATE INDEX IX_Reports_UserId ON dbo.Reports(UserId);
END
GO

/* -------------------------------------------------------------------------
   10. SavedConfigs
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'SavedConfigs')
BEGIN
    CREATE TABLE dbo.SavedConfigs (
        ConfigId  INT IDENTITY(1,1) PRIMARY KEY,
        UserId    INT NOT NULL,
        Name      NVARCHAR(150) NOT NULL,
        Options   NVARCHAR(MAX) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_SavedConfigs_Users FOREIGN KEY (UserId)
            REFERENCES dbo.Users(UserId) ON DELETE CASCADE
    );
    CREATE INDEX IX_SavedConfigs_UserId ON dbo.SavedConfigs(UserId);
END
GO

/* -------------------------------------------------------------------------
   11. ScheduledScans
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ScheduledScans')
BEGIN
    CREATE TABLE dbo.ScheduledScans (
        ScheduleId     INT IDENTITY(1,1) PRIMARY KEY,
        UserId         INT NOT NULL,
        Name           NVARCHAR(150) NOT NULL,
        ScanOptions    NVARCHAR(MAX) NOT NULL,
        CronExpression NVARCHAR(128) NULL,
        NextRun        DATETIME2 NULL,
        Enabled        BIT NOT NULL DEFAULT(1),
        CreatedAt      DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_ScheduledScans_Users FOREIGN KEY (UserId)
            REFERENCES dbo.Users(UserId) ON DELETE CASCADE
    );
    CREATE INDEX IX_ScheduledScans_UserId ON dbo.ScheduledScans(UserId);
    CREATE INDEX IX_ScheduledScans_NextRun ON dbo.ScheduledScans(NextRun);
END
GO

/* -------------------------------------------------------------------------
   12. ExportLogs
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'ExportLogs')
BEGIN
    CREATE TABLE dbo.ExportLogs (
        ExportId  INT IDENTITY(1,1) PRIMARY KEY,
        ReportId  INT NULL,
        UserId    INT NULL,
        Format    NVARCHAR(10) NOT NULL,
        Path      NVARCHAR(512) NOT NULL,
        CreatedAt DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_ExportLogs_Reports FOREIGN KEY (ReportId)
            REFERENCES dbo.Reports(ReportId) ON DELETE SET NULL,
        CONSTRAINT FK_ExportLogs_Users FOREIGN KEY (UserId)
            REFERENCES dbo.Users(UserId) ON DELETE SET NULL
    );
    CREATE INDEX IX_ExportLogs_ReportId ON dbo.ExportLogs(ReportId);
    CREATE INDEX IX_ExportLogs_UserId   ON dbo.ExportLogs(UserId);
END
GO

/* -------------------------------------------------------------------------
   13. AuditLog
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'AuditLog')
BEGIN
    CREATE TABLE dbo.AuditLog (
        AuditId    INT IDENTITY(1,1) PRIMARY KEY,
        UserId     INT NULL,
        Action     NVARCHAR(100) NOT NULL,
        TargetType NVARCHAR(50) NULL,
        TargetId   NVARCHAR(100) NULL,
        Details    NVARCHAR(MAX) NULL,
        CreatedAt  DATETIME2 NOT NULL DEFAULT SYSUTCDATETIME(),
        CONSTRAINT FK_AuditLog_Users FOREIGN KEY (UserId)
            REFERENCES dbo.Users(UserId) ON DELETE SET NULL
    );
    CREATE INDEX IX_AuditLog_UserId    ON dbo.AuditLog(UserId);
    CREATE INDEX IX_AuditLog_CreatedAt ON dbo.AuditLog(CreatedAt);
END
GO

/* -------------------------------------------------------------------------
   14. Role seeds — fixed IDs, matches SQLQuery3.sql
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM dbo.Roles WHERE RoleId = 1)
BEGIN
    SET IDENTITY_INSERT dbo.Roles ON;

    INSERT INTO dbo.Roles (RoleId, Name, Description) VALUES
        (1, 'Admin',       'Full system control and user management'),
        (2, 'PremiumUser', 'Full access to all scanning tools and features'),
        (3, 'RegularUser', 'Basic scanning tools with limited features'),
        (4, 'Viewer',      'Read-only access to assigned reports'),
        (5, 'ToolManager', 'Tool configuration and management');

    SET IDENTITY_INSERT dbo.Roles OFF;

    DBCC CHECKIDENT ('dbo.Roles', RESEED, 5);
END
GO

/* -------------------------------------------------------------------------
   15. Optional seed admin user
   -------------------------------------------------------------------------
   Password below is "12345Aa@" hashed with SHA-256 + Base64 (matches
   DatabaseQueries.HashPassword). Uncomment to create the first admin so you
   can log in immediately after a fresh install, then change the password.
   ------------------------------------------------------------------------- */
-- IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
-- BEGIN
--     DECLARE @pwd NVARCHAR(256);
--     SET @pwd = CONVERT(NVARCHAR(256),
--         HASHBYTES('SHA2_256', '12345Aa@'), 1);
--     INSERT INTO dbo.Users (Username, PasswordHash, Email, RoleId, IsActive, CreatedAt)
--     VALUES ('admin', @pwd, 'admin@swissarmyknife.local', 1, 1, SYSUTCDATETIME());
-- END
-- GO

/* -------------------------------------------------------------------------
   Seed default users — one per role
   -------------------------------------------------------------------------
   Passwords (in plaintext, for your reference only):

     admin        / Admin@12345
     premium      / Premium@12345
     regular      / Regular@12345
     viewer       / Viewer@12345
     toolmanager  / ToolManager@12345

   Hashes below were computed with:
       Base64( SHA256( UTF8( password ) ) )
   which is what DatabaseQueries.HashPassword() does.

   All accounts are created IsActive = 1 and are idempotent — if the
   username already exists, nothing happens.

   CHANGE THESE PASSWORDS IMMEDIATELY in production.
   ------------------------------------------------------------------------- */

-- admin
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'admin')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Email, RoleId, IsActive, CreatedAt)
    VALUES (
        'admin',
        'byy53Y9LZeJOHD8/pbxXmCNJI38Rq86s1Fu8t01iHCU=',
        'admin@swissarmyknife.local',
        (SELECT RoleId FROM dbo.Roles WHERE Name = 'Admin'),
        1,
        SYSUTCDATETIME()
    );
END
GO
-- premium
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'premium')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Email, RoleId, IsActive, CreatedAt)
    VALUES (
        'premium',
        'G1V56vrbLk2I8JUZoVSyyWVJjT14Jy2CbhfqX2KVQAY=',
        'premium@swissarmyknife.local',
        (SELECT RoleId FROM dbo.Roles WHERE Name = 'PremiumUser'),
        1,
        SYSUTCDATETIME()
    );
END
GO

-- regular
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'regular')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Email, RoleId, IsActive, CreatedAt)
    VALUES (
        'regular',
        '8ud3+fkVehhGfNoFOCDijRKze0TUux8u7kjg1Ohdibc=',
        'regular@swissarmyknife.local',
        (SELECT RoleId FROM dbo.Roles WHERE Name = 'RegularUser'),
        1,
        SYSUTCDATETIME()
    );
END
GO

-- viewer
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'viewer')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Email, RoleId, IsActive, CreatedAt)
    VALUES (
        'viewer',
        '31unnAexlmLdWaQGMb4dCRAAO/fnxvXJIYn4PFLon9w=',
        'viewer@swissarmyknife.local',
        (SELECT RoleId FROM dbo.Roles WHERE Name = 'Viewer'),
        1,
        SYSUTCDATETIME()
    );
END
GO

-- toolmanager
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Username = 'toolmanager')
BEGIN
    INSERT INTO dbo.Users (Username, PasswordHash, Email, RoleId, IsActive, CreatedAt)
    VALUES (
        'toolmanager',
        'qlh5sxFiRy+CCZQlYNc3JFw0E9hwuMgGZGAd7JFcE8A=',
        'toolmanager@swissarmyknife.local',
        (SELECT RoleId FROM dbo.Roles WHERE Name = 'ToolManager'),
        1,
        SYSUTCDATETIME()
    );
END
GO

/* -------------------------------------------------------------------------
   Verification
   ------------------------------------------------------------------------- */
SELECT u.UserId, u.Username, u.Email, r.Name AS Role, u.IsActive
FROM dbo.Users u
INNER JOIN dbo.Roles r ON u.RoleId = r.RoleId
WHERE u.Username IN ('admin','premium','regular','viewer','toolmanager')
ORDER BY u.UserId;
GO

/* -------------------------------------------------------------------------
   16. Verification
   ------------------------------------------------------------------------- */
SELECT 'Tables'  AS Kind, COUNT(*) AS Count FROM sys.tables
UNION ALL
SELECT 'Roles',   COUNT(*) FROM dbo.Roles
UNION ALL
SELECT 'Users',   COUNT(*) FROM dbo.Users;
GO


