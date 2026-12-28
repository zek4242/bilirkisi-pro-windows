$ErrorActionPreference = "Stop"
$root = Split-Path -Parent $MyInvocation.MyCommand.Path
$checks = @()
function Add-Check([string]$Name,[bool]$Ok,[string]$Detail) {
  $script:checks += [pscustomobject]@{Kontrol=$Name;Sonuc=$(if($Ok){"PASS"}else{"FAIL"});Detay=$Detail}
}
$build = Join-Path $root "DERLE.bat"
Add-Check "Derleme betiği mevcut" (Test-Path $build) $build
$required = @(
 "Setup.cs","Pack.cs","App\Pilot.cs","App\SetupDB.cs","App\BilirkisiSyncWorker.cs",
 "App\BilirkisiSyncApi.cs","App\SupabaseBackgroundService.cs","App\Main.xaml",
 "App\Panels.xaml","App\Bilirkisi-Terazi38.ico",
 "supabase\migrations\202612280001_bilirkisi_pro_core.sql",
 "supabase\functions\sicil-login\index.ts"
)
foreach($r in $required) {
  Add-Check "Dosya: $r" (Test-Path (Join-Path $root $r)) "Gerekli kaynak dosyası"
}
$compiler = Join-Path $env:WINDIR "Microsoft.NET\Framework64\v4.0.30319\csc.exe"
Add-Check ".NET Framework x64 C# derleyicisi" (Test-Path $compiler) $compiler
$xamls = Get-ChildItem (Join-Path $root "App") -Filter *.xaml
foreach($x in $xamls) {
  try { [xml](Get-Content -Raw -LiteralPath $x.FullName) | Out-Null; Add-Check "XAML: $($x.Name)" $true "XML parse başarılı" }
  catch { Add-Check "XAML: $($x.Name)" $false $_.Exception.Message }
}

$versionFile = Join-Path $root "VERSION.txt"
$version = (Get-Content -Raw -LiteralPath $versionFile).Trim()
Add-Check "Sürüm biçimi" ($version -match '^\d+\.\d+\.\d+$') $version
$buildVersionFile = Join-Path $root "App\BuildVersion.cs"
$buildVersionText = Get-Content -Raw -LiteralPath $buildVersionFile
Add-Check "Tek kaynak sürüm sınıfı" ($buildVersionText -match [regex]::Escape("Version = `"$version`"")) $buildVersionText.Trim()
$pilotText = Get-Content -Raw -LiteralPath (Join-Path $root "App\Pilot.cs")
Add-Check "Ana ekran sürümü dinamik" ($pilotText.Contains('C<TextBlock>("AppVersion").Text="v"+BuildVersion.Version')) "Pilot.cs BuildVersion.Version kullanıyor"
$setupText = Get-Content -Raw -LiteralPath (Join-Path $root "Setup.cs")
Add-Check "Windows kurulum sürümü dinamik" ($setupText.Contains('k.SetValue("DisplayVersion",BuildVersion.Version)')) "Registry DisplayVersion BuildVersion.Version kullanıyor"
$mainText = Get-Content -Raw -LiteralPath (Join-Path $root "App\Main.xaml")
Add-Check "XAML sürüm etiketi sabit değil" ($mainText -match 'x:Name="AppVersion"[^>]*Text=""') "Sürüm yalnızca çalışma anında atanıyor"

$checks | Format-Table -AutoSize
$failed = @($checks | Where-Object {$_.Sonuc -eq "FAIL"}).Count
Write-Host "Toplam: $($checks.Count) | Hata: $failed"
if($failed -gt 0){ exit 1 } else { exit 0 }
