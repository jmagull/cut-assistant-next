<# Summarizes evidence from Analyze-Build77-FrameTimes.ps1; no media writes. #>
[CmdletBinding()]
param([Parameter(Mandatory)][string]$AnalysisName, [string]$ValidatorAssembly)
$ErrorActionPreference = 'Stop'
if ($AnalysisName -notmatch '^analysis-[a-zA-Z0-9-]+$') { throw 'Invalid analysis directory name.' }
$work = Join-Path (Join-Path (Split-Path -Parent $PSScriptRoot) 'artifacts') $AnalysisName
if (-not (Test-Path -LiteralPath $work -PathType Container)) { throw 'Analysis directory not found.' }

Add-Type -TypeDefinition @'
using System;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;

public static class CanFrameEvidence
{
    private static readonly CultureInfo Inv = CultureInfo.InvariantCulture;
    public static object Timecodes(string path)
    {
        using var reader = File.OpenText(path);
        if (reader.ReadLine() != "# timecode format v2") throw new InvalidDataException(path);
        int count = 0, duplicates = 0, backwards = 0, non20ms = 0, non40ms = 0;
        double first = 0, last = 0;
        ulong previous = 0;
        object firstFailure = null;
        var prefixDeviations = new List<string>();
        var firstDuplicateFrames = new List<int>();
        var duplicateSpacing = new Dictionary<string,int>();
        int previousDuplicate = 0;
        string line;
        while ((line = reader.ReadLine()) != null)
        {
            double ms = double.Parse(line, Inv);
            // Same conversion as the production validator, not a repair.
            ulong current = (ulong)(ms / 1000d * 1_000_000d);
            ++count;
            if (count == 1) first = ms;
            else
            {
                if (current == previous) {
                    ++duplicates;
                    if (firstDuplicateFrames.Count < 10) firstDuplicateFrames.Add(count);
                    if (previousDuplicate != 0) {
                        string distance = (count - previousDuplicate).ToString(Inv);
                        duplicateSpacing[distance] = duplicateSpacing.TryGetValue(distance, out int seen) ? seen + 1 : 1;
                    }
                    previousDuplicate = count;
                }
                if (current < previous) ++backwards;
                if (current <= previous && firstFailure == null)
                    firstFailure = new { Frame = count, Line = count + 1, PreviousMs = last, CurrentMs = ms };
                if (Math.Abs(ms - last - 20) > 0.002) {
                    ++non20ms;
                    if (count <= 260 && prefixDeviations.Count < 10) prefixDeviations.Add($"{count}: {last.ToString(Inv)} -> {ms.ToString(Inv)}");
                }
                if (Math.Abs(ms - last - 40) > 0.002) ++non40ms;
            }
            last = ms; previous = current;
        }
        return new { Count = count, FirstMs = first, LastMs = last, Duplicates = duplicates, Backwards = backwards, Non20ms = non20ms, Non40ms = non40ms, FirstFailure = firstFailure, FirstDuplicateFrames = firstDuplicateFrames, DuplicateSpacing = duplicateSpacing, Prefix20msDeviations = prefixDeviations };
    }

