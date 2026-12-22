<# Reproduces CAN's AVI preparation and FFMS2 indexing without cutting or changing inputs.
   Requires PowerShell 7; writes exclusively to a new directory in this development worktree. #>
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Source,
    [Parameter(Mandatory)][string]$Cutlist,
    [Parameter(Mandatory)][string]$ExistingOutput,
    [Parameter(Mandatory)][string]$Ffmpeg,
    [Parameter(Mandatory)][string]$Ffprobe,
    [Parameter(Mandatory)][string]$FfmsIndex,
    [Parameter(Mandatory)][string]$AnalysisName,
    [string[]]$Controls = @()
)
$ErrorActionPreference = 'Stop'
if ($PSVersionTable.PSVersion.Major -lt 7) { throw 'PowerShell 7 required.' }
if ($AnalysisName -notmatch '^analysis-[a-zA-Z0-9-]+$') { throw 'Invalid analysis directory name.' }
$repo = Split-Path -Parent $PSScriptRoot
$work = Join-Path (Join-Path $repo 'artifacts') $AnalysisName
if (Test-Path -LiteralPath $work) { throw "Analysis directory already exists: $work" }
$inputs = @($Source, $Cutlist, $ExistingOutput) + $Controls
foreach ($file in ($inputs + @($Ffmpeg, $Ffprobe, $FfmsIndex))) {
    if (-not (Test-Path -LiteralPath $file -PathType Leaf)) { throw "Missing file: $file" }
}
New-Item -ItemType Directory -Path $work | Out-Null

function Invoke-Checked([string]$Exe, [string[]]$Arguments, [string]$Label) {
    $stdout = Join-Path $work "$Label.stdout.txt"
    $stderr = Join-Path $work "$Label.stderr.txt"
    [pscustomobject]@{ Tool = $Exe; Arguments = $Arguments } |
        ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $work "$Label.command.json") -Encoding utf8
    & $Exe @Arguments 1> $stdout 2> $stderr
    $code = $LASTEXITCODE
    Write-Host "$Label : exit $code"
    if ($code -ne 0) { throw "$Label failed: $code (see $stderr)" }
}

function Get-Identity([string[]]$Files) {
    foreach ($path in $Files) {
        $file = Get-Item -LiteralPath $path
        [pscustomobject]@{ Path = $file.FullName; Length = $file.Length; LastWriteTimeUtc = $file.LastWriteTimeUtc.ToString('o'); SHA256 = (Get-FileHash -LiteralPath $file.FullName -Algorithm SHA256).Hash }
    }
}

function Get-VideoEvidence([string]$Path, [string]$Label, [switch]$ComparePackets) {
    Invoke-Checked $Ffprobe @('-v','error','-show_streams','-show_format','-of','json',$Path) "$Label-streams"
    # FFMS2's complete presentation timecode and keyframe sequence, identical options to CAN.
    $index = Join-Path $work "$Label.ffindex"
    Invoke-Checked $FfmsIndex @('-c','-k',$Path,$index) "$Label-index"
    if ($ComparePackets) {
        Invoke-Checked $Ffprobe @('-v','error','-select_streams','v:0','-show_packets','-show_entries','packet=pts,pts_time,dts,dts_time,duration,duration_time,size,flags,pos','-of','compact=p=0:nk=0',$Path) "$Label-packets"
        # Decode only the first 15 s for a second, independent view of the affected area.
        # Complete decoded-image timecodes are obtained from FFMS2 above.
        Invoke-Checked $Ffprobe @('-v','error','-select_streams','v:0','-read_intervals','%+15','-show_frames','-show_entries','frame=pts,pts_time,pkt_dts,pkt_dts_time,best_effort_timestamp,best_effort_timestamp_time,duration,duration_time,pkt_pos,key_frame,pict_type','-of','compact=p=0:nk=0',$Path) "$Label-frames-first15s"
    }
}

$before = @(Get-Identity $inputs)
$before | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $work 'input-before.json') -Encoding utf8
try {
    Invoke-Checked $Ffmpeg @('-version') 'ffmpeg-version'
    Invoke-Checked $Ffprobe @('-version') 'ffprobe-version'
    Get-FileHash -LiteralPath @($Ffmpeg,$Ffprobe,$FfmsIndex) -Algorithm SHA256 |
        ConvertTo-Json | Set-Content -LiteralPath (Join-Path $work 'tools-sha256.json') -Encoding utf8
    Get-Item -LiteralPath $FfmsIndex | ForEach-Object VersionInfo | Select-Object FileVersion,ProductVersion |
        ConvertTo-Json | Set-Content -LiteralPath (Join-Path $work 'ffmsindex-version.json') -Encoding utf8
    $prepared = Join-Path $work 'prepared.mp4'
    Invoke-Checked $Ffmpeg @('-hide_banner','-nostdin','-n','-i',$Source,'-map','0','-c','copy','-f','mp4',$prepared) 'remux'
    Get-VideoEvidence $Source 'original' -ComparePackets
    Get-VideoEvidence $prepared 'prepared' -ComparePackets
    for ($i=0; $i -lt $Controls.Count; $i++) {
        Get-VideoEvidence $Controls[$i] ('control-' + ($i+1))
    }
} finally {
    $after = @(Get-Identity $inputs)
    $after | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $work 'input-after.json') -Encoding utf8
    if (Compare-Object $before $after -Property Path,Length,LastWriteTimeUtc,SHA256) {
        throw 'Input identity differs. Investigate before accepting the analysis.'
    }
    Write-Host 'Input identity unchanged (SHA-256, length and modification time).'
}
Write-Host "Evidence: $work"
