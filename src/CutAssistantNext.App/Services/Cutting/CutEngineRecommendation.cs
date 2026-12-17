using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.Editing;

namespace CutAssistantNext.App.Services.Cutting;

internal static class CutEngineRecommendation
{
    internal static string Evaluate(MediaAnalysisResult media, CutPlan plan, VideoKeyframeIndex? keyframes,
        bool mp4BoxAvailable, bool otrCanAvailable, bool otrCanLightAvailable)
    {
        const string unclear = "Keine eindeutige Motor-Empfehlung möglich.";
        if (!VideoPreparation.IsMp4(media) || media.VideoStreams is not [{ CodecName: "h264", Index: 0, FramesPerSecond: > 0 }] ||
            media.AudioStreams.Any(audio => audio.CodecName is not ("aac" or "ac3" or "eac3")) || keyframes is null)
            return unclear;

        var ranges = CutlistKeepSegmentBuilder.Build(plan);
        if (ranges.Count == 0) return unclear;
        var allOnKeyframes = ranges.All(range =>
            keyframes.Contains(range.Start) &&
            (range.End == plan.MediaDuration || keyframes.Contains(range.End)));
        var hasEac3 = media.AudioStreams.Any(track => track.CodecName == "eac3");
        var audio = hasEac3
            ? media.AudioStreams.Count == 1
                ? $"{Environment.NewLine}Eine E-AC-3-Tonspur erkannt."
                : $"{Environment.NewLine}{media.AudioStreams.Count} Tonspuren erkannt, darunter E-AC-3."
            : media.AudioStreams.Count > 1
                ? $"{Environment.NewLine}{media.AudioStreams.Count} AAC-/AC-3-Tonspuren erkannt."
                : "";
        if (allOnKeyframes && mp4BoxAvailable)
            return "Empfehlung: MP4Box – schnell, keyframeorientiert. Schnittgrenzen liegen auf Keyframes." + audio;
        if (!allOnKeyframes && (otrCanAvailable || otrCanLightAvailable))
        {
            var alternatives = new List<string>(2);
            if (otrCanLightAvailable) alternatives.Add("otr-can Light – framegenau, Ton kopieren");
            if (otrCanAvailable) alternatives.Add("otr-can – framegenau, Ton neu kodieren");
            var eac3Notice = hasEac3 && otrCanAvailable
                ? $"{Environment.NewLine}Bei otr-can kann E-AC-3 je nach Schnittgrenze eine Entscheidung zur Tonverarbeitung erfordern."
                : "";
            return (alternatives.Count == 2 ? "Framegenaue Alternativen" : "Framegenaue Empfehlung") +
                Environment.NewLine + string.Join(Environment.NewLine, alternatives) + audio + eac3Notice;
        }
        return unclear;
    }
}
