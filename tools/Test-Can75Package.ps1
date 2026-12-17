[CmdletBinding()]
param(
    [string]$PackageDir = $PSScriptRoot,
    [string]$ProductDir
)

$ErrorActionPreference = 'Stop'
$package = (Resolve-Path -LiteralPath $PackageDir).Path

function Test-Manifest([string]$Manifest, [string]$Directory, [string]$Prefix = '') {
    $count = 0
    foreach ($line in Get-Content -LiteralPath $Manifest -Encoding UTF8) {
        if ($line -notmatch '^([0-9A-Fa-f]{64})  (.+)$') { throw "Ungültiger Manifesteintrag: $line" }
        $hash = $Matches[1]
        $relative = $Matches[2]
        if ($Prefix) {
            if (!$relative.StartsWith($Prefix, [StringComparison]::Ordinal)) { throw "Ungültiger Präfix: $relative" }
            $relative = $relative.Substring($Prefix.Length)
        }
        $file = [IO.Path]::GetFullPath((Join-Path $Directory $relative))
        if (!$file.StartsWith($Directory.TrimEnd('\') + '\', [StringComparison]::OrdinalIgnoreCase)) {
            throw "Datei liegt außerhalb des Prüfverzeichnisses: $relative"
        }
        if ((Get-FileHash -LiteralPath $file -Algorithm SHA256).Hash -ne $hash) { throw "SHA-256 weicht ab: $relative" }
        $count++
    }
    if ($count -eq 0) { throw "Leeres Manifest: $Manifest" }
    return $count
}

$count = Test-Manifest (Join-Path $package 'SHA256SUMS.txt') $package
Write-Host "Paketsatz: $count Datei-Prüfsummen stimmen überein."
$setup = Join-Path $package 'CutAssistantNext-2.0.0-win-x64-Setup.exe'
$setupVersion = [Diagnostics.FileVersionInfo]::GetVersionInfo($setup).FileVersion.Trim()
if ($setupVersion -ne '2.0.0.75') { throw "Unerwartete Setup-Version: $setupVersion" }
if ($ProductDir) {
    $product = (Resolve-Path -LiteralPath $ProductDir).Path
    $count = Test-Manifest (Join-Path $package 'DATEIMANIFEST.sha256') $product 'publish/'
    $version = [Diagnostics.FileVersionInfo]::GetVersionInfo((Join-Path $product 'CutAssistantNext.App.exe')).FileVersion.Trim()
    if ($version -ne '2.0.0.75') { throw "Unerwartete Programmversion: $version" }
    Write-Host "Programmablage: $count Datei-Prüfsummen stimmen überein. Version $version."
}
