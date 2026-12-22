#requires -Version 7.0
param(
    [string]$AnalysisName = 'analysis-build77-gletschergrab-20261222',
    [string]$ProofName = 'prueffassung-2.0.0-build77-bildzeit-fallback',
    [string]$Mp4Box,
    [string]$Ffprobe,
    [switch]$RunMp4Box
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$a = Join-Path $root "artifacts/$AnalysisName"
$p = Join-Path $root "artifacts/$ProofName"
foreach ($name in @($AnalysisName, $ProofName)) {
    if ($name -notmatch '^[a-zA-Z0-9._-]+$' -or $name -in @('.', '..')) { throw 'Nur lokale Ordnernamen unter artifacts zulässig.' }
}
if (!(Test-Path -LiteralPath $a -PathType Container)) { throw "Analyseordner fehlt: $a" }
New-Item -ItemType Directory -Path $p -Force | Out-Null
Add-Type -LiteralPath (Join-Path $root 'src/CutAssistantNext.Core/bin/Release/net10.0/CutAssistantNext.Core.dll')
Add-Type -LiteralPath (Join-Path $root 'src/CutAssistantNext.Media/bin/Release/net10.0/CutAssistantNext.Media.dll')
$token = [Threading.CancellationToken]::None
$cases = @(
    @{Name='original'; Count=377445; FPS=50; Duration=7548.96; Start=423.76; Keep=6475.28; Ambiguous=$true},
    @{Name='prepared'; Count=377445; FPS=50; Duration=7548.96; Start=423.76; Keep=6475.28; Ambiguous=$true},
    @{Name='control-3'; Count=482403; FPS=50; Duration=9648.10; Start=420; Keep=60; Ambiguous=$true},
    @{Name='control-1'; Count=181161; FPS=25; Ambiguous=$false},
    @{Name='control-2'; FPS=50; Ambiguous=$false}
)
$proof = foreach ($c in $cases) {
    $times = Join-Path $a ($c.Name + '.ffindex_track00.tc.txt')
    $keys = Join-Path $a ($c.Name + '.ffindex_track00.kf.txt')
    $reader = [IO.File]::OpenText($times)
    $strict = $null
    try { $strict = [CutAssistantNext.Media.Analysis.FfmsTimecodeValidator]::ValidateForOtrCanAsync($reader,$token).GetAwaiter().GetResult() }
    catch {
        $errorDetail = $_.Exception
        while ($errorDetail.InnerException -and $errorDetail -isnot [CutAssistantNext.Media.Analysis.FfmsAmbiguousTimecodeException]) { $errorDetail = $errorDetail.InnerException }
        if (!$c.Ambiguous -or $errorDetail -isnot [CutAssistantNext.Media.Analysis.FfmsAmbiguousTimecodeException]) { throw }
        $strict = "Typed ambiguity at frame $($errorDetail.Frame): $($errorDetail.PreviousMicroseconds) / $($errorDetail.CurrentMicroseconds) us"
    } finally { $reader.Dispose() }
    if ($c.Ambiguous -and $strict -is [int]) { throw "Strict validation unexpectedly accepted $($c.Name)" }
    $alternative = 'Not applicable: valid strict index'
    if ($c.Ambiguous) {
        $reader = [IO.File]::OpenText($times)
        $keyReader = [IO.File]::OpenText($keys)
        try {
            $keeps = [CutAssistantNext.Core.Cutting.KeepSegment[]]@([CutAssistantNext.Core.Cutting.KeepSegment]::new(
                [TimeSpan]::FromSeconds($c.Start), [TimeSpan]::FromSeconds($c.Keep)))
            [CutAssistantNext.Media.Analysis.FfmsKeyframeFallbackAssessment]::AssessAsync($reader, $keyReader, $c.Count,
                $c.FPS, [TimeSpan]::FromSeconds($c.Duration), $keeps, $token).GetAwaiter().GetResult() | Out-Null
            $alternative = 'Qualified'
        } finally { $reader.Dispose(); $keyReader.Dispose() }
    }
    [pscustomobject]@{Case=$c.Name; Strict=$strict; Alternative=$alternative; TimecodesSha256=(Get-FileHash -LiteralPath $times).Hash;
        KeyframesSha256=(Get-FileHash -LiteralPath $keys).Hash; Start=$c.Start; Keep=$c.Keep}
}
$proof | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $p 'frame-time-replay.json') -Encoding utf8
$proof | Format-Table Case,Strict,Alternative
if ($RunMp4Box) {
    if (!(Test-Path -LiteralPath $Mp4Box -PathType Leaf) -or !(Test-Path -LiteralPath $Ffprobe -PathType Leaf)) {
        throw 'Für den optionalen Werkzeuglauf MP4Box und ffprobe angeben.'
    }
    $source = Join-Path $a 'prepared.mp4'
    $out = Join-Path $p ('Gletschergrab-Regressionsausgabe-' + [Guid]::NewGuid().ToString('N') + '.mp4')
    $before = (Get-FileHash -LiteralPath $source).Hash
    $range = [CutAssistantNext.Media.Cutting.Mp4BoxSplitRangeBuilder]::Build([TimeSpan]::FromSeconds(423.76),[TimeSpan]::FromSeconds(6475.28),50)
    $workflow = [CutAssistantNext.Media.Cutting.Mp4BoxCutWorkflow]::new([CutAssistantNext.Media.Cutting.Mp4BoxRunner]::new($Mp4Box,$null,$null))
    $analyzer = [CutAssistantNext.Media.Analysis.FfprobeCutOutputAnalyzer]::new($Ffprobe)
    $result = $workflow.RunWithAnalysisAsync($source,$out,[CutAssistantNext.Media.Cutting.Mp4BoxSplitRange[]]@($range),
        $null,$token,$false,$analyzer,$p,$true,$null).GetAwaiter().GetResult()
    $after = (Get-FileHash -LiteralPath $source).Hash
    if ($before -ne $after) { throw 'Arbeitskopie verändert!' }
    [pscustomobject]@{Output=$out; OutputSha256=(Get-FileHash -LiteralPath $out).Hash; SourceBefore=$before;
        SourceAfter=$after; Timeline=$result.Timeline; Warning=$result.AnalysisWarning} |
        ConvertTo-Json -Depth 8 | Set-Content -LiteralPath ($out + '.json') -Encoding utf8
}
