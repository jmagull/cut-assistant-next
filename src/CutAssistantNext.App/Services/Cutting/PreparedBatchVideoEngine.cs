using System.IO;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Media.Cutting;

namespace CutAssistantNext.App.Services.Cutting;

/// <summary>Lossless, explicitly authorized AVI preparation. The workspace is disposed before a frame-time decision.</summary>
internal sealed class PreparedBatchVideoEngine(ICutEngine engine, CutEngineKind kind,
    Func<string, CancellationToken, Task<MediaAnalysisResult>> analyze,
    Func<string, string, MediaAnalysisResult, IProgress<CutProgressUpdate>?, CancellationToken, Task> prepare,
    Func<CancellationToken, Task> checkTools) : ICutEngine
{
    public async Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null, CancellationToken cancellationToken = default) =>
        _ = await RunWithResultAsync(request, progress, cancellationToken).ConfigureAwait(false);

    public async Task<CutResult> RunWithResultAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        using var source = new FileStream(request.OriginalFilePath, FileMode.Open, FileAccess.Read, FileShare.Read);
        var analysis = await analyze(request.OriginalFilePath, cancellationToken).ConfigureAwait(false);
        if (kind == CutEngineKind.Mp4Box || !ConfiguredCutEngineFactory.RequiresPreparation(kind, analysis) ||
            VideoPreparation.ConvertsMp3(kind, analysis) || !StringComparer.OrdinalIgnoreCase.Equals(request.SourceFilePath, request.OriginalFilePath))
            throw new InvalidOperationException("Die bestätigte verlustfreie Batch-Vorbereitung passt nicht mehr zur Originalaufnahme.");
        await checkTools(cancellationToken).ConfigureAwait(false);
        using var workspace = CutWorkspace.Create(request.OutputFilePath, request.WorkingDirectory, progress);
        var estimate = CutStorageEstimate.OtrCanLight(source.Length);
        if (kind == CutEngineKind.OtrCan)
            estimate = CutStorageEstimate.OtrCan(source.Length, TimeSpan.FromTicks(request.KeepSegments.Sum(s => s.Duration.Ticks)),
                analysis.AudioStreams.Sum(s => (long)(s.SampleRate ?? 48000) * (s.Channels ?? 2) * 8), analysis.Duration);
        CutStoragePreflight.EnsureSufficient(request.OriginalFilePath, workspace.DirectoryPath, request.OutputFilePath,
            estimate with { WorkingBytes = checked(estimate.WorkingBytes + source.Length * 2) }, progress);
        var prepared = Path.Combine(workspace.DirectoryPath, "prepared-source.mp4");
        progress?.Report(new(CutProgressKind.Output, "Ausdrücklich bestätigte verlustfreie Batch-Video-Vorbereitung."));
        await prepare(request.OriginalFilePath, prepared, analysis, progress, cancellationToken).ConfigureAwait(false);
        try { return await engine.RunWithResultAsync(request.WithSourceFilePath(prepared), progress, cancellationToken).ConfigureAwait(false); }
        catch (OtrCanFrameTimeFailureException)
        {
            workspace.Dispose();
            if (Directory.Exists(workspace.DirectoryPath))
                throw new IOException("Die bisherige Arbeitskopie konnte nicht bereinigt werden. Kein MP4Box-Neustart.");
            throw;
        }
    }
}
