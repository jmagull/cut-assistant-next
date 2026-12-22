using System.Globalization;
using CutAssistantNext.Core.Cutting;

namespace CutAssistantNext.Media.Analysis;

/// <summary>Conservative qualification for a time-based alternative only. Never validates an otr-can grid or changes times.</summary>
public static class FfmsKeyframeFallbackAssessment
{
    public static async Task AssessAsync(TextReader times, TextReader keyframes, long packetCount,
        double fps, TimeSpan duration, IReadOnlyList<KeepSegment> keeps, CancellationToken token = default)
    {
        // A nominal 25/50-fps recording can contain local discontinuities. Do not extrapolate to VFR,
        // severe discontinuities or a missing/partial index. Four frame intervals bound absolute drift;
        // three intervals bound a single forward jump, one interval a backward jump.
        if (!(Math.Abs(fps - 25) <= .01 || Math.Abs(fps - 50) <= .01) || packetCount <= 1 ||
            duration <= TimeSpan.Zero || keeps.Count == 0)
            throw new InvalidDataException("Keine ausreichend eindeutige zeitbasierte Schnittgrundlage.");
        var step = fps < 40 ? 40d : 20d;
        var tolerance = .002;
        if (await times.ReadLineAsync(token).ConfigureAwait(false) != "# timecode format v2" ||
            await keyframes.ReadLineAsync(token).ConfigureAwait(false) != "# keyframe format v1" ||
            await keyframes.ReadLineAsync(token).ConfigureAwait(false) is not { } header ||
            !header.StartsWith("fps ", StringComparison.Ordinal) ||
            !double.TryParse(header[4..], NumberStyles.Float, CultureInfo.InvariantCulture, out var keyFps) ||
            !double.IsFinite(keyFps) || keyFps < 0)
            throw new InvalidDataException("Für MP4Box liegt kein vollständiger lesbarer Bild-/Keyframeindex vor.");
        var positions = new List<long>();
        while (await keyframes.ReadLineAsync(token).ConfigureAwait(false) is { } line)
        {
            if (!long.TryParse(line, NumberStyles.None, CultureInfo.InvariantCulture, out var position) ||
                position >= packetCount || (positions.Count > 0 && position <= positions[^1]))
                throw new InvalidDataException("Der Keyframeindex ist nicht eindeutig.");
            positions.Add(position);
        }
        if (positions.Count == 0) throw new InvalidDataException("Keine Keyframes nachgewiesen.");
        long count = 0;
        var previous = 0d;
        var ambiguous = false;
        var keyTimes = new List<double>(positions.Count);
        while (await times.ReadLineAsync(token).ConfigureAwait(false) is { } line)
        {
            if (line != line.Trim() || !double.TryParse(line, NumberStyles.Float, CultureInfo.InvariantCulture, out var time) ||
                !double.IsFinite(time) || time < 0 || count >= packetCount ||
                Math.Abs(time - count * step) > 4 * step + tolerance)
                throw new InvalidDataException("Bildzeitindex unvollständig, ungültig oder zu weit vom nominellen Zeitraster entfernt.");
            if (count > 0)
            {
                var delta = time - previous;
                if (delta > 3 * step + tolerance || delta < -step - tolerance)
                    throw new InvalidDataException("Zu großer Bildzeitsprung für einen nachvollziehbaren Keyframe-Schnitt.");
                if ((ulong)(time / 1000d * 1_000_000d) <= (ulong)(previous / 1000d * 1_000_000d)) ambiguous = true;
            }
            if (keyTimes.Count < positions.Count && positions[keyTimes.Count] == count)
            {
                if (keyTimes.Count > 0 && time <= keyTimes[^1])
                    throw new InvalidDataException("Keyframe-Zeiten sind nicht eindeutig aufsteigend.");
                keyTimes.Add(time);
            }
            previous = time;
            count++;
        }
        if (!ambiguous || count != packetCount || keyTimes.Count != positions.Count ||
            Math.Abs(duration.TotalMilliseconds - previous) > 4 * step + tolerance)
            throw new InvalidDataException("Bildzeitindex, Paketanzahl oder Laufzeit sind nicht ausreichend vergleichbar.");
        foreach (var keep in keeps)
        {
            // Do not infer frame numbers from ambiguous times. Require a usable keyframe inside
            // each range, and exclude the separately protected near-EOF case.
            var start = keep.Start.TotalMilliseconds;
            var end = keep.End.TotalMilliseconds;
            if (start < 0 || end > duration.TotalMilliseconds + tolerance || end - start < step ||
                start >= duration.TotalMilliseconds - 3000 ||
                !keyTimes.Any(key => key >= start && key < end))
                throw new InvalidDataException("Ein Behaltebereich hat keine ausreichend sichere zeitbasierte Keyframe-Grundlage.");
        }
    }
}
