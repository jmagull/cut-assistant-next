using System.IO;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Media.Analysis;
using CutAssistantNext.Media.Cutting;

if (args.Length != 7)
{
    Console.Error.WriteLine("BatchCan: <Ausgabeordner> <synthetische MP4> <MP4Box> <otr-can> <ffmsindex> <ffmpeg> <ffprobe>");
    return 2;
}

// Use the two-AAC fixture from Build62StorageChecks. Its keep ranges are already prepared.
var root = Directory.CreateDirectory(Path.Combine(Path.GetFullPath(args[0]), $"batch-{Guid.NewGuid():N}")).FullName;
var input = Path.GetFullPath(args[1]);
var original = await CutOutputIdentityVerifier.ReadAsync(input);
var keeps = new[]
{
    new KeepSegment(TimeSpan.Zero, TimeSpan.FromSeconds(2)),
    new KeepSegment(TimeSpan.FromSeconds(4), TimeSpan.FromSeconds(2)),
};
var ffprobe = Path.GetFullPath(args[6]);
var mp4Box = Path.GetFullPath(args[2]);
var nativeTools = new OtrCanToolPaths(Path.GetFullPath(args[3]), Path.GetFullPath(args[4]),
    Path.GetFullPath(args[5]), ffprobe);
var queue = new SerialBatchCutQueue((job, progress) => job.Engine switch
{
    CutEngineKind.Mp4Box => new Mp4BoxCutService(new Mp4BoxRunner(mp4Box, progress: progress),
        new FfprobeCutOutputAnalyzer(ffprobe)),
    CutEngineKind.OtrCan => new OtrCanCutService(nativeTools),
    _ => throw new ArgumentOutOfRangeException(nameof(job)),
});

using var cancellation = new CancellationTokenSource();
Console.CancelKeyPress += (_, e) =>
{
    e.Cancel = true;
    cancellation.Cancel();
};

Console.WriteLine($"Ausgabe und Protokolle: {root}");
var normal = await RunAsync("beide-erfolgreich",
    (CutEngineKind.Mp4Box, input), (CutEngineKind.OtrCan, input));
if (cancellation.IsCancellationRequested) return 130;
Ensure(normal.All(outcome => outcome.Status == BatchCutStatus.Succeeded), "Zwei reguläre Schnitte erwartet.");

var afterError = await RunAsync("weiter-nach-Fehler",
    (CutEngineKind.Mp4Box, Path.Combine(root, "fehlt.mp4")), (CutEngineKind.OtrCan, input));
if (cancellation.IsCancellationRequested) return 130;
Ensure(afterError[0].Status == BatchCutStatus.Failed && afterError[1].Status == BatchCutStatus.Succeeded,
    "Erster Auftrag muss fehlschlagen und der zweite erfolgreich sein.");
Ensure(!File.Exists(afterError[0].Job.Request.OutputFilePath), "Fehlgeschlagener Auftrag hat eine Zieldatei hinterlassen.");

await CutOutputIdentityVerifier.ValidateAsync(input, original, true);
Ensure(!Directory.EnumerateDirectories(root, ".can-work-*", SearchOption.AllDirectories).Any(),
    "Temporäre Auftragsordner wurden nicht bereinigt.");
Console.WriteLine("Batch-Prototyp bestanden. Drei geprüfte Ausgaben, ein erwarteter Fehler. Quelle unverändert.");
return 0;

async Task<IReadOnlyList<BatchCutOutcome>> RunAsync(string scenario, params (CutEngineKind Engine, string Source)[] inputs)
{
    var folder = Directory.CreateDirectory(Path.Combine(root, scenario)).FullName;
    var work = Directory.CreateDirectory(Path.Combine(folder, "temp")).FullName;
    var jobs = inputs.Select((spec, i) => new BatchCutJob(spec.Engine,
        new CutRequest(spec.Source, Path.Combine(folder, $"{i + 1}-{spec.Engine}.mp4"),
            keeps, framesPerSecond: 25, workingDirectory: work))).ToArray();
    Console.WriteLine(scenario);
    var outcomes = await queue.RunAsync(jobs, new StatusOutput(), cancellation.Token);
    foreach (var outcome in outcomes)
    {
        await File.WriteAllLinesAsync(outcome.Job.Request.OutputFilePath + ".log",
            outcome.Protocol.Select(update => update.Message).Append(outcome.Error?.ToString() ?? outcome.Status.ToString()));
        if (outcome.Result is not { } result || cancellation.IsCancellationRequested) continue;
        var analysis = await new FfprobeRunner(ffprobe).RunAsync(result.OutputFilePath);
        Ensure(analysis.AudioStreams.Count == 2 && analysis.AudioStreams.All(a => a.CodecName == "aac"),
            "Zwei AAC-Spuren erwartet.");
        Ensure(analysis.Duration is { } duration && Math.Abs(duration.TotalSeconds - 4) < .2,
            "Ungeplante Ausgabedauer.");
        if (result.Timeline.Identity is { } identity)
            await CutOutputIdentityVerifier.ValidateAsync(result.OutputFilePath, identity, true);
    }

    return outcomes;
}

static void Ensure(bool condition, string message)
{
    if (!condition) throw new InvalidOperationException(message);
}

sealed class StatusOutput : IProgress<BatchCutUpdate>
{
    public void Report(BatchCutUpdate update)
    {
        if (update.Progress is null) Console.WriteLine($"Auftrag {update.JobNumber}: {update.Status}");
    }
}
