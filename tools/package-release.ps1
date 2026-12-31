[CmdletBinding()]
param(
    [Parameter(Mandatory = $true)][ValidateRange(0, 65534)][int]$BuildNumber,
    [Parameter(Mandatory = $true)][string]$NativeSourceDirectory,
    [Parameter(Mandatory = $true)][string]$SourceArchivePath,
    [Parameter(Mandatory = $true)][string]$OutputDirectory,
    [Parameter(Mandatory = $true)][string]$InnoCompilerPath,
    [AllowEmptyString()][ValidatePattern('^$|^[A-Za-z0-9][A-Za-z0-9.-]*$')][string]$Candidate = '',
    [string]$OtrCanPackageDirectory,
    [string]$OfflinePackageSource,
    [string]$NuGetPackages,
    [string]$Build62AclBaseline
)

Set-StrictMode -Version Latest
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'release-package-names.ps1')
$repo = Split-Path -Parent $PSScriptRoot
$utf8 = New-Object System.Text.UTF8Encoding($false)
$sourceArchive = (Resolve-Path -LiteralPath $SourceArchivePath).Path
$compiler = (Resolve-Path -LiteralPath $InnoCompilerPath).Path
$output = [System.IO.Path]::GetFullPath($OutputDirectory)
if (Test-Path -LiteralPath $output) { throw 'OutputDirectory must be new; existing results are preserved.' }
if (-not (Test-Path -LiteralPath (Join-Path $repo 'SOURCE-FILES.sha256'))) { throw 'Run this script from the extracted CAN source snapshot.' }
$snapshot = Get-Content -LiteralPath (Join-Path $repo 'SOURCE-SNAPSHOT.json') -Encoding UTF8 -Raw | ConvertFrom-Json
if ($snapshot.BuildNumber -ne $BuildNumber) { throw 'Build number differs from the source snapshot.' }
[xml]$versionXml = Get-Content -LiteralPath (Join-Path $repo 'Version.props') -Encoding UTF8 -Raw
$version = [string]$versionXml.Project.PropertyGroup.Version
if ($snapshot.Version -ne $version) { throw 'Version differs from the source snapshot.' }
if ($snapshot.Candidate -ne $Candidate) { throw 'Candidate differs from the source snapshot.' }
if ($Candidate) { throw 'Cut Assistant Next uses only its regular product and package name.' }
$audioCandidate = $true
if (-not $OtrCanPackageDirectory) { throw 'Cut Assistant Next requires its matching bundled motor.' }
$releaseNotes = Join-Path $repo "docs\RELEASE-NOTES-$version-build$BuildNumber.md"
if ($BuildNumber -lt 79 -and -not (Test-Path -LiteralPath $releaseNotes -PathType Leaf)) {
    $releaseNotes = Join-Path $repo "docs\RELEASE-NOTES-$version.md"
}
if ($BuildNumber -eq 63) { $releaseNotes = Join-Path $repo "docs\RELEASE-$version-BUILD63.md" }
if ($BuildNumber -lt 79 -and -not (Test-Path -LiteralPath $releaseNotes -PathType Leaf)) { throw "Missing release notes for version $version." }

