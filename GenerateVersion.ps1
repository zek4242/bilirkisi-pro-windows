$ErrorActionPreference = 'Stop'
$version = (Get-Content -Raw -LiteralPath (Join-Path $PSScriptRoot 'VERSION.txt')).Trim()
if ($version -notmatch '^\d+\.\d+\.\d+$') {
    throw 'VERSION.txt must contain a semantic version such as 3.6.9'
}
$buildVersion = @"
internal static class BuildVersion
{
    internal const string Version = "$version";
}
"@
$assemblyInfo = @"
using System.Reflection;
[assembly: AssemblyVersion("$version.0")]
[assembly: AssemblyFileVersion("$version.0")]
[assembly: AssemblyInformationalVersion("$version")]
"@
Set-Content -LiteralPath (Join-Path $PSScriptRoot 'App\BuildVersion.cs') -Value $buildVersion -Encoding ASCII
Set-Content -LiteralPath (Join-Path $PSScriptRoot 'App\AssemblyInfo.cs') -Value $assemblyInfo -Encoding ASCII
Write-Output "Product version: $version"
