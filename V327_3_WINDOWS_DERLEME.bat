@echo off
setlocal EnableExtensions
cd /d "%~dp0"
title Bilirkisi PRO 124 - v327.3 Windows Derleme

echo ==================================================
echo BILIRKISI PRO 124 - v327.3 WINDOWS DERLEME
echo ==================================================
echo.

set "CSC=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
if not exist "%CSC%" (
  echo [HATA] .NET Framework 4.x x64 C# derleyicisi bulunamadi.
  echo Visual Studio Build Tools veya .NET Framework Developer Pack kurun.
  echo.
  pause
  exit /b 2
)

if not exist "DERLE.bat" (
  echo [HATA] DERLE.bat bulunamadi. Kaynak ZIP tam acilmamis olabilir.
  pause
  exit /b 3
)

echo [1/3] Kaynak dosyalari kontrol ediliyor...
for %%F in (App\Messaging.cs App\Pilot.cs App\SetupDB.cs Setup.cs Pack.cs) do (
  if not exist "%%F" (
    echo [HATA] Eksik dosya: %%F
    pause
    exit /b 4
  )
)
echo [OK] Temel kaynak dosyalari bulundu.
echo.

echo [2/3] Ana derleme betigi calistiriliyor...
call "%~dp0DERLE.bat"
if errorlevel 1 (
  echo.
  echo [HATA] Derleme basarisiz. Ayrinti: DERLEME.log
  pause
  exit /b 5
)

echo.
echo [3/3] Kurulum dosyasi ve SHA256 kontrol ediliyor...
if not exist "Bilirkisi_PRO124_Setup.exe" (
  echo [HATA] Kurulum EXE olusmadi.
  pause
  exit /b 6
)
if not exist "Bilirkisi_PRO124_Setup.exe.sha256" (
  echo [HATA] SHA256 dosyasi olusmadi.
  pause
  exit /b 7
)

echo [OK] Kurulum EXE mevcut.
echo [OK] SHA256 ozeti mevcut.
echo.
echo CIKTI:
echo %CD%\Bilirkisi_PRO124_Setup.exe
echo.
echo NOT: Bu betik derlemeyi Windows bilgisayarda yapar.
echo Uygulamanin acilis, giris, sohbet ve duyuru testleri ayrica yapilmalidir.
pause
exit /b 0
