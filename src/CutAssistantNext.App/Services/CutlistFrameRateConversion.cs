using System.IO;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.Model;
using CutAssistantNext.Media.Analysis;

namespace CutAssistantNext.App.Services;

internal static class CutlistFrameRateConversion
{
    internal static bool IsMismatch(double? source, double? target) =>
        CutlistEndFragmentDetector.IsKnownFrameRate(source) && CutlistEndFragmentDetector.IsKnownFrameRate(target) &&
        Math.Abs(source.GetValueOrDefault() - target.GetValueOrDefault()) > 0.001;

    internal static bool CanConvert(CutlistDocument document, MediaAnalysisResult? media, CutlistRecordingMatch match)
    {
        var source = document.General.FramesPerSecond;
        var target = media?.VideoStreams.FirstOrDefault()?.FramesPerSecond;
        return document.Cuts.Count > 0 && CutlistRecordingIdentity.IsAlternative(match) &&
            (IsRate(source, 25) && IsRate(target, 50) || IsRate(source, 50) && IsRate(target, 25));
    }

    private static bool IsRate(double? actual, int expected) =>
        actual is { } rate && Math.Abs(rate - expected) <= 0.001;

    internal static async Task<CutlistDocument> ConvertAsync(CutlistDocument document, string path,
        MediaAnalysisResult media, TimeSpan videoEnd, IFrameAnalysisRunner runner, CancellationToken token)
    {
        var video = media.VideoStreams[0];
        var halfFrame = TimeSpan.FromSeconds(0.5 / video.FramesPerSecond!.Value) + TimeSpan.FromTicks(1);
        var origin = media.StartTimeSeconds is { } start && double.IsFinite(start)
            ? TimeSpan.FromSeconds(start)
            : throw new InvalidDataException("Der zeitliche Ursprung der Zielaufnahme konnte nicht bestimmt werden.");

        var boundaries = new Dictionary<TimeSpan, TimeSpan>();
        var mapped = new List<CutlistKeepSegment>(document.Cuts.Count);
        foreach (var cut in document.Cuts)
        {
            var first = await ResolveAsync(cut.Start);
            var end = await ResolveAsync(cut.End);
            if (first >= end)
                throw new InvalidDataException("Ein Behaltebereich würde beim Abbilden auf das Zielbildraster leer.");
            mapped.Add(new CutlistKeepSegment(first, end - first));
        }
        // Keep the source metadata for provenance. A later save uses the loaded media metadata.
        return new CutlistDocument(document.General, mapped, document.Info);

        async Task<TimeSpan> ResolveAsync(TimeSpan boundary)
        {
            token.ThrowIfCancellationRequested();
            if (boundary == TimeSpan.Zero) return boundary;
            if (boundary > videoEnd + halfFrame)
                throw new InvalidDataException($"Die Schnittgrenze {boundary:c} liegt hinter dem Ende der Zielaufnahme ({videoEnd:c}).");
            if (boundaries.TryGetValue(boundary, out var cached)) return cached;

            var seek = boundary + origin;
            var radius = TimeSpan.FromSeconds(1);
            var probeStart = seek >= TimeSpan.Zero && seek < radius ? TimeSpan.Zero : seek - radius;
            var window = await runner.RunAsync(path, video.Index, probeStart, seek + radius, token);
            var result = FindBoundary(window, video.Index, boundary, videoEnd, halfFrame);
            boundaries.Add(boundary, result);
            return result;
        }
    }

    private static TimeSpan FindBoundary(VideoFrameWindow window, int streamIndex, TimeSpan boundary,
        TimeSpan videoEnd, TimeSpan tolerance)
    {
        if (window.StreamIndex != streamIndex || window.ContainerStartTimeSeconds is not { } origin)
            throw new InvalidDataException("Die Bildzeitstempel konnten der Zielaufnahme nicht zugeordnet werden.");

        TimeSpan? before = null;
        TimeSpan? after = null;
        foreach (var frame in window.Frames)
        {
            if (frame.Pts is not { } pts) continue;
            var time = TimeSpan.FromTicks((long)decimal.Round((window.TimeBase.ToSeconds(pts) - origin) * TimeSpan.TicksPerSecond));
            Consider(time);
            // The exclusive video end is a valid boundary if the final frame's duration confirms it.
            if (ReferenceEquals(frame, window.Frames[^1]) && frame.Duration is > 0)
            {
                var end = time + TimeSpan.FromTicks((long)decimal.Round(window.TimeBase.ToSeconds(frame.Duration.Value) * TimeSpan.TicksPerSecond));
                if ((end - videoEnd).Duration() <= TimeSpan.FromMilliseconds(1) && boundary <= end + tolerance)
                {
                    Consider(end);
                    if (boundary > end && boundary - end <= tolerance) return end;
                }
            }
        }

        if (before is { } left && after is { } right)
        {
            var nearest = boundary - left <= right - boundary ? left : right;
            if ((nearest - boundary).Duration() <= tolerance) return nearest;
        }
        throw new InvalidDataException($"Für die Schnittgrenze {boundary:c} konnte keine nahe Bildgrenze in der Zielaufnahme nachgewiesen werden.");

        void Consider(TimeSpan time)
        {
            if (time < TimeSpan.Zero) return;
            if (time <= boundary && (before is null || time > before)) before = time;
            if (time >= boundary && (after is null || time < after)) after = time;
        }
    }
}
