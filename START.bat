@echo off
cd /d "%~dp0"
where dotnet >nul 2>&1 || (echo Install .NET 8 SDK first: https://dotnet.microsoft.com/download/dotnet/8.0 & pause & exit /b 1)
start "BUG ARENA" cmd /k "dotnet run --urls http://localhost:5080"
timeout /t 8 /nobreak >nul
start http://localhost:5080
