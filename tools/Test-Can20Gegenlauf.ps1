[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$TestBin,
    [Parameter(Mandatory)][string]$ProductDir,
    [switch]$AclOnly
)

$ErrorActionPreference = 'Stop'
$runner = (Get-Command dotnet -CommandType Application).Path
$testFolder = (Get-Item -LiteralPath $TestBin).FullName
$productFolder = (Get-Item -LiteralPath $ProductDir).FullName
$libraries = @(
    'CutAssistantNext.App.dll', 'CutAssistantNext.Core.dll', 'CutAssistantNext.Cutlists.dll',
    'CutAssistantNext.Media.dll', 'SpotlightCan.Core.dll', 'SpotlightCan.Media.dll', 'SpotlightCan.Wpf.dll'
)
$hashes = foreach ($library in $libraries) {
    $tested = Get-FileHash -LiteralPath (Join-Path $testFolder $library)
    $packaged = Get-FileHash -LiteralPath (Join-Path $productFolder $library)
    if ($tested.Hash -ne $packaged.Hash) {
        throw "Produkt- und Testbibliothek weichen ab: $library"
    }
    [pscustomobject]@{ Datei = $library; SHA256 = $tested.Hash }
}

$tempPath = (Get-Item -LiteralPath $env:TEMP).FullName
$drive = [IO.DriveInfo]::new([IO.Path]::GetPathRoot($tempPath))
if ($drive.DriveType -ne [IO.DriveType]::Fixed -or $drive.DriveFormat -ne 'NTFS') {
    throw 'Für den Gegenlauf wird ein temporärer Ordner auf einem lokalen NTFS-Laufwerk benötigt.'
}
$root = Join-Path $tempPath ("CAN-2.0-Gegenlauf-" + [guid]::NewGuid().ToString('N'))
$fixture = Join-Path $root 'Testdaten'
$results = Join-Path $root 'Ergebnisse'
New-Item -ItemType Directory -Path $root | Out-Null
New-Item -ItemType Directory -Path $fixture, $results | Out-Null
$hashes | Export-Csv -Encoding UTF8 -LiteralPath (Join-Path $results 'Bibliotheken.csv')
& $runner --info | Out-File -Encoding UTF8 -LiteralPath (Join-Path $results 'dotnet-info.txt')
$PSVersionTable | Out-String | Out-File -Encoding UTF8 -LiteralPath (Join-Path $results 'powershell-info.txt')

$cases = @(
    @{
        Name = 'ACL'
        Assembly = 'CutAssistantNext.App.Tests.dll'
        Tests = @(
            'Services.CutlistAutomaticSaveTests.RejectsUnwritableFolderAndRestoresOnlyItsChangedAccessPermissions',
            'Services.Cutting.MovieOutputTargetResolverTests.RejectsUnwritableFolderWithSettingsHintAndNoProbeLeftBehind',
            'Settings.WorkingDirectoryInfoTests.MissingReadPermissionIsReportedAndAclIsRestored',
            'Settings.Build62SettingsTests.WorkspaceRejectsActualMissingWritePermissionAndLeavesNoProbe'
        )
    },
    @{
        Name = 'Medienprozesse'
        Assembly = 'CutAssistantNext.Media.Tests.dll'
        Tests = @(
            'Tools.CutToolRunnerTests.CancellationTerminatesChildProcessBeforeReturning',
            'Tools.ToolProbeRunnerTests.ReadsBothOutputStreamsAndPreservesFailureExitCode',
            'Tools.ToolProbeRunnerTests.ConcurrentReadersAvoidDeadlockOnLargeHelpOutput'
        )
    }
)

$originalTemp = $env:TEMP
$originalTmp = $env:TMP
$failed = $false
try {
    $env:TEMP = $fixture
    $env:TMP = $fixture
    foreach ($group in $cases) {
        if ($AclOnly -and $group.Name -ne 'ACL') { continue }
        $namespace = $group.Assembly.Substring(0, $group.Assembly.Length - '.dll'.Length)
        $qualifiedNames = @($group.Tests | ForEach-Object { "$namespace.$_" })
        $filter = ($qualifiedNames | ForEach-Object { "FullyQualifiedName=$_" }) -join '|'
        $resultName = "$($group.Name).trx"
        & $runner test (Join-Path $testFolder $group.Assembly) --filter $filter --results-directory $results --logger "trx;LogFileName=$resultName"
        $exitCode = $LASTEXITCODE
        $trxFile = Join-Path $results $resultName
        if (-not (Test-Path -LiteralPath $trxFile -PathType Leaf)) {
            Write-Warning "Keine TRX-Datei für $($group.Name). Exitcode $exitCode."
            $failed = $true
            continue
        }
        [xml]$trx = Get-Content -Raw -LiteralPath $trxFile
        $counter = $trx.TestRun.ResultSummary.Counters
        $passedNames = @($trx.TestRun.Results.UnitTestResult |
            Where-Object { $_.outcome -eq 'Passed' } | ForEach-Object { $_.testName })
        $expected = $qualifiedNames.Count
        if ($exitCode -ne 0 -or [int]$counter.total -ne $expected -or
            [int]$counter.passed -ne $expected -or @(
                Compare-Object $qualifiedNames $passedNames
            ).Count -ne 0) {
            $failed = $true
        }
        Write-Host ("{0}: {1}/{2} bestanden. Exitcode {3}." -f $group.Name, $counter.passed, $expected, $exitCode)
    }
}
finally {
    $env:TEMP = $originalTemp
    $env:TMP = $originalTmp
    Write-Host "Nachweise: $results"
}
if ($failed) { exit 1 }
