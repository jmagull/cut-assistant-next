using System.IO;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Media.Analysis;

if (args.Length != 7 || Directory.Exists(args[0]))
    throw new ArgumentException("Eac3Batch: <neuer Ausgabeordner> <otr_can.exe> <ffmsindex.exe> <ffmpeg.exe> <ffprobe.exe> <Film 1> <Film 2>");

var root = Directory.CreateDirectory(args[0]).FullName;
var tools = new OtrCanToolPaths(args[1], args[2], args[3], args[4]);
var first = Job("film1", args[5], 2.56);
var rejected = Job("abgelehnt", args[6], 2.52);
var last = Job("film2", args[6], 2.56);
var originals = await Task.WhenAll(args[5..].Select(path => CutOutputIdentityVerifier.ReadAsync(path)));
var queue = new SerialBatchCutQueue((_, _) => new OtrCanMp4BoxFallbackCutService(new OtrCanCutService(tools),
    (_, _) => throw new InvalidOperationException("The batch must not start MP4Box without explicit confirmation."),
    (offer, _) =>
    {
        var decision = BatchCutDecision.FromAudioOffer(offer);
        return Task.FromException<AudioRecoveryChoice>(decision is null
            ? offer.Failure : new BatchCutDecisionException(decision, offer.Failure));
    }, new RefuseAacRepair(), _ => Task.FromResult<(bool, string?)>((true, null))));
var results = await queue.RunAsync([first, rejected, last]);
foreach (var outcome in results)
{
    var path = outcome.Job.Request.OutputFilePath;
    Console.WriteLine($"{Path.GetFileName(path)}: {outcome.Status}");
    await File.WriteAllLinesAsync(path + ".log", outcome.Protocol.Select(line => line.Message));
}

if (results[0].Status != BatchCutStatus.Succeeded || results[1].Status != BatchCutStatus.DecisionRequired ||
    results[1].Decision?.CanAuthorizeEac3Reencode != true ||
    results[2].Status != BatchCutStatus.Succeeded || File.Exists(rejected.Request.OutputFilePath) ||
    !File.Exists(first.Request.OutputFilePath) || !File.Exists(last.Request.OutputFilePath) ||
    Directory.EnumerateDirectories(root).Any())
    throw new InvalidOperationException("Unexpected batch status, publication or cleanup.");

var confirmed = rejected with { Request = rejected.Request.WithEac3ReencodeConsent() };
var retry = (await queue.RunAsync([confirmed])).Single();
await File.WriteAllLinesAsync(confirmed.Request.OutputFilePath + ".confirmed.log", retry.Protocol.Select(line => line.Message));
if (retry.Status != BatchCutStatus.Succeeded || !File.Exists(confirmed.Request.OutputFilePath) ||
    Directory.EnumerateDirectories(root).Any())
    throw new InvalidOperationException("Native authorized retry failed: " + retry.Error);
Console.WriteLine($"Consent retry: {retry.Status}");

await CutOutputIdentityVerifier.ValidateAsync(args[5], originals[0], true);
await CutOutputIdentityVerifier.ValidateAsync(args[6], originals[1], true);
Console.WriteLine("Originale SHA-256-geprüft; drei geprüfte Ausgaben, eine bestätigte E-AC-3-Neukodierung, TEMP bereinigt.");

BatchCutJob Job(string name, string source, double firstEnd) => new(CutEngineKind.OtrCan,
    new CutRequest(source, Path.Combine(root, name + ".mp4"),
        [new(TimeSpan.FromSeconds(.96), TimeSpan.FromSeconds(firstEnd - .96)),
         new(TimeSpan.FromSeconds(60.8), TimeSpan.FromSeconds(1.6))],
        25, workingDirectory: root));

sealed class RefuseAacRepair : IAacGapRepair
{
    public Task<AacGapRepairOffer> AssessAsync(CutRequest request, OtrCanAudioFailureException failure,
        IProgress<CutProgressUpdate>? progress, CancellationToken token) =>
        throw new InvalidOperationException("E-AC-3 must not activate AAC repair.");
}
