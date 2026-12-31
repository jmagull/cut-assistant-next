[CmdletBinding()]
param(
    [string]$PackageDir = $PSScriptRoot,
    [string]$ProductDir
)
$ErrorActionPreference = 'Stop'
$package = (Resolve-Path -LiteralPath $PackageDir).Path
$provenance = Get-Content -LiteralPath (Join-Path $package 'RELEASE-PROVENANCE.json') -Encoding UTF8 -Raw | ConvertFrom-Json
$expectedCount = [int]$provenance.ProgramManifestFiles
if ($expectedCount -le 0 -or $provenance.FileVersion -ne '2.0.0.79') { throw 'Ungueltige Build-79-Provenienz.' }
function Read-Manifest([string]$manifest,[string]$prefix) {
    $items = [Collections.Generic.Dictionary[string,string]]::new([StringComparer]::OrdinalIgnoreCase)
    foreach($line in Get-Content -LiteralPath $manifest -Encoding UTF8) {
        if($line -notmatch '^([0-9A-Fa-f]{64})  (.+)$'){throw "Ungültiger Manifesteintrag: $line"}
        $hash=$Matches[1]; $relative=$Matches[2]
        if($prefix) {
            if(!$relative.StartsWith($prefix,[StringComparison]::Ordinal)){throw "Ungültiger Präfix: $relative"}
            $relative=$relative.Substring($prefix.Length)
        }
        if([IO.Path]::IsPathRooted($relative) -or $relative -match '(^|[/\\])\.\.([/\\]|$)' -or !$relative){throw "Ungültiger relativer Pfad: $relative"}
        $items.Add($relative.Replace('\','/'),$hash)
    }
    if(!$items.Count){throw "Leeres Manifest: $manifest"}
    return ,$items
}
function Test-Files($items,[string]$directory) {
    foreach($entry in $items.GetEnumerator()){
        $target=[IO.Path]::GetFullPath((Join-Path $directory $entry.Key))
        if(!$target.StartsWith($directory.TrimEnd('\')+'\',[StringComparison]::OrdinalIgnoreCase)){throw "Pfad außerhalb des Prüfverzeichnisses: $($entry.Key)"}
        if(!(Test-Path -LiteralPath $target -PathType Leaf)){throw "Datei fehlt: $($entry.Key)"}
        if((Get-FileHash -LiteralPath $target -Algorithm SHA256).Hash -ne $entry.Value){throw "SHA-256 weicht ab: $($entry.Key)"}
    }
    return $items.Count
}
$packageItems=Read-Manifest (Join-Path $package 'SHA256SUMS.txt') ''
$setupName='CutAssistantNext-2.0.0-build79-Setup.exe'
$zipName='CutAssistantNext-2.0.0-build79-Portable.zip'
if(!$packageItems.ContainsKey($setupName) -or !$packageItems.ContainsKey($zipName) -or !$packageItems.ContainsKey('DATEIMANIFEST.sha256')){throw 'Paketsatz-Manifest unvollständig.'}
$count=Test-Files $packageItems $package
Write-Host "Paketsatz: $count/$count SHA-256-Prüfsummen stimmen überein."
$setupVersion=[Diagnostics.FileVersionInfo]::GetVersionInfo((Join-Path $package $setupName)).FileVersion.Trim()
if($setupVersion -ne '2.0.0.79'){throw "Unerwartete Setup-Version: $setupVersion"}
$programItems=Read-Manifest (Join-Path $package 'DATEIMANIFEST.sha256') 'publish/'
if($programItems.Count -ne $expectedCount){throw "Unerwartete Anzahl Programmdateien: $($programItems.Count)"}
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive=[IO.Compression.ZipFile]::OpenRead((Join-Path $package $zipName))
$seen=[Collections.Generic.HashSet[string]]::new([StringComparer]::OrdinalIgnoreCase)
try {
    foreach($entry in $archive.Entries) {
        if(!$entry.Name){continue}
        $r=$entry.FullName.Replace('\','/')
        if(!$programItems.ContainsKey($r) -or !$seen.Add($r)){throw "Unerwarteter ZIP-Eintrag: $r"}
        $stream=$entry.Open()
        $sha=[Security.Cryptography.SHA256]::Create()
        try{$hash=[BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-','')}
        finally{$sha.Dispose();$stream.Dispose()}
        if($hash -ne $programItems[$r]){throw "ZIP-Inhalt weicht ab: $r"}
    }
}finally{$archive.Dispose()}
if($seen.Count -ne $programItems.Count){throw 'ZIP-Inhalt unvollständig.'}
Write-Host "Portable-ZIP: $($seen.Count)/$expectedCount Dateien per SHA-256 bestätigt. Setup-Dateiversion: $setupVersion."
if($ProductDir) {
    $product=(Resolve-Path -LiteralPath $ProductDir).Path
    $count=Test-Files $programItems $product
    $appVersion=[Diagnostics.FileVersionInfo]::GetVersionInfo((Join-Path $product 'CutAssistantNext.App.exe')).FileVersion.Trim()
    if($appVersion -ne '2.0.0.79'){throw "Unerwartete Programmversion: $appVersion"}
    Write-Host "Programmablage: $count/$expectedCount Manifestdateien bestätigt. Version $appVersion."
    Write-Host 'Zusätzliche Dateien (z. B. Deinstallationsdateien bei Setup/Upgrade) wurden nicht gelöscht oder bewertet.'
}
