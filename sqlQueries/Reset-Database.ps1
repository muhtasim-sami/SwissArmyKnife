<#
.SYNOPSIS
    Resets the SwissArmyKnife database by dropping all tables and re-seeding roles.

.DESCRIPTION
    WARNING: Irreversible. All users, scans, reports, audit logs are lost.

.PARAMETER Server
    SQL Server instance. Default: localhost

.PARAMETER Database
    Database name. Default: SwissArmyKnife

.PARAMETER SqlAuth
    Switch. Use SQL authentication instead of Integrated Security.
    When present, -Username and -Password are required.

.PARAMETER Username
    SQL login name (only used with -SqlAuth).

.PARAMETER Password
    SQL password (only used with -SqlAuth).

.PARAMETER FullSetup
    Switch. After the reset, immediately run 00_Setup_Database.sql to rebuild
    the schema.

.PARAMETER Force
    Switch. Skip the confirmation prompt (for CI / scripted use).

.EXAMPLE
    .\Reset-Database.ps1

.EXAMPLE
    .\Reset-Database.ps1 -Server "localhost\SQLEXPRESS" -FullSetup

.EXAMPLE
    .\Reset-Database.ps1 -SqlAuth -Username sa -Password "MyP@ss" -Force -FullSetup
#>

param(
    [string]$Server   = "localhost",
    [string]$Database = "SwissArmyKnife",
    [switch]$SqlAuth,
    [string]$Username,
    [string]$Password,
    [switch]$FullSetup,
    [switch]$Force
)

$ErrorActionPreference = "Stop"
$scriptDir = Split-Path -Parent $MyInvocation.MyCommand.Path
$resetSql  = Join-Path $scriptDir "99_Reset_Database.sql"
$setupSql  = Join-Path $scriptDir "00_Setup_Database.sql"

if (-not (Test-Path $resetSql)) {
    Write-Error "Reset SQL not found at $resetSql"
    exit 1
}

if ($FullSetup -and -not (Test-Path $setupSql)) {
    Write-Error "Full setup SQL not found at $setupSql"
    exit 1
}

Write-Host ""
Write-Host "================================================================" -ForegroundColor Yellow
Write-Host "  WARNING: SwissArmyKnife DATABASE RESET" -ForegroundColor Yellow
Write-Host "================================================================" -ForegroundColor Yellow
Write-Host "  Server:   $Server"
Write-Host "  Database: $Database"
Write-Host "  Action:   DROP all application tables, re-seed roles"
if ($FullSetup) {
    Write-Host "  Then:     Run 00_Setup_Database.sql to rebuild schema"
}
Write-Host ""
Write-Host "  This will DELETE ALL USERS, SCANS, REPORTS, AND AUDIT LOGS." -ForegroundColor Red
Write-Host ""

if (-not $Force) {
    $answer = Read-Host "Type YES (uppercase) to proceed"
    if ($answer -ne "YES") {
        Write-Host "Aborted." -ForegroundColor Gray
        exit 0
    }
}

function Invoke-SqlFile {
    param([string]$File, [string]$Label)
    Write-Host "[*] $Label ..." -ForegroundColor Cyan

    $args = @("-S", $Server, "-d", $Database, "-b", "-i", $File)
    if ($SqlAuth) {
        if (-not $Username -or -not $Password) {
            Write-Error "-SqlAuth requires -Username and -Password"
            exit 1
        }
        $args += @("-U", $Username, "-P", $Password)
    } else {
        $args += @("-E")
    }

    & sqlcmd @args
    if ($LASTEXITCODE -ne 0) {
        Write-Error "$Label failed with exit code $LASTEXITCODE"
        exit $LASTEXITCODE
    }
    Write-Host "[+] $Label complete." -ForegroundColor Green
}

try {
    Invoke-SqlFile -File $resetSql -Label "Reset (drop tables + re-seed roles)"

    if ($FullSetup) {
        Invoke-SqlFile -File $setupSql -Label "Setup (create all tables)"
    }

    Write-Host ""
    Write-Host "================================================================" -ForegroundColor Green
    Write-Host "  DONE" -ForegroundColor Green
    Write-Host "================================================================" -ForegroundColor Green
    if (-not $FullSetup) {
        Write-Host "  Roles are seeded. Run 00_Setup_Database.sql to rebuild schema."
    } else {
        Write-Host "  Database fully rebuilt. Ready to launch the app."
    }
}
catch {
    Write-Host ""
    Write-Host "Reset failed: $_" -ForegroundColor Red
    exit 1
}
