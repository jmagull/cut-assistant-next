param(
    [Parameter(Mandatory)] [string] $Engine,
    [Parameter(Mandatory)] [string] $Indexer,
    [Parameter(Mandatory)] [string] $Originals,
    [Parameter(Mandatory)] [string] $Work,
    [ValidateSet('Katie-C1','NCIS-Sydney','Wild-Card','Swiss1-EAC3','NCIS-Shucked')]
    [Parameter(Mandatory)] [string] $Case,
    [string] $Ffmpeg = 'ffmpeg.exe',
    [string] $Ffprobe = 'ffprobe.exe',
    [switch] $Regular
)

$ErrorActionPreference = 'Stop'
$PSNativeCommandUseErrorActionPreference = $false
$culture = [Globalization.CultureInfo]::InvariantCulture
$Engine = (Resolve-Path -LiteralPath $Engine).Path
$Indexer = (Resolve-Path -LiteralPath $Indexer).Path
$Ffmpeg = (Get-Command $Ffmpeg).Source
$Ffprobe = (Get-Command $Ffprobe).Source
$names = @{
    'Katie-C1' = 'Katie_Fforde_-_Wie_Feuer_und_Wasser*.HQ.mp4'
    'NCIS-Sydney' = 'NCIS__Sydney__Breathless*.HQ.mp4'
    'Wild-Card' = 'Wild_Card_26.11.09*.HD.mp4'
    'Swiss1-EAC3' = 'Geister_der_Weihnacht_-_Koenigin_des_Winters*.HD.mp4'
    'NCIS-Shucked' = 'NCIS__Sydney__Shucked*.HQ.mp4'
}
$candidates = @(Get-ChildItem -LiteralPath $Originals -File -Filter $names[$Case])
if ($candidates.Count -ne 1) { throw "Original fehlt oder ist mehrdeutig: $Case" }
$original = $candidates[0]
$cutlist = Get-Content -LiteralPath ($original.FullName + '.cutlist') -Raw
function CutlistValue([string] $Name) {
    [regex]::Match($cutlist, "(?m)^$Name=(.+?)\r?$").Groups[1].Value
}
if ((CutlistValue 'ApplyToFile') -ne $original.Name -or
    [long](CutlistValue 'OriginalFileSizeBytes') -ne $original.Length) {
    throw "Cutlist passt nicht zur Originalaufnahme: $Case"
}
if ($Case -eq 'Katie-C1' -and (CutlistValue 'CutlistId') -ne '2082869') { throw 'Cutlist 2082869 erwartet.' }
$fps = [int](CutlistValue 'FramesPerSecond')
$cuts = [regex]::Matches($cutlist, '(?m)^\[Cut\d+\]\r?\nStart=([0-9.]+)\r?\nDuration=([0-9.]+)\r?$')
if (!$cuts.Count -or $cuts.Count -ne [int](CutlistValue 'NoOfCuts') -or $fps -notin 25,50) {
    throw "Cutlist ist unvollständig oder verwendet eine unerwartete Bildrate: $Case"
}
$outputStart = 0
$intervals = @(foreach ($cut in $cuts) {
    $start = [decimal]::Parse($cut.Groups[1].Value,$culture)
    $end = $start + [decimal]::Parse($cut.Groups[2].Value,$culture)
    $fromFrame = [long][Math]::Round($start * $fps)
    $toFrame = [long][Math]::Round($end * $fps)
    [ordered]@{
        start_frame = $fromFrame; end_frame = $toFrame
        start = $fromFrame / $fps; end = $toFrame / $fps
        output_start = $outputStart / $fps
    }
    $outputStart += $toFrame - $fromFrame
})
if ($Case -eq 'NCIS-Sydney' -and !($intervals | Where-Object { $_.start -le 3858.645333 -and $_.end -gt 3858.656 })) {
    throw 'Die Cutlist enthält die bekannte Audiofehlerstelle nicht vollständig.'
}
$retained = 'frames:' + (($intervals | ForEach-Object { '[{0},{1}]' -f $_.start_frame,$_.end_frame }) -join '')
if (Test-Path -LiteralPath $Work) { throw 'Für jeden Prüflauf einen neuen Arbeitsordner angeben.' }
[void][IO.Directory]::CreateDirectory($Work)
$root = (Resolve-Path -LiteralPath $Work).Path
$casePath = Join-Path $root $Case
$motorWork = Join-Path $casePath 'motor'
[void][IO.Directory]::CreateDirectory($motorWork)
$indexFile = Join-Path $motorWork 'source.ffindex'
$output = Join-Path $casePath 'light.mp4'
$timer = [Diagnostics.Stopwatch]::StartNew()
& $Indexer -c -k $original.FullName $indexFile *> (Join-Path $casePath 'index.log')
if ($LASTEXITCODE) { throw 'FFMS2-Indexierung fehlgeschlagen.' }
$indexMs = $timer.ElapsedMilliseconds
$timer.Restart()
$arguments = @('-vv','cut-can','--input',$original.FullName,'--output',$output,'--index',$indexFile,
    '--temp-dir',$motorWork,'--cutlist',$retained,'--ffmpeg',$Ffmpeg,'--ffprobe',$Ffprobe)
if (!$Regular) { $arguments += '--copy-audio-packets' }
& $Engine @arguments *> (Join-Path $casePath 'motor.log')
if ($LASTEXITCODE) { throw "Motorschnitt fehlgeschlagen: $(Join-Path $casePath 'motor.log')" }
$cutMs = $timer.ElapsedMilliseconds
$timer.Restart()
& $Ffmpeg -v error -xerror -i $output -map '0:v:0' -map '0:a?' -f null NUL *> (Join-Path $casePath 'decode.log')
if ($LASTEXITCODE) { throw 'Vollständige Dekodierung der MP4 fehlgeschlagen.' }
$decodeMs = $timer.ElapsedMilliseconds
$media = & $Ffprobe -v error -show_streams -of json -i $output | ConvertFrom-Json
if ($LASTEXITCODE) { throw 'MP4-Spuren konnten nicht gelesen werden.' }
$video = @($media.streams | Where-Object codec_type -eq 'video')[0]
if ([long]$video.nb_frames -ne $outputStart) { throw 'Bildanzahl weicht vom Schnittplan ab.' }
$data = [ordered]@{
    input = $original.Name; intervals = $intervals; cutlist_id = CutlistValue 'CutlistId'
    mode = if ($Regular) { 'otr-can' } else { 'otr-can Light' }
    index_ms = $indexMs; cut_ms = $cutMs; decode_ms = $decodeMs
    light = @{ decode = @{ exit = 0 }; video_stream = $video }
    audio = @($media.streams | Where-Object codec_type -eq 'audio' |
        Select-Object codec_name,channels,sample_rate,nb_frames,duration,tags)
}
$data | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath (Join-Path $root "$Case.json") -Encoding utf8
Write-Output "${Case}: $($video.nb_frames) Frames, Schnitt $cutMs ms, vollständige Dekodierung $decodeMs ms"