    private static Dictionary<string,string> Fields(string line) => line.Split('|').Select(s => s.Split(new[]{'='}, 2)).Where(s => s.Length == 2).ToDictionary(s => s[0], s => s[1]);
    private static long[] Basis(string text) => text.Split('/').Select(x => long.Parse(x, Inv)).ToArray();
    private static bool EqualTime(string x, string y, long[] a, long[] b)
    {
        if (!long.TryParse(x, NumberStyles.Integer, Inv, out long i) || !long.TryParse(y, NumberStyles.Integer, Inv, out long j)) return x == y;
        return (decimal)i * a[0] * b[1] == (decimal)j * b[0] * a[1];
    }
    public static object Compare(string left, string right, string basisLeft, string basisRight, bool frames)
    {
        var a = Basis(basisLeft); var b = Basis(basisRight);
        string[] fields = frames ? new[]{"pts", "pkt_dts", "best_effort_timestamp", "duration", "key_frame", "pict_type"} : new[]{"pts", "dts", "duration", "size", "flags"};
        var count = fields.ToDictionary(k=>k,k=>0);
        var first = new Dictionary<string,object>();
        var ptsA = new HashSet<long>(); var ptsB = new HashSet<long>();
        var durationA = new Dictionary<string,int>(); var durationB = new Dictionary<string,int>();
        int paired=0, leftCount=0, rightCount=0, ptsRepeatedA=0, ptsRepeatedB=0;
        long? prevDtsA=null, prevDtsB=null; int nonIncreasingDtsA=0, nonIncreasingDtsB=0;
        using var r1=File.OpenText(left); using var r2=File.OpenText(right);
        while (true) {
            string x=r1.ReadLine(), y=r2.ReadLine();
            if(x==null && y==null) break;
            // ffprobe compact output uses one record per line for the selected fields.
            if(x!=null) ++leftCount;
            if(y!=null) ++rightCount;
            if(x==null || y==null) continue;
            ++paired;
            var f1=Fields(x); var f2=Fields(y);
            if(f1.TryGetValue("duration_time",out string d1)) durationA[d1]=durationA.TryGetValue(d1,out int n1)?n1+1:1;
            if(f2.TryGetValue("duration_time",out string d2)) durationB[d2]=durationB.TryGetValue(d2,out int n2)?n2+1:1;
            foreach(var k in fields) {
                f1.TryGetValue(k,out string p); f2.TryGetValue(k,out string q);
                bool equal = k=="size" || k=="flags" || k=="key_frame" || k=="pict_type" ? p==q : EqualTime(p,q,a,b);
                if(!equal) { ++count[k]; if(!first.ContainsKey(k)) first.Add(k,new { Record=paired, Original=p, Prepared=q, OriginalLine=x, PreparedLine=y }); }
            }
            if(f1.TryGetValue("pts",out string pa) && long.TryParse(pa,out long ia) && !ptsA.Add(ia)) ++ptsRepeatedA;
            if(f2.TryGetValue("pts",out string pb) && long.TryParse(pb,out long ib) && !ptsB.Add(ib)) ++ptsRepeatedB;
            if(f1.TryGetValue("dts",out string da) && long.TryParse(da,out long ad)) { if(prevDtsA.HasValue && ad<=prevDtsA.Value) ++nonIncreasingDtsA; prevDtsA=ad; }
            if(f2.TryGetValue("dts",out string db) && long.TryParse(db,out long bd)) { if(prevDtsB.HasValue && bd<=prevDtsB.Value) ++nonIncreasingDtsB; prevDtsB=bd; }
        }
        return new { OriginalCount=leftCount, PreparedCount=rightCount, Paired=paired, Differences=count, FirstDifferences=first, RepeatedPtsOriginal=ptsRepeatedA, RepeatedPtsPrepared=ptsRepeatedB, NonIncreasingDtsOriginal=nonIncreasingDtsA, NonIncreasingDtsPrepared=nonIncreasingDtsB, DurationSecondsHistogramOriginal=durationA, DurationSecondsHistogramPrepared=durationB };
    }
}
'@

$original = Get-Content -Raw -LiteralPath (Join-Path $work 'original-streams.stdout.txt') | ConvertFrom-Json
$prepared = Get-Content -Raw -LiteralPath (Join-Path $work 'prepared-streams.stdout.txt') | ConvertFrom-Json
$a = ($original.streams | Where-Object codec_type -eq 'video' | Select-Object -First 1).time_base
$b = ($prepared.streams | Where-Object codec_type -eq 'video' | Select-Object -First 1).time_base
$timecodes = foreach ($file in Get-ChildItem -LiteralPath $work -Filter '*_track00.tc.txt') {
    [pscustomobject]@{ File=$file.Name; SHA256=(Get-FileHash -LiteralPath $file.FullName).Hash; Summary=[CanFrameEvidence]::Timecodes($file.FullName) }
}
$report = [pscustomobject]@{
    OriginalTimeBase=$a; PreparedTimeBase=$b; Timecodes=@($timecodes)
    Packets=[CanFrameEvidence]::Compare((Join-Path $work 'original-packets.stdout.txt'),(Join-Path $work 'prepared-packets.stdout.txt'),$a,$b,$false)
    First15sFrames=[CanFrameEvidence]::Compare((Join-Path $work 'original-frames-first15s.stdout.txt'),(Join-Path $work 'prepared-frames-first15s.stdout.txt'),$a,$b,$true)
}
$report | ConvertTo-Json -Depth 10 | Set-Content -LiteralPath (Join-Path $work 'comparison.json') -Encoding utf8
$report | ConvertTo-Json -Depth 10

if ($ValidatorAssembly) {
    # Optional independent verification using the unchanged production implementation.
    Add-Type -LiteralPath (Resolve-Path -LiteralPath $ValidatorAssembly).Path
    $results = foreach ($file in Get-ChildItem -LiteralPath $work -Filter '*_track00.tc.txt') {
        $reader = [IO.File]::OpenText($file.FullName)
        try {
            $grid = [CutAssistantNext.Media.Analysis.FfmsTimecodeValidator]::ValidateOtrCanGridAsync($reader, [Threading.CancellationToken]::None).GetAwaiter().GetResult()
            [pscustomobject]@{ File=$file.Name; Result='Accepted'; Frames=$grid.Item1; IntervalMilliseconds=$grid.Item2.TotalMilliseconds; Error=$null }
        } catch {
            $errorDetail = $_.Exception.GetBaseException()
            if ($errorDetail -isnot [IO.InvalidDataException] -and $errorDetail -isnot [NotSupportedException]) { throw }
            [pscustomobject]@{ File=$file.Name; Result='Rejected'; Frames=$null; IntervalMilliseconds=$null; Error=$errorDetail.Message; Exception=$errorDetail.GetType().FullName }
        } finally { $reader.Dispose() }
    }
    $results | ConvertTo-Json -Depth 4 | Set-Content -LiteralPath (Join-Path $work 'production-validator.json') -Encoding utf8
}