function Assert-SourceSnapshot {
    foreach ($line in (Get-Content -LiteralPath (Join-Path $repo 'SOURCE-FILES.sha256') -Encoding UTF8)) {
        if ($line -notmatch '^([0-9A-Fa-f]{64})  (.+)$') { throw 'Invalid source manifest entry.' }
        $expected = $Matches[1]
        $path = [System.IO.Path]::GetFullPath((Join-Path $repo $Matches[2]))
        if (-not $path.StartsWith($repo.TrimEnd('\') + '\', [System.StringComparison]::OrdinalIgnoreCase)) { throw 'Source entry escapes snapshot.' }
        if ((Get-FileHash -LiteralPath $path -Algorithm SHA256).Hash -ne $expected) { throw "Source changed: $path" }
    }
}
Assert-SourceSnapshot
Add-Type -AssemblyName System.IO.Compression.FileSystem
$archive = [System.IO.Compression.ZipFile]::OpenRead($sourceArchive)
try {
    $entries = @($archive.Entries | Where-Object { $_.FullName -match '/SOURCE-FILES.sha256$' })
    if ($entries.Count -ne 1) { throw 'Source ZIP has no unique source manifest.' }
    $stream = $entries[0].Open()
    $sha = [System.Security.Cryptography.SHA256]::Create()
    try { $archivedManifestHash = [BitConverter]::ToString($sha.ComputeHash($stream)).Replace('-', '') }
    finally { $sha.Dispose(); $stream.Dispose() }
} finally { $archive.Dispose() }
if ($archivedManifestHash -ne (Get-FileHash -LiteralPath (Join-Path $repo 'SOURCE-FILES.sha256') -Algorithm SHA256).Hash) { throw 'Source ZIP does not match this snapshot.' }

[System.IO.Directory]::CreateDirectory($output) | Out-Null
$logs = Join-Path $output 'logs'
[System.IO.Directory]::CreateDirectory($logs) | Out-Null
$publish = Join-Path $output 'publish'
$dotnet = (Get-Command dotnet -ErrorAction Stop).Source
function Invoke-Step([string]$Name, [string]$Program, [string[]]$Arguments, [scriptblock]$CheckFailure) {
    Write-Host "Starting $Name"
    $log = Join-Path $logs ($Name + '.log')
    $savedPreference = $ErrorActionPreference
    try {
        $ErrorActionPreference = 'Continue'
        & $Program @Arguments 2>&1 | Out-File -LiteralPath $log -Encoding UTF8
        $code = $LASTEXITCODE
    } finally { $ErrorActionPreference = $savedPreference }
    Get-Content -LiteralPath $log -Encoding UTF8 -Tail 12 | Write-Host
    if ($code -ne 0) {
        if ($CheckFailure) { & $CheckFailure $code }
        else { throw "$Name failed with exit code $code; see $log" }
    }
}

function Get-TestFailures([string]$Path) {
    [xml]$report = Get-Content -LiteralPath $Path -Raw -Encoding UTF8
    foreach ($result in @($report.TestRun.Results.UnitTestResult)) {
        if ($result.outcome -eq 'Failed') {
            "$($result.testName): $(([string]$result.Output.ErrorInfo.Message).Trim())"
        }
    }
}

$testResults = Join-Path $output 'test-results'
function Assert-Build62AclBaseline([int]$Code) {
    if ($BuildNumber -ne 63 -or !$Build62AclBaseline -or $Code -ne 1) {
        throw "Test suite failed with exit code $Code."
    }
    $expected = @(Get-TestFailures $Build62AclBaseline | Sort-Object)
    $reports = @(Get-ChildItem -LiteralPath $testResults -Filter '*.trx' -File -Recurse)
    if ($expected.Count -ne 4 -or $reports.Count -ne 4) { throw 'Incomplete ACL comparison evidence.' }

    $passed = 0
    $failed = 0
    foreach ($report in $reports) {
        [xml]$trx = Get-Content -LiteralPath $report.FullName -Raw -Encoding UTF8
        $counters = $trx.TestRun.ResultSummary.Counters
        $passed += [int]$counters.passed
        $failed += [int]$counters.failed
        if ([int]$counters.total -ne ([int]$counters.passed + [int]$counters.failed)) {
            throw "Test run incomplete: $($report.Name)."
        }
    }
    $actual = @(foreach ($report in $reports) { Get-TestFailures $report.FullName })
    if ($passed -ne 2302 -or $failed -ne 4 -or $actual.Count -ne 4 -or
        (Compare-Object $expected @($actual | Sort-Object) -CaseSensitive)) {
        throw 'The test run differs from the reviewed Build 63 result and Build 62 ACL failures.'
    }
    $details = @{ Passed = $passed; Failed = $failed; Skipped = 0
        Build62TrxSha256 = (Get-FileHash -LiteralPath $Build62AclBaseline).Hash
        ExternalWindows11Retest = 'Not repeated'; Failures = $actual }
    $details | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $output 'ACL-BASELINE-COMPARISON.json') -Encoding UTF8
    Write-Host 'Packaging authorized with the same four Build 62 ACL failures. All other CAN tests passed.'
}

& (Join-Path $PSScriptRoot 'setup-libmpv.ps1') -SourceDirectory $NativeSourceDirectory
$solution = Join-Path $repo 'CutAssistantNext.sln'
$app = Join-Path $repo 'src\CutAssistantNext.App\CutAssistantNext.App.csproj'
$restore = @('restore', $solution, '-r', 'win-x64', '--locked-mode', '-p:SelfContained=false',
    '-p:EnableRuntimePackDownload=false', '-m:1', '-nr:false')
if ($OfflinePackageSource) { $restore += @('--source', $OfflinePackageSource, '-p:NuGetAudit=false') }
if ($NuGetPackages) { $restore += @('--packages', $NuGetPackages) }
Invoke-Step 'restore' $dotnet $restore
Invoke-Step 'build' $dotnet @('build', $solution, '-c', 'Release', '--no-restore', "-p:CanBuildNumber=$BuildNumber", "-p:CanCandidate=$Candidate", '-p:UseSharedCompilation=false', '-m:1', '-nr:false')
Invoke-Step 'tests' $dotnet @('test', $solution, '-c', 'Release', '--no-build', '--no-restore', '--logger', 'trx;LogFilePrefix=CAN', '--results-directory', $testResults, '-m:1', '-nr:false') { param($code) Assert-Build62AclBaseline $code }
Invoke-Step 'publish' $dotnet @('publish', $app, '-c', 'Release', '--no-build', '--no-restore', '--self-contained', 'false',
    "-p:CanBuildNumber=$BuildNumber", "-p:CanCandidate=$Candidate", '-m:1', '-nr:false', '-o', $publish)

# Debug symbols are retained in build output, never in the distribution.
Get-ChildItem -LiteralPath $publish -File -Recurse -Filter *.pdb | ForEach-Object { Remove-Item -LiteralPath $_.FullName }
$forbidden = @(Get-ChildItem -LiteralPath $publish -File -Recurse | Where-Object {
    $_.Name -match '^(coreclr|hostfxr|hostpolicy|PresentationNative_cor3|wpfgfx_cor3|vcruntime140_cor3|D3DCompiler_47_cor3|Microsoft\.DiaSymReader\.Native\..+|ffms2)\.dll$|^(createdump|ffmpeg|ffprobe|mp4box|ffmsindex)\.exe$'
})
if ($forbidden.Count -gt 0) { throw ('Unexpected bundled runtime/tool files: ' + ($forbidden.Name -join ', ')) }
$runtime = Get-Content -LiteralPath (Join-Path $publish 'CutAssistantNext.App.runtimeconfig.json') -Encoding UTF8 -Raw | ConvertFrom-Json
if ($runtime.runtimeOptions.PSObject.Properties['includedFrameworks']) { throw 'Self-contained runtime configuration found.' }
$frameworkNames = @($runtime.runtimeOptions.frameworks | ForEach-Object { $_.name })
if ('Microsoft.NETCore.App' -notin $frameworkNames -or 'Microsoft.WindowsDesktop.App' -notin $frameworkNames) { throw 'Required shared frameworks missing.' }
foreach ($name in @('libmpv-2.dll', 'libc++.dll', 'libshaderc_shared.dll', 'libspirv-cross-c-shared.dll')) {
    if ((Get-FileHash -LiteralPath (Join-Path $publish $name) -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath (Join-Path $NativeSourceDirectory $name) -Algorithm SHA256).Hash) { throw "Native DLL differs: $name" }
}
foreach ($name in @('LICENSE', 'third-party\DOTNET-LICENSING.md', 'third-party\licenses\nuget\MIT-NOTICES.txt', 'third-party\libmpv\v0.41.0\THIRD-PARTY-NOTICES.md')) {
    if (-not (Test-Path -LiteralPath (Join-Path $publish $name))) { throw "Missing notice: $name" }
}
$fileVersion = [System.Diagnostics.FileVersionInfo]::GetVersionInfo((Join-Path $publish 'CutAssistantNext.App.exe')).FileVersion
if ($fileVersion -ne "$version.$BuildNumber") { throw "Unexpected file version: $fileVersion" }
$packageNames = Get-CanReleasePackageNames $fileVersion
Copy-Item -LiteralPath (Join-Path $repo 'README.md') -Destination (Join-Path $publish 'README.md')
Copy-Item -LiteralPath (Join-Path $repo 'docs\NUTZERANLEITUNG.md') -Destination (Join-Path $publish 'NUTZERANLEITUNG.md')
Copy-Item -LiteralPath $releaseNotes -Destination (Join-Path $publish 'RELEASE-NOTES.md')
Copy-Item -LiteralPath (Join-Path $repo 'docs\SPOTLIGHT-README.md') -Destination (Join-Path $publish 'README-Spotlight.md')
$reviewNotes = if ($BuildNumber -eq 54) { 'docs\PFADUMSTELLUNG-BUILD54-20261108.md' } else { "docs\PRUEFHINWEISE-BUILD$BuildNumber.md" }
if (-not (Test-Path -LiteralPath (Join-Path $repo $reviewNotes) -PathType Leaf)) { throw "Missing review notes for Build $BuildNumber." }
Copy-Item -LiteralPath (Join-Path $repo $reviewNotes) -Destination (Join-Path $publish 'PRUEFHINWEISE.md')
if ($BuildNumber -ge 60) {
    Copy-Item -LiteralPath (Join-Path $repo 'docs\CUTLIST-ENDGRENZEN.md') -Destination $publish
}
if ($BuildNumber -eq 58) {
    foreach ($name in @('PRUEFHINWEISE-BUILD58.md', 'SCHNITTSHUFFLE-BUILD57.md', 'PLAYER-FILMENDE-BUILD58.md',
        'MP4BOX-WILD-CARD-ZUSAMMENFUEHRUNG-BUILD56.md', 'CUTLIST-BEWERTUNG-BUILD55.md', 'SPOTLIGHT-VIDEOENDE-BUILD55.md')) {
        Copy-Item -LiteralPath (Join-Path $repo "docs\$name") -Destination (Join-Path $publish $name)
    }
}
if ($BuildNumber -ge 61) {
    $packageDocs = Join-Path $publish 'docs'
    [System.IO.Directory]::CreateDirectory($packageDocs) | Out-Null
    foreach ($name in @('README.md', 'NUTZERANLEITUNG.md', 'RELEASE-NOTES-1.0.3.md', 'PRUEFHINWEISE-BUILD61.md',
        'EAC3-DIALOG-BUILD61.md', 'PRAXISTESTS-BUILD61-20261117.md', 'EDITIERBARE-FILMNAMEN-BUILD61.md', 'SPOTLIGHT-README.md',
        'ABNAHME-BUILD61-20261118.md', 'TESTPLAN.md', 'SETUP-MERKLISTE.md', 'RELEASE-1.0.3-BUILD61-RESULT.md')) {
        Copy-Item -LiteralPath (Join-Path $repo "docs\$name") -Destination $packageDocs
    }
    if ($BuildNumber -eq 62) {
        Copy-Item -LiteralPath (Join-Path $repo 'docs\PRUEFHINWEISE-BUILD62.md') -Destination $packageDocs
        Copy-Item -LiteralPath (Join-Path $repo 'docs\PRAXISTESTS-BUILD62-20261119.md') -Destination $packageDocs
    }
    if ($BuildNumber -eq 63) {
        foreach ($name in @('BUILD63-BATCH-CAN-WPF.md', 'BUILD63-WERKZEUGE.md', 'BUILD63-TASTENKUERZEL.md',
            'BUILD63-ABSCHLUSS-UND-PAKETPRUEFUNG.md', 'PRUEFHINWEISE-BUILD63.md', 'CAN-2.0-MERKLISTE.md',
            'PRUEFHINWEISE-BUILD62.md', 'PRAXISTESTS-BUILD62-20261119.md', 'BUILD63-PAKETIERUNG.md', "RELEASE-$version-BUILD63.md")) {
            Copy-Item -LiteralPath (Join-Path $repo "docs\$name") -Destination $packageDocs
        }
        foreach ($name in @('BUILD63-BATCH-CAN-WPF.md', 'BUILD63-WERKZEUGE.md', 'BUILD63-TASTENKUERZEL.md',
            'BUILD63-ABSCHLUSS-UND-PAKETPRUEFUNG.md', 'CAN-2.0-MERKLISTE.md', 'PRUEFHINWEISE-BUILD62.md')) {
            Copy-Item -LiteralPath (Join-Path $packageDocs $name) -Destination $publish
        }
        $installerDocs = Join-Path $publish 'installer'
        [System.IO.Directory]::CreateDirectory($installerDocs) | Out-Null
        Copy-Item -LiteralPath (Join-Path $repo 'installer\HINWEIS-DOTNET-UND-WERKZEUGE.txt') -Destination $installerDocs
    }
}
if ($BuildNumber -ge 79) {
    foreach ($name in @('CAN-2.0-MERKLISTE.md', 'INSTALLATION-2.0.md', "PRUEFHINWEISE-BUILD$BuildNumber.md")) {
        Copy-Item -LiteralPath (Join-Path $repo "docs\$name") -Destination $packageDocs
    }
    Get-ChildItem -LiteralPath (Join-Path $repo 'docs') -File |
        Where-Object { $_.Name -like "PRUEFHINWEISE-BUILD$BuildNumber-*.md" -or $_.Name -like "ABNAHMESTAND-BUILD$BuildNumber-*.md" } |
        ForEach-Object { Copy-Item -LiteralPath $_.FullName -Destination $packageDocs }
    Copy-Item -LiteralPath (Join-Path $repo 'CHANGELOG.md') -Destination $publish
}
Copy-Item -LiteralPath (Join-Path $repo 'docs\DANKSAGUNG.md') -Destination (Join-Path $publish 'DANKSAGUNG.md')
$spotlightNotices = Join-Path $publish 'third-party\SpotlightCan'
[System.IO.Directory]::CreateDirectory($spotlightNotices) | Out-Null
Copy-Item -LiteralPath (Join-Path $repo 'external\spotlight-can\README.md') -Destination $spotlightNotices
[System.IO.File]::WriteAllText((Join-Path $spotlightNotices 'SOURCE.txt'),
    "Spotlight-CAN component: $($snapshot.SpotlightGitCommit)`r`nComplete build source: external/spotlight-can in the CAN source archive. SOURCE-SNAPSHOT.json records the base commit and any working tree changes.`r`nNo separate LICENSE file exists in that pinned component. No new license grant is asserted by this local review package.`r`n", $utf8)
$prerequisiteFile = 'HINWEIS-DOTNET-UND-WERKZEUGE.txt'
Copy-Item -LiteralPath (Join-Path $repo "installer\$prerequisiteFile") -Destination (Join-Path $publish 'VORAUSSETZUNGEN.txt') -ErrorAction Stop
$engineProvenance = $null
if ($OtrCanPackageDirectory) {
    $expectedEngineVersion = if ($BuildNumber -ge 79) { '0.1.7' } elseif ($audioCandidate) { '0.1.6-audio-diag.1' } else { '0.1.6' }
    $engineSourceArchive = "sources\otr-can-$expectedEngineVersion-source.zip"
    if ($snapshot.OtrCanVersion -ne $expectedEngineVersion) { throw 'CAN source snapshot declares a different motor version.' }
    $prerequisitesText = Get-Content -LiteralPath (Join-Path $publish 'VORAUSSETZUNGEN.txt') -Encoding UTF8 -Raw
    $engineNotice = if ($BuildNumber -ge 79) { '(?m)^Enthalten: libmpv [0-9.]+ und otr-can (?<version>[0-9][0-9A-Za-z.-]*) einschließlich otr-can Light\.' }
        else { '(?m)^Optionaler Schnittmotor otr-can (?<version>[0-9][0-9A-Za-z.-]*):\s*$' }
    $documentedEngine = [regex]::Match($prerequisitesText, $engineNotice)
    if (-not $documentedEngine.Success -or $documentedEngine.Groups['version'].Value -ne $expectedEngineVersion) {
        throw 'Installer prerequisite text declares a different motor version.'
    }
    $enginePackage = (Resolve-Path -LiteralPath $OtrCanPackageDirectory).Path
    foreach ($name in @('otr_can.exe', 'LICENSE', 'THIRD-PARTY-NOTICES.md', 'ENGINE-PROVENANCE.json', 'ENGINE-FILES.sha256', $engineSourceArchive)) {
        if (-not (Test-Path -LiteralPath (Join-Path $enginePackage $name) -PathType Leaf)) { throw "Missing motor package file: $name" }
    }
    foreach ($line in (Get-Content -LiteralPath (Join-Path $enginePackage 'ENGINE-FILES.sha256') -Encoding UTF8)) {
        if ($line -notmatch '^([0-9A-Fa-f]{64})  (.+)$') { throw 'Invalid motor manifest entry.' }
        $expected = $Matches[1]
        $engineFile = [System.IO.Path]::GetFullPath((Join-Path $enginePackage $Matches[2]))
        if (-not $engineFile.StartsWith($enginePackage.TrimEnd('\') + '\', [System.StringComparison]::OrdinalIgnoreCase)) { throw 'Motor manifest entry escapes package.' }
        if ((Get-FileHash -LiteralPath $engineFile -Algorithm SHA256).Hash -ne $expected) { throw "Motor package changed: $engineFile" }
    }
    $engineProvenance = Get-Content -LiteralPath (Join-Path $enginePackage 'ENGINE-PROVENANCE.json') -Encoding UTF8 -Raw | ConvertFrom-Json
    if ($engineProvenance.Version -ne $expectedEngineVersion) { throw 'Unexpected motor package version.' }
    if ($BuildNumber -ge 79 -and
        ($snapshot.MotorExecutableSha256 -ine $engineProvenance.ExecutableSha256 -or
         $snapshot.MotorSourceSha256 -ine $engineProvenance.SourceArchiveSha256)) {
        throw 'Motor package hashes differ from the source snapshot.'
    }
    if ((Get-FileHash -LiteralPath (Join-Path $enginePackage 'otr_can.exe') -Algorithm SHA256).Hash -ne $engineProvenance.ExecutableSha256) { throw 'Motor EXE differs from provenance.' }
    if ((Get-FileHash -LiteralPath (Join-Path $enginePackage $engineSourceArchive) -Algorithm SHA256).Hash -ne $engineProvenance.SourceArchiveSha256) { throw 'Motor sources differ from provenance.' }
    $engineDirectory = 'tools\otr-can'
    $bundledEngine = Join-Path $publish $engineDirectory
    [System.IO.Directory]::CreateDirectory($bundledEngine) | Out-Null
    foreach ($file in (Get-ChildItem -LiteralPath $enginePackage -File -Recurse)) {
        $relative = $file.FullName.Substring($enginePackage.Length + 1)
        $destination = Join-Path $bundledEngine $relative
        [System.IO.Directory]::CreateDirectory([System.IO.Path]::GetDirectoryName($destination)) | Out-Null
        Copy-Item -LiteralPath $file.FullName -Destination $destination
        if ((Get-FileHash -LiteralPath $destination -Algorithm SHA256).Hash -ne (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash) { throw "Motor copy differs: $relative" }
    }
    Invoke-Step 'motor-version' (Join-Path $bundledEngine 'otr_can.exe') @('--version')
    if ((Get-Content -LiteralPath (Join-Path $logs 'motor-version.log') -Raw).Trim() -ne "otr_can $expectedEngineVersion") { throw 'Bundled motor version check failed.' }
    Invoke-Step 'motor-capabilities' (Join-Path $bundledEngine 'otr_can.exe') @('capabilities')
    $capabilities = (Get-Content -LiteralPath (Join-Path $logs 'motor-capabilities.log') -Raw) -split '\s+'
    if ($capabilities -notcontains 'mp3-aac-v1') { throw 'Bundled motor does not report the required MP3-to-AAC capability.' }
    if ($capabilities -notcontains 'aac-overlap-v1') { throw 'Bundled motor does not report the required AAC-overlap capability.' }
    if ($audioCandidate -and ('audio-diagnostic-v1' -notin $capabilities -or 'aac-gap-repair-v1' -notin $capabilities)) {
        throw 'Bundled motor does not report the required AAC diagnostics and repair capabilities.'
    }
}
$sourceHash = (Get-FileHash -LiteralPath $sourceArchive -Algorithm SHA256).Hash
$provenance = [ordered]@{
    Version = $version; BuildNumber = $BuildNumber; Candidate = $Candidate
    SetupFile = $packageNames.Setup; PortableFile = $packageNames.Portable
    SourceArchive = [System.IO.Path]::GetFileName($sourceArchive); SourceArchiveSha256 = $sourceHash
    SourceFilesManifestSha256 = $archivedManifestHash; BaseGitCommit = $snapshot.BaseGitCommit
    IncludesWorkingTreeChanges = $snapshot.IncludesWorkingTreeChanges
    SpotlightGitCommit = $snapshot.SpotlightGitCommit
    DotnetSdk = (& $dotnet --version | Out-String).Trim()
    OtrCan = $engineProvenance
    InnoCompilerSha256 = (Get-FileHash -LiteralPath $compiler -Algorithm SHA256).Hash
}
[System.IO.File]::WriteAllText((Join-Path $publish 'RELEASE-PROVENANCE.json'), ($provenance | ConvertTo-Json -Depth 12), $utf8)
Assert-SourceSnapshot
$fileLines = @(Get-ChildItem -LiteralPath $publish -File -Recurse | Sort-Object FullName | ForEach-Object {
    '{0}  {1}' -f (Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash, $_.FullName.Substring($publish.Length + 1).Replace('\', '/')
})
[System.IO.File]::WriteAllLines((Join-Path $output 'PUBLISH-FILES.sha256'), $fileLines, $utf8)
$zipPath = Join-Path $output $packageNames.Portable
[System.IO.Compression.ZipFile]::CreateFromDirectory($publish, $zipPath, [System.IO.Compression.CompressionLevel]::Optimal, $false)
$installerArgs = @("--define=CanPublishDir=$publish", "--define=CanOutputDir=$output", "--define=CanVersion=$version", "--define=CanBuildNumber=$BuildNumber", "--define=CanCandidate=$Candidate")
# Preserve the regular upgrade confirmation and optional desktop shortcut used by Build 77.
if ($BuildNumber -ge 79) { $installerArgs += "--define=CanDisplayVersion=$(([version]$version).ToString(2)) (Build $BuildNumber)" }
Invoke-Step 'installer' $compiler ($installerArgs + (Join-Path $repo 'installer\CutAssistantNext-RELEASE.iss'))
$setupPath = Join-Path $output $packageNames.Setup
if (-not (Test-Path -LiteralPath $setupPath)) { throw 'Installer output missing.' }
$setupVersion = [Diagnostics.FileVersionInfo]::GetVersionInfo($setupPath).FileVersion
if ($setupVersion -ne $fileVersion) { throw "Setup version differs from application: $setupVersion" }
Copy-Item -LiteralPath $sourceArchive -Destination (Join-Path $output ([System.IO.Path]::GetFileName($sourceArchive)))
$artifacts = @((Join-Path $output ([System.IO.Path]::GetFileName($sourceArchive))), $zipPath, $setupPath)
if ($audioCandidate) {
    $motorSource = Join-Path $output ([System.IO.Path]::GetFileName($engineSourceArchive))
    Copy-Item -LiteralPath (Join-Path $bundledEngine $engineSourceArchive) -Destination $motorSource
    $artifacts += $motorSource
}
$artifactLines = $artifacts | ForEach-Object { '{0}  {1}' -f (Get-FileHash -LiteralPath $_ -Algorithm SHA256).Hash, [System.IO.Path]::GetFileName($_) }
[System.IO.File]::WriteAllLines((Join-Path $output 'SHA256SUMS.txt'), [string[]]$artifactLines, $utf8)
Assert-SourceSnapshot
Write-Host "Release packages ready: $output"
