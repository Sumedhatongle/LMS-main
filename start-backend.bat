@echo off
echo Starting Medical Dashboard Backend API...
echo.

cd /d "d:\navnath\LMS-main\LMS-main\medical-dashboard\backend\EFMedicalAPI"

echo Cleaning previous builds...
dotnet clean

echo Restoring packages...
dotnet restore

echo Building project...
dotnet build

echo Starting API on port 5219...
dotnet run

pause