@echo off
setlocal
cd /d "%~dp0"

set "ASPNETCORE_ENVIRONMENT=Development"
dotnet ef database update --project "AuthenticationDatabase.csproj" --startup-project "..\AuthenticationUI\AuthenticationUI\AuthenticationUI.csproj" --context AuthenticationDb
if errorlevel 1 (
	echo Datenbankmigration konnte nicht angewendet werden.
	pause
	exit /b 1
)

echo Datenbank wurde aktualisiert.
pause
