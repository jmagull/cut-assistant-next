param(
    [Parameter(Mandatory)][string]$AppExe,
    [Parameter(Mandatory)][string]$TestDirectory
)
$ErrorActionPreference = 'Stop'
Set-StrictMode -Version Latest
$tools = Split-Path -Parent $PSScriptRoot
. (Join-Path $tools 'release-package-names.ps1')
function Assert($condition, [string]$message) { if (!$condition) { throw $message } }
$fileVersion = [Diagnostics.FileVersionInfo]::GetVersionInfo((Resolve-Path -LiteralPath $AppExe).Path).FileVersion
$names = Get-CanReleasePackageNames $fileVersion
$version = [version]$fileVersion
Assert ($names.Setup -ceq "CutAssistantNext-$($version.ToString(3))-build$($version.Revision)-Setup.exe") 'Setup name'
Assert ($names.Portable -ceq "CutAssistantNext-$($version.ToString(3))-build$($version.Revision)-Portable.zip") 'ZIP name'
$future = Get-CanReleasePackageNames '3.12.4.105'
Assert ($future.Setup -ceq 'CutAssistantNext-3.12.4-build105-Setup.exe') 'Future version setup'
Assert ($future.Portable -ceq 'CutAssistantNext-3.12.4-build105-Portable.zip') 'Future version zip'
$invalid = $false
try { Get-CanReleasePackageNames '2.0.0' | Out-Null } catch { $invalid = $true }
Assert $invalid 'Missing build accepted'
$installer = Get-Content -Raw -LiteralPath (Join-Path (Split-Path -Parent $tools) 'installer/CutAssistantNext-RELEASE.iss')
Assert ($installer.Contains('OutputBaseFilename=CutAssistantNext-{#CanVersion}-build{#CanBuildNumber}-Setup')) 'Installer name mismatch'
if (Test-Path -LiteralPath $TestDirectory) { throw 'Test directory must be new.' }
$directory = (New-Item -ItemType Directory -Path $TestDirectory).FullName
# Synthetic local plan only; never use -Publish or execute a setup.
$source = "CutAssistantNext-$($version.ToString(3))-Build$($version.Revision)-source.zip"
$files = @($names.Setup, $names.Portable, $source, 'SHA256SUMS.txt', 'RELEASE-NOTES.md')
$assets = @(foreach ($name in $files) {
    $path = Join-Path $directory $name
    [IO.File]::WriteAllText($path, "Synthetic naming test: $name")
    @{ Name = $name; Bytes = (Get-Item -LiteralPath $path).Length; Sha256 = (Get-FileHash -LiteralPath $path).Hash }
})
$commit = '0123456789abcdef0123456789abcdef01234567'
$provenance = @{ Version = $version.ToString(3); BuildNumber = $version.Revision; BaseGitCommit = $commit;
    SourceArchive = $source; SetupFile = $names.Setup; PortableFile = $names.Portable }
$plan = @{ Repository = 'jmagull/cut-assistant-next'; Tag = "v$($version.ToString(3))-build$($version.Revision)";
    Commit = $commit; Assets = $assets }
$provenance | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $directory 'RELEASE-PROVENANCE.json') -Encoding UTF8
$plan | ConvertTo-Json -Depth 5 | Set-Content -LiteralPath (Join-Path $directory 'RELEASE-UPLOAD.json') -Encoding UTF8
& (Join-Path $tools 'publish-prepared-release.ps1') -PackageDirectory $directory
$provenance.SetupFile = 'old-Setup.exe'
$provenance | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $directory 'RELEASE-PROVENANCE.json') -Encoding UTF8
$rejected = $false
try { & (Join-Path $tools 'publish-prepared-release.ps1') -PackageDirectory $directory } catch { $rejected = $_.Exception.Message -like '*Package names differ*' }
Assert $rejected 'Old name was not rejected'
$provenance.SetupFile = $names.Setup
$provenance | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $directory 'RELEASE-PROVENANCE.json') -Encoding UTF8
Add-Content -LiteralPath (Join-Path $directory $names.Portable) -Value 'changed'
$rejected = $false
try { & (Join-Path $tools 'publish-prepared-release.ps1') -PackageDirectory $directory } catch { $rejected = $_.Exception.Message -like '*Asset bytes differ*' }
Assert $rejected 'Changed asset was not rejected'
Write-Output "C1 naming and local upload-plan checks passed. Actual file version: $fileVersion; $($names.Setup); $($names.Portable). No publication."