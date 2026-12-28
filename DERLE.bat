@echo off
setlocal EnableExtensions
cd /d "%~dp0"
title BILIRKISI PRO - Guvenli Derleme
set "LOG=%~dp0DERLEME.log"
set "F=%WINDIR%\Microsoft.NET\Framework64\v4.0.30319"
set "STAGE=%~dp0_build_staging"
set "APP_STAGE=%STAGE%\App"
set "NEW_SETUP=%~dp0BilirkisiPro_Kurulum.new.exe"
set "NEW_HASH=%~dp0BilirkisiPro_Kurulum.new.exe.sha256"
>"%LOG%" echo BILIRKISI PRO desktop build
>>"%LOG%" echo Tarih: %DATE% %TIME%

if not exist "%F%\csc.exe" (
  echo HATA: .NET Framework x64 C# derleyicisi bulunamadi.
  echo Visual Studio Build Tools veya .NET Framework Developer Pack kurun.
  goto fail
)

rem Single source of truth: change VERSION.txt for each release.
powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0GenerateVersion.ps1" >>"%LOG%" 2>&1
if errorlevel 1 (echo HATA: Surum bilgisi olusturulamadi. & goto fail)

powershell.exe -NoProfile -ExecutionPolicy Bypass -File "%~dp0TEST_MASAUSTU_ONKONTROL.ps1" >>"%LOG%" 2>&1
if errorlevel 1 (echo HATA: Kaynak on kontrolu basarisiz. & goto fail)

for %%F in (Setup.cs Pack.cs App\Pilot.cs App\SetupDB.cs App\Admin.cs App\AdminMenu.cs App\Messaging.cs App\Backup.cs App\PrivateBackup.cs App\Settings.cs App\Import.cs App\ExcelExport.cs App\ProDialog.cs App\ProChrome.cs App\SupabaseClient.cs App\SupabaseAuthClient.cs App\SupabaseBackgroundService.cs App\BilirkisiCloudClient.cs App\BilirkisiSyncApi.cs App\BilirkisiSyncWorker.cs App\Main.xaml App\Panels.xaml App\Settings.xaml App\Notifications.xaml App\Backup.xaml App\Bilirkisi-Terazi38.ico) do (
  if not exist "%%F" (
    echo HATA: Gerekli dosya eksik: %%F
    >>"%LOG%" echo MISSING: %%F
    goto fail
  )
)

set "APP_SOURCES=Pilot.cs SetupDB.cs ExcelExport.cs Admin.cs AdminMenu.cs Messaging.cs Backup.cs Settings.cs Import.cs PrivateBackup.cs ProDialog.cs ProChrome.cs SupabaseClient.cs SupabaseAuthClient.cs SupabaseBackgroundService.cs BilirkisiCloudClient.cs BilirkisiSyncApi.cs BilirkisiSyncWorker.cs BuildVersion.cs AssemblyInfo.cs"
pushd App
for %%F in (%APP_SOURCES%) do (
  if not exist "%%F" (
    echo HATA: Derlenecek kaynak dosyasi eksik: %%F
    >>"%LOG%" echo MISSING SOURCE: %%F
    popd
    goto fail
  )
)
popd

if exist "%STAGE%" rmdir /s /q "%STAGE%"
mkdir "%APP_STAGE%" || goto fail
xcopy "App\*" "%APP_STAGE%\" /E /I /Y /Q >nul
if errorlevel 1 goto fail

pushd App
"%F%\csc.exe" /nologo /target:winexe /platform:x64 /codepage:65001 /out:"%APP_STAGE%\Bilirkisi_PRO88.exe" /win32icon:Bilirkisi-Terazi38.ico /r:"%F%\WPF\PresentationFramework.dll" /r:"%F%\WPF\PresentationCore.dll" /r:"%F%\WPF\WindowsBase.dll" /r:System.Xaml.dll /r:System.Data.dll /r:System.Data.DataSetExtensions.dll /r:System.Core.dll /r:System.Xml.dll /r:System.IO.Compression.dll /r:System.Security.dll /r:System.Web.Extensions.dll /r:System.Windows.Forms.dll %APP_SOURCES% >>"%LOG%" 2>&1
if errorlevel 1 (popd & goto fail)
popd
if not exist "%APP_STAGE%\Bilirkisi_PRO88.exe" goto fail

"%F%\csc.exe" /nologo /out:Pack.exe /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll Pack.cs >>"%LOG%" 2>&1
if errorlevel 1 goto fail
Pack.exe "%APP_STAGE%" payload.zip >>"%LOG%" 2>&1
if errorlevel 1 goto fail
if not exist payload.zip goto fail

"%F%\csc.exe" /nologo /target:winexe /platform:x64 /codepage:65001 /out:"%NEW_SETUP%" /win32icon:App\Bilirkisi-Terazi38.ico /resource:payload.zip,payload.zip /r:System.Windows.Forms.dll /r:System.Drawing.dll /r:System.Data.dll /r:System.IO.Compression.dll /r:System.IO.Compression.FileSystem.dll /r:Microsoft.CSharp.dll Setup.cs App\SetupDB.cs App\BuildVersion.cs App\AssemblyInfo.cs >>"%LOG%" 2>&1
if errorlevel 1 goto fail
if not exist "%NEW_SETUP%" goto fail

powershell.exe -NoProfile -Command "$ErrorActionPreference='Stop'; (Get-FileHash -Algorithm SHA256 -LiteralPath '%NEW_SETUP%').Hash | Set-Content -Encoding ASCII -LiteralPath '%NEW_HASH%'" >>"%LOG%" 2>&1
if errorlevel 1 goto fail
if not exist "%NEW_HASH%" goto fail

rem Publish only after every compile, packaging and hash step succeeded.
move /y "%NEW_SETUP%" "%~dp0BilirkisiPro_Kurulum.exe" >nul || goto fail
move /y "%NEW_HASH%" "%~dp0BilirkisiPro_Kurulum.exe.sha256" >nul || goto fail

echo.
echo BASARILI: BilirkisiPro_Kurulum.exe olusturuldu.
echo Onceki dagitim dosyasi derleme basarisizliginda korunur.
echo SHA256: BilirkisiPro_Kurulum.exe.sha256
>>"%LOG%" echo BUILD_RESULT=SUCCESS
if exist Pack.exe del /q Pack.exe
if exist payload.zip del /q payload.zip
if exist "%STAGE%" rmdir /s /q "%STAGE%"
pause
exit /b 0

:fail
>>"%LOG%" echo BUILD_RESULT=FAILED
if exist "%NEW_SETUP%" del /q "%NEW_SETUP%"
if exist "%NEW_HASH%" del /q "%NEW_HASH%"
if exist Pack.exe del /q Pack.exe
if exist payload.zip del /q payload.zip
if exist "%STAGE%" rmdir /s /q "%STAGE%"
echo.
echo DERLEME BASARISIZ. Mevcut dagitim EXE dosyasi korunmustur.
echo Ayrintilar DERLEME.log dosyasinda.
if exist "%LOG%" type "%LOG%"
pause
exit /b 1
