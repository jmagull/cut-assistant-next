using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Media.Cutting;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed class Mp4BoxCutService : ICutEngine
{
    private readonly Mp4BoxCutWorkflow _workflow;
    private readonly ICutOutputAnalyzer? _outputAnalyzer;
    private readonly Func<CancellationToken, Task>? _checkTools;
    private readonly bool _verifyTargetSnapshot;
    private readonly CutOutputIdentity? _targetSnapshot;
    private const string ImageNotice = "MP4Box kann Schnittgrenzen verschieben. Geprüfte Prüfpositionen stellen fehlende Bilder nicht wieder her.";

    public Mp4BoxCutService(
        IMp4BoxRunner runner, ICutOutputAnalyzer? outputAnalyzer = null, Func<CancellationToken, Task>? checkTools = null,
        bool verifyTargetSnapshot = false, CutOutputIdentity? targetSnapshot = null)
    {
        _outputAnalyzer = outputAnalyzer;
        _checkTools = checkTools;
        _verifyTargetSnapshot = verifyTargetSnapshot;
        _targetSnapshot = targetSnapshot;
        ArgumentNullException.ThrowIfNull(
            runner);

        _workflow =
            new Mp4BoxCutWorkflow(
                runner);
    }

    public Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null,
        CancellationToken cancellationToken = default) => RunWithResultAsync(request, progress, cancellationToken);

    public Task<CutResult> RunWithResultAsync(CutRequest request,
        IProgress<CutProgressUpdate>? progress = null, CancellationToken cancellationToken = default) =>
        RunWithTailRangeAsync(request, null, progress, cancellationToken);

    internal Task<CutResult> RunWithTailRangeAsync(CutRequest request, Mp4BoxSplitRange? tail,
        IProgress<CutProgressUpdate>? progress, CancellationToken cancellationToken) =>
        Task.Run(() => RunCoreAsync(request, tail, progress, cancellationToken), cancellationToken);

    private async Task<CutResult> RunCoreAsync(CutRequest request, Mp4BoxSplitRange? tail,
        IProgress<CutProgressUpdate>? progress, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        cancellationToken.ThrowIfCancellationRequested();
        if (_checkTools is not null) await _checkTools(cancellationToken).ConfigureAwait(false);
        var framesPerSecond = request.FramesPerSecond
            ?? throw new InvalidOperationException("Für den MP4Box-Schnitt ist eine Bildrate erforderlich.");
        var planned = CutResult.Planned(request.OutputFilePath, request.KeepSegments);
        var ranges = CutPlanMp4BoxRangeBuilder.Build(request.KeepSegments, framesPerSecond).ToArray();
        if (tail is not null) ranges[^1] = tail;
        var result = await _workflow.RunWithAnalysisAsync(request.SourceFilePath, request.OutputFilePath, ranges,
            progress, cancellationToken, request.OverwriteExistingOutput, _outputAnalyzer, request.WorkingDirectory,
            _verifyTargetSnapshot, _targetSnapshot).ConfigureAwait(false);
        return result.Timeline is { } timeline
            ? new(request.OutputFilePath, timeline,
                timeline.HasOverlappingPresentationTimes ? CutReviewTimingKind.Located : CutReviewTimingKind.Measured,
                (timeline.HasOverlappingPresentationTimes
                    ? "Prüfstellen aus der fertigen Datei zugeordnet. Einzelne Bildzeiten überlappen sich geringfügig; bitte die Übergänge kontrollieren. "
                    : string.Empty) + ImageNotice)
            : new(request.OutputFilePath, planned.Timeline, CutReviewTimingKind.Estimated,
                (result.AnalysisWarning ?? "Die tatsächlichen Übergänge wurden nicht geprüft. Die Prüfstellen sind nur aus dem Schnittplan berechnet.")
                + " " + ImageNotice);
    }

    public Task RunAsync(
        string sourceFilePath,
        string outputFilePath,
        CutPlan cutPlan,
        double framesPerSecond,
        CancellationToken cancellationToken = default,
        bool overwriteExistingOutput = false)
    {
        return RunAsync(
            sourceFilePath,
            outputFilePath,
            cutPlan,
            framesPerSecond,
            progress: null,
            cancellationToken,
            overwriteExistingOutput);
    }

    public Task RunAsync(
        string sourceFilePath,
        string outputFilePath,
        CutPlan cutPlan,
        double framesPerSecond,
        IProgress<CutProgressUpdate>? progress,
        CancellationToken cancellationToken = default,
        bool overwriteExistingOutput = false)
    {
        ArgumentNullException.ThrowIfNull(
            cutPlan);

        return RunAsync(CutRequestFactory.Create(sourceFilePath, outputFilePath, cutPlan, framesPerSecond,
            overwriteExistingOutput), progress, cancellationToken);
    }
}
