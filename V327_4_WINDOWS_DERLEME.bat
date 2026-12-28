@echo off
setlocal EnableExtensions
cd /d "%~dp0"
title Bilirkisi PRO 124 - v327.4 Windows Derleme

echo ==================================================
echo BILIRKISI PRO 124 - v327.4 WINDOWS DERLEME
echo ==================================================
echo.
set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo [HATA] .NET Framework 4.x x64 C# derleyicisi bulunamadi.
  echo Visual Studio Build Tools veya .NET Framework Developer Pack kurun.
  pause
  exit /b 2
)
for %%F in (DERLE.bat Setup.cs Pack.cs App\Messaging.cs App\Pilot.cs App\SetupDB.cs) do (
  if not exist "%%F" (
    echo [HATA] Eksik dosya: %%F
    pause
    exit /b 3
  )
)
echo [OK] Gerekli temel kaynak dosyalari bulundu.
echo.
call "%~dp0DERLE.bat"
if errorlevel 1 (
  echo.
  echo [HATA] Derleme basarisiz. DERLEME.log dosyasini kontrol edin.
  pause
  exit /b 4
)
if not exist "Bilirkisi_PRO124_Setup.exe" (
  echo [HATA] Setup EXE bulunamadi.
  pause
  exit /b 5
)
if not exist "Bilirkisi_PRO124_Setup.exe.sha256" (
  echo [HATA] SHA256 dosyasi bulunamadi.
  pause
  exit /b 6
)
echo.
echo [BASARILI] Setup EXE ve SHA256 dosyasi olusturuldu.
echo Cikti: %CD%\Bilirkisi_PRO124_Setup.exe
pause
exit /b 0
