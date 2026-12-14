/* =========================================================================
   SwissArmyKnife — Database Reset
   -------------------------------------------------------------------------
   Drops every application table and re-seeds the five fixed roles.
   Useful for a clean slate before onboarding a new machine or re-running
   the full setup script.

   WARNING: destroys all users, scans, reports, audit logs. Irreversible.

   Usage (SSMS): open, review, F5.
   Usage (PowerShell): see Reset-Database.ps1 in the same folder.
   ========================================================================= */

USE SwissArmyKnife;
GO

SET NOCOUNT ON;
GO

/* -------------------------------------------------------------------------
   Drop tables in dependency order (children first, then parents)
   ------------------------------------------------------------------------- */
IF OBJECT_ID('dbo.ExportLogs',    'U') IS NOT NULL DROP TABLE dbo.ExportLogs;
GO
IF OBJECT_ID('dbo.Reports',       'U') IS NOT NULL DROP TABLE dbo.Reports;
GO
IF OBJECT_ID('dbo.Findings',      'U') IS NOT NULL DROP TABLE dbo.Findings;
GO
IF OBJECT_ID('dbo.WebAuditResults','U') IS NOT NULL DROP TABLE dbo.WebAuditResults;
GO
IF OBJECT_ID('dbo.SSHScanResults','U') IS NOT NULL DROP TABLE dbo.SSHScanResults;
GO
IF OBJECT_ID('dbo.PortResults',   'U') IS NOT NULL DROP TABLE dbo.PortResults;
GO
IF OBJECT_ID('dbo.HostResults',   'U') IS NOT NULL DROP TABLE dbo.HostResults;
GO
IF OBJECT_ID('dbo.Scans',         'U') IS NOT NULL DROP TABLE dbo.Scans;
GO
IF OBJECT_ID('dbo.SavedConfigs',  'U') IS NOT NULL DROP TABLE dbo.SavedConfigs;
GO
IF OBJECT_ID('dbo.ScheduledScans','U') IS NOT NULL DROP TABLE dbo.ScheduledScans;
GO
IF OBJECT_ID('dbo.AuditLog',      'U') IS NOT NULL DROP TABLE dbo.AuditLog;
GO
IF OBJECT_ID('dbo.Users',         'U') IS NOT NULL DROP TABLE dbo.Users;
GO
IF OBJECT_ID('dbo.Roles',         'U') IS NOT NULL DROP TABLE dbo.Roles;
GO

/* -------------------------------------------------------------------------
   Re-seed roles so the app has working role IDs immediately.
   (Admin = 1, PremiumUser = 2, RegularUser = 3, Viewer = 4, ToolManager = 5)
   ------------------------------------------------------------------------- */
IF NOT EXISTS (SELECT 1 FROM sys.tables WHERE name = 'Roles')
BEGIN
    CREATE TABLE dbo.Roles (
        RoleId      INT IDENTITY(1,1) PRIMARY KEY,
        Name        NVARCHAR(50) NOT NULL UNIQUE,
        Description NVARCHAR(256) NULL
    );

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

PRINT 'Database reset complete. Roles table re-seeded. Run 00_Setup_Database.sql to recreate the rest.';
GO 
