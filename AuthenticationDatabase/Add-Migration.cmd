@echo off
setlocal
cd /d "%~dp0"

set /p MigrationName=Name der Migration (z. B. InitialCreate): 
if not defined MigrationName (
	echo Kein Migrationsname angegeben.
	pause
	exit /b 1
)

set "ASPNETCORE_ENVIRONMENT=Development"
dotnet ef migrations add "%MigrationName%" --project "AuthenticationDatabase.csproj" --startup-project "..\AuthenticationUI\AuthenticationUI\AuthenticationUI.csproj" --context AuthenticationDb --output-dir Migrations
if errorlevel 1 (
	echo Migration konnte nicht erstellt werden.
	pause
	exit /b 1
)

echo Migration "%MigrationName%" wurde erstellt.
pause
