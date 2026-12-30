[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$PackageDirectory,
    [switch]$Publish
)

$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'release-package-names.ps1')
$directory = (Resolve-Path -LiteralPath $PackageDirectory).Path
$plan = Get-Content -LiteralPath (Join-Path $directory 'RELEASE-UPLOAD.json') -Raw -Encoding UTF8 | ConvertFrom-Json
$provenance = Get-Content -LiteralPath (Join-Path $directory 'RELEASE-PROVENANCE.json') -Raw -Encoding UTF8 | ConvertFrom-Json
if ($plan.Repository -cne 'jmagull/cut-assistant-next' -or $plan.Tag -cne "v$($provenance.Version)-build$($provenance.BuildNumber)" -or
    $plan.Commit -cne $provenance.BaseGitCommit -or $plan.Commit -notmatch '^[a-f0-9]{40}$') {
    throw 'Release plan does not identify the packaged source.'
}

$assetPaths = @{}
foreach ($asset in $plan.Assets) {
    if ($asset.Name -notmatch '^[A-Za-z0-9_.-]+$' -or $assetPaths.ContainsKey($asset.Name)) {
        throw 'Invalid or duplicate asset name.'
    }
    $path = Join-Path $directory $asset.Name
    if ((Get-Item -LiteralPath $path).Length -ne $asset.Bytes -or (Get-FileHash -LiteralPath $path).Hash -ine $asset.Sha256) {
        throw "Asset bytes differ from the prepared plan: $($asset.Name)."
    }
    $assetPaths[$asset.Name] = $path
}
$packageNames = Get-CanReleasePackageNames "$($provenance.Version).$($provenance.BuildNumber)"
if ($provenance.SetupFile -cne $packageNames.Setup -or $provenance.PortableFile -cne $packageNames.Portable) {
    throw 'Package names differ from the prepared source/version provenance.'
}
foreach ($required in @($packageNames.Setup, $packageNames.Portable, $provenance.SourceArchive,
    'SHA256SUMS.txt', 'RELEASE-NOTES.md')) {
    if (!$assetPaths.ContainsKey($required)) { throw "Missing release asset: $required." }
}
$notes = Join-Path $directory 'RELEASE-NOTES.md'
$utf8 = [Text.UTF8Encoding]::new($false, $true)
$expectedBody = [IO.File]::ReadAllText($notes, $utf8).Replace("`r`n", "`n").TrimEnd()
if ($expectedBody.Length -eq 0) { throw 'Release notes are empty.' }
Write-Output "Verified $($assetPaths.Count) local assets for $($plan.Tag) at $($plan.Commit)."
if (!$Publish) { return }

function Invoke-Gh {
    $output = & gh @args
    if ($LASTEXITCODE) { throw "GitHub CLI failed: $($args[0]) $($args[1])." }
    $output
}

function Find-Release {
    $pages = Invoke-Gh api --paginate --slurp "repos/$($plan.Repository)/releases?per_page=100" | Out-String | ConvertFrom-Json -NoEnumerate
    $found = @(foreach ($page in $pages) { $page | Where-Object tag_name -CEQ $plan.Tag })
    if ($found.Count -gt 1) { throw 'Multiple releases have the expected tag.' }
    $found | Select-Object -First 1
}

function Assert-Release($Release, [switch]$Complete) {
    if (!$Release -or $Release.tag_name -cne $plan.Tag -or $Release.name -cne $plan.Title -or
        $Release.prerelease -or !$Release.body -or $Release.body.Replace("`r`n", "`n").TrimEnd() -cne $expectedBody) {
        throw 'GitHub release metadata or UTF-8 notes differ from the prepared release.'
    }
    $names = [Collections.Generic.HashSet[string]]::new([StringComparer]::Ordinal)
    foreach ($asset in $Release.assets) {
        $match = @($plan.Assets | Where-Object Name -CEQ $asset.name)
        if ($match.Count -ne 1 -or !$names.Add($asset.name) -or $asset.state -cne 'uploaded' -or
            $asset.size -ne $match[0].Bytes -or $asset.digest -ine "sha256:$($match[0].Sha256)") {
            throw "Unexpected GitHub asset: $($asset.name)."
        }
    }
    if ($Complete -and $names.Count -ne $assetPaths.Count) { throw 'GitHub release assets are incomplete.' }
}

$oldEncoding = [Console]::OutputEncoding
$oldInput = [Console]::InputEncoding
$oldOutput = $OutputEncoding
try {
    [Console]::OutputEncoding = $utf8
    [Console]::InputEncoding = $utf8
    $OutputEncoding = $utf8
    $ref = "refs/tags/$($plan.Tag)"
    $peeledRef = $ref + '^{}'
    $lines = & git ls-remote "https://github.com/$($plan.Repository).git" $ref $peeledRef
    if ($LASTEXITCODE) { throw 'Unable to verify the approved remote tag.' }
    $refs = @{}
    foreach ($line in $lines) {
        $sha, $name = $line -split "`t", 2
        $refs[$name] = $sha
    }
    $tagCommit = if ($refs.ContainsKey($peeledRef)) { $refs[$peeledRef] } else { $refs[$ref] }
    if ($tagCommit -cne $plan.Commit) { throw 'The remote tag must already point to the prepared commit.' }

    $release = Find-Release
    if (!$release) {
        Invoke-Gh release create $plan.Tag --repo $plan.Repository --verify-tag --draft --title $plan.Title --notes-file $notes
        $release = Find-Release
        if (!$release.draft) { throw 'Unable to find the created draft by its tag.' }
    }
    Assert-Release $release
    if ($release.draft) {
        $missing = @($plan.Assets | Where-Object { $_.Name -cnotin @($release.assets.name) } |
            ForEach-Object { $assetPaths[$_.Name] })
        if ($missing.Count) { Invoke-Gh release upload $plan.Tag --repo $plan.Repository @missing }
        $release = Find-Release
        Assert-Release $release -Complete
        Invoke-Gh release edit $plan.Tag --repo $plan.Repository --draft=false --latest
    }
    $published = Invoke-Gh api "repos/$($plan.Repository)/releases/latest" | Out-String | ConvertFrom-Json
    Assert-Release $published -Complete
    if ($published.draft -or $published.id -ne $release.id) { throw 'The expected release is not GitHub Latest.' }

    $download = Join-Path $directory ("published-verified-" + [Guid]::NewGuid().ToString('N'))
    $null = [IO.Directory]::CreateDirectory($download)
    Invoke-Gh release download $plan.Tag --repo $plan.Repository --dir $download
    foreach ($asset in $plan.Assets) {
        $file = Join-Path $download $asset.Name
        if ((Get-Item -LiteralPath $file).Length -ne $asset.Bytes -or (Get-FileHash -LiteralPath $file).Hash -ine $asset.Sha256) {
            throw "Published download differs: $($asset.Name)."
        }
    }
    Write-Output $published.html_url
} finally {
    [Console]::OutputEncoding = $oldEncoding
    [Console]::InputEncoding = $oldInput
    $OutputEncoding = $oldOutput
}
