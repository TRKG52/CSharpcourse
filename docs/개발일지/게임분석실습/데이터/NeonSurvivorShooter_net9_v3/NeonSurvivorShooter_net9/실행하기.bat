@echo off
chcp 65001 > nul
echo ==========================================
echo  Neon Survivor Shooter (.NET 9.0) 빌드/실행
echo ==========================================
cd /d "%~dp0NeonSurvivorShooter"
dotnet restore
dotnet build -c Debug
if %errorlevel% neq 0 (
    echo [오류] 빌드에 실패했습니다. .NET 9.0 SDK가 설치되어 있는지 확인하세요.
    pause
    exit /b %errorlevel%
)
dotnet run -c Debug --no-build
pause
