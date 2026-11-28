[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Commit,
    [Parameter(Mandatory)][int]$BuildNumber,
    [Parameter(Mandatory)][string]$OutputDirectory,
    [Parameter(Mandatory)][string]$SpotlightReferenceArchive,
    [Parameter(Mandatory)][ValidatePattern('^[A-Fa-f0-9]{64}$')][string]$SpotlightReferenceSha256
)

$ErrorActionPreference = 'Stop'
$repo = Split-Path -Parent $PSScriptRoot
function Read-Git {
    $result = & git -C $repo @args
    if ($LASTEXITCODE) { throw "Git failed: $($args[0])." }
    $result
}

$commitId = Read-Git rev-parse --verify "$Commit^{commit}"
$gitlink = Read-Git ls-tree $commitId external/spotlight-can
if ($gitlink -notmatch '^160000 commit ([a-f0-9]{40})\s') { throw 'Missing Spotlight gitlink.' }
$spotlightCommit = $Matches[1]
[xml]$props = (Read-Git show "${commitId}:Version.props") -join "`n"
$version = [string]$props.Project.PropertyGroup.Version
if ((Get-FileHash -LiteralPath $SpotlightReferenceArchive).Hash -ine $SpotlightReferenceSha256) {
    throw 'Spotlight reference archive SHA-256 differs.'
}

$output = [IO.Path]::GetFullPath($OutputDirectory)
if (Test-Path -LiteralPath $output) { throw 'Use a new output directory.' }
$null = [IO.Directory]::CreateDirectory($output)
$prefix = "CutAssistantNext-$version-Build$BuildNumber-source"
$snapshotRoot = Join-Path $output $prefix
$gitZip = Join-Path $output 'git-export.zip'
Read-Git archive --format=zip "--output=$gitZip" $commitId
[IO.Compression.ZipFile]::ExtractToDirectory($gitZip, $snapshotRoot)
Remove-Item -LiteralPath $gitZip

function Read-Entry($Entry) {
    $reader = [IO.StreamReader]::new($Entry.Open())
    try { $reader.ReadToEnd() } finally { $reader.Dispose() }
}
$reference = [IO.Compression.ZipFile]::OpenRead((Resolve-Path -LiteralPath $SpotlightReferenceArchive).Path)
try {
    $snapshot = $reference.Entries | Where-Object FullName -Match '/SOURCE-SNAPSHOT\.json$'
    $previous = Read-Entry $snapshot | ConvertFrom-Json
    if ($previous.SpotlightGitCommit -cne $spotlightCommit -or $previous.SpotlightIncludesWorkingTreeChanges) {
        throw 'Spotlight reference does not match the frozen gitlink.'
    }
    $manifest = $reference.Entries | Where-Object FullName -Match '/SOURCE-FILES\.sha256$'
    $referenceRoot = $manifest.FullName -replace 'SOURCE-FILES\.sha256$', ''
    $spotlightFiles = 0
    foreach ($line in ((Read-Entry $manifest) -split '\r?\n')) {
        if ($line -notmatch '^([A-Fa-f0-9]{64})  (external/spotlight-can/.+)$') { continue }
        $expected = $Matches[1]
        $relative = $Matches[2]
        $target = Join-Path $snapshotRoot $relative
        if (![IO.Path]::GetFullPath($target).StartsWith((Join-Path $snapshotRoot 'external/spotlight-can') + '\', [StringComparison]::OrdinalIgnoreCase)) {
            throw 'Spotlight file escapes its intended directory.'
        }
        $null = [IO.Directory]::CreateDirectory((Split-Path -Parent $target))
        $entry = $reference.GetEntry($referenceRoot + $relative)
        if (!$entry) { throw "Spotlight entry missing: $relative." }
        [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $target)
        if ((Get-FileHash -LiteralPath $target).Hash -ine $expected) { throw "Spotlight file differs: $relative." }
        $spotlightFiles++
    }
    if ($spotlightFiles -eq 0) { throw 'The Spotlight export is empty.' }
} finally { $reference.Dispose() }

$metadata = [ordered]@{
    Product = 'Cut Assistant Next'
    Version = $version
    BuildNumber = $BuildNumber
    FileVersion = "$version.$BuildNumber"
    Candidate = ''
    BaseGitCommit = $commitId
    IncludesWorkingTreeChanges = $false
    SpotlightGitCommit = $spotlightCommit
    SpotlightIncludesWorkingTreeChanges = $false
    SpotlightReferenceSha256 = $SpotlightReferenceSha256.ToUpperInvariant()
    OtrCanVersion = $previous.OtrCanVersion
    MotorSourceSha256 = $previous.MotorSourceSha256
    MotorExecutableSha256 = $previous.MotorExecutableSha256
}
$utf8 = [Text.UTF8Encoding]::new($false)
[IO.File]::WriteAllText((Join-Path $snapshotRoot 'SOURCE-SNAPSHOT.json'), ($metadata | ConvertTo-Json) + "`n", $utf8)
$files = [string[]]@(Get-ChildItem -LiteralPath $snapshotRoot -File -Recurse | ForEach-Object {
    [IO.Path]::GetRelativePath($snapshotRoot, $_.FullName).Replace('\', '/')
})
[Array]::Sort($files, [StringComparer]::Ordinal)
$hashes = foreach ($file in $files) { '{0}  {1}' -f (Get-FileHash -LiteralPath (Join-Path $snapshotRoot $file)).Hash, $file }
[IO.File]::WriteAllText((Join-Path $snapshotRoot 'SOURCE-FILES.sha256'), ($hashes -join "`n") + "`n", $utf8)

$archivePath = Join-Path $output "$prefix.zip"
$zip = [IO.Compression.ZipFile]::Open($archivePath, [IO.Compression.ZipArchiveMode]::Create)
$timestamp = [DateTimeOffset]::Parse((Read-Git show -s --format=%cI $commitId)).ToUniversalTime()
try {
    foreach ($file in @($files) + 'SOURCE-FILES.sha256') {
        $entry = $zip.CreateEntry("$prefix/$file", [IO.Compression.CompressionLevel]::Optimal)
        $entry.LastWriteTime = $timestamp
        $inputFile = [IO.File]::OpenRead((Join-Path $snapshotRoot $file))
        try {
            $stream = $entry.Open()
            try { $inputFile.CopyTo($stream) } finally { $stream.Dispose() }
        } finally { $inputFile.Dispose() }
    }
} finally { $zip.Dispose() }
Get-Item -LiteralPath $archivePath
