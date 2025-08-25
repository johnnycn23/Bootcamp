@echo off

setlocal

set ConnectionString="Server=DESKTOP-DLHSH6S;Database=BootcampWriteDB;User Id=sa;Password=mhy17202;TrustServerCertificate=True;"
set Provider=Microsoft.EntityFrameworkCore.SqlServer
set OutputDir=..\Bootcamp.Domain\Entities
set ContextName=%1
set Project="Bootcamp.Data\Bootcamp.Data.csproj"

echo Checking if output directory exists...
if not exist "%OutputDir%" (
    echo Creating output directory: %OutputDir%
    mkdir "%OutputDir%"
)

echo Cleaning old files in %OutputDir%...
del /Q "%OutputDir%\*.cs" 2>nul

echo Running Scaffold-DbContext...
dotnet ef dbcontext scaffold %ConnectionString% %Provider% --output-dir %OutputDir% --context %ContextName% --project %Project% --no-onconfiguring --no-pluralize --force

if %ERRORLEVEL% neq 0 (
    echo Error: Scaffolding failed with error code %ERRORLEVEL%
    pause
    exit /b %ERRORLEVEL%
)

echo Scaffolding completed successfully!
echo Entity classes have been generated in %OutputDir%

pause