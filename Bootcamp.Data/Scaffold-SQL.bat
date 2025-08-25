@echo off
setlocal enabledelayedexpansion

REM Configuration
set "ConnectionString=Server=DESKTOP-DLHSH6S;Database=BootcampWriteDB;User Id=sa;Password=mhy17202;TrustServerCertificate=True;"
set "Provider=Microsoft.EntityFrameworkCore.SqlServer"
set "DomainEntityDir=..\Bootcamp.Domain\Entities"
set "DataContextDir=..\Bootcamp.Data\Contexts"
set "ContextName=%1"
set "ProjectPath=Bootcamp.Data\Bootcamp.Data.csproj"

echo Checking if entity output directory exists...
if not exist "%DomainEntityDir%" (
    echo Creating entity output directory: %DomainEntityDir%
    mkdir "%DomainEntityDir%"
)

echo Cleaning old entity files in %DomainEntityDir%...
del /Q "%DomainEntityDir%\*.cs" 2>nul

echo(
echo Checking if context output directory exists...
if not exist "%DataContextDir%" (
    echo Creating context output directory: %DataContextDir%
    mkdir "%DataContextDir%"
)

echo Cleaning old context files in %DataContextDir%...
del /Q "%DataContextDir%\*.cs" 2>nul

echo(
echo Executing Scaffold-DbContext
dotnet ef dbcontext scaffold "%ConnectionString%" %Provider% ^
    --output-dir "%DomainEntityDir%" ^
    --context-dir "%DataContextDir%" ^
    --context %ContextName% ^
    --project "%ProjectPath%" ^
    --no-onconfiguring ^
    --no-pluralize ^
    --force

if %ERRORLEVEL% neq 0 (
    echo Error: Scaffolding failed with error code %ERRORLEVEL%
    pause
    exit /b %ERRORLEVEL%
)

echo(
echo Scaffolding completed successfully!
echo(

pause