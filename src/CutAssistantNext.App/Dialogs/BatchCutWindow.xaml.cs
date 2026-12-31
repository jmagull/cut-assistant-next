using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Cutting;
using Microsoft.Win32;

namespace CutAssistantNext.App.Dialogs;

public partial class BatchCutWindow : GeometryWindow
{
    private readonly List<BatchCutRow> _rows = [];
    private readonly ObservableCollection<BatchCutRow>[] _columns = [[], [], [], [], []];
    private readonly Func<bool> _canStart;
    private readonly Func<CutReviewContext, int, Task>? _review;
    private readonly Func<BatchCutlistUpload, Task<CutlistUploadResult>>? _upload;
    private readonly Func<string, bool> _wasUploaded;
    private readonly HashSet<string> _uploadedInThisWindow = [];
    private readonly HashSet<string> _uploadedRecordingsInThisWindow = [];
    private readonly HashSet<string> _resolvedRatings = [];
    private readonly HashSet<string> _ratedInThisWindow = [];
    private readonly Func<UsedCutlistRatingContext, Task<bool>>? _rate;
    private readonly Func<UsedCutlistRatingContext, Task<bool>>? _ratingAvailable;
    private readonly Func<Func<BatchCutJob, IProgress<CutProgressUpdate>, ICutEngine>>? _captureEngines;
    private readonly Func<BatchCutJob, Task<bool>>? _revise;
    private readonly Func<BatchCutRow, Window, CutlistFeedbackBanner, bool>? _editCutlist;
    private bool _editingCutlist;
    private readonly Func<bool>? _endRevision;
    private readonly Action<Guid, UsedCutlistRatingContext?>? _completeRevision;
    private bool _openingRevision;
    private BatchAudioDecisionDialog? _audioDecisionWindow;
    private BatchCutRow? _audioDecisionRow;
    private bool _changingAudioDecision;
    private readonly HashSet<Guid> _automaticallyShownAudioDecisions = [];
    private ListBox[] _boxes = [];
    private BatchCutRow? _selected;
    private bool _changingSelection;
    private bool _reviewInProgress;
    private bool _approvalInProgress;
    private Task _activeApproval = Task.CompletedTask;
    private bool _uploadInProgress;
    private Task _activeUpload = Task.CompletedTask;
    private Task _activeRating = Task.CompletedTask;
    private bool _ratingInProgress;
    private CancellationTokenSource? _cancellation;
    private Task _run = Task.CompletedTask;
    private bool _closingFromOwner;
    private string? _runError;
    private (int Number, int Total, BatchCutRow Row)? _activeJob;
    private BatchRunStatus? _publishedStatus;
    private readonly Dictionary<string, Run> _counterRuns = [];
    private BatchCutRow? _protocolRow;
    private string? _uploadSummary;
    private bool _uploadSummaryError;

    internal event Action<BatchRunStatus?>? RunningStatusChanged;
    internal event Action? SelectionOverviewChanged;
    internal event Action<BatchCompletionNotice?>? CompletionChanged;
    internal event Action? CancelRequested;
    internal BatchCompletionNotice? CompletionNotice { get; private set; }

    internal BatchCutWindow(Func<bool> canStart, Func<CutReviewContext, int, Task>? review = null,
        Func<BatchCutlistUpload, Task<CutlistUploadResult>>? upload = null, Func<string, bool>? wasUploaded = null,
        Func<UsedCutlistRatingContext, Task<bool>>? rate = null,
        Func<Func<BatchCutJob, IProgress<CutProgressUpdate>, ICutEngine>>? captureEngines = null,
        WindowSettingsStore? geometryStore = null, Func<BatchCutJob, Task<bool>>? revise = null,
        Func<bool>? endRevision = null, Action<Guid, UsedCutlistRatingContext?>? completeRevision = null,
        Func<UsedCutlistRatingContext, Task<bool>>? ratingAvailable = null,
        Func<BatchCutRow, Window, CutlistFeedbackBanner, bool>? editCutlist = null)
    {
        _canStart = canStart;
        CustomGeometryStore = geometryStore;
        _review = review;
        _upload = upload;
        _wasUploaded = wasUploaded ?? (_ => false);
        _rate = rate;
        _ratingAvailable = ratingAvailable;
        _captureEngines = captureEngines;
        _revise = revise;
        _editCutlist = editCutlist;
        _endRevision = endRevision;
        _completeRevision = completeRevision;
        InitializeComponent();
        _boxes = [CutJobs, ReviewJobs, DecisionJobs, FailedJobs, CompletedJobs];
        for (var index = 0; index < _boxes.Length; index++)
            _boxes[index].ItemsSource = _columns[index];
        Activated += async (_, _) =>
        {
            TryShowNextAudioDecision();
            await RefreshRatingAvailabilityAsync();
        };
        Refresh();
    }

    internal bool IsRunning => _cancellation is not null;
    internal bool IsUploadInProgress => _uploadInProgress;
    internal bool HasOpenJobs => _uploadInProgress || _ratingInProgress || _openingRevision || _approvalInProgress ||
        _rows.Any(row => !row.IsApproved);

    internal void Enqueue(BatchCutJob job, Func<IProgress<CutProgressUpdate>, ICutEngine>? createEngine = null,
        BatchCutDecision? initialDecision = null, Guid? revisionOf = null) =>
        EnqueueCore(job, createEngine, initialDecision, revisionOf, autoStart: false);

    internal Task EnqueueAutoAsync(BatchCutJob job, Func<IProgress<CutProgressUpdate>, ICutEngine>? createEngine = null,
        BatchCutDecision? initialDecision = null)
    {
        if (!job.IsAutoBatch) throw new ArgumentException("Kein ausführbarer Auto-Batch-Auftrag.");
        EnqueueCore(job, createEngine, initialDecision, null, autoStart: true);
        if (!IsRunning) return StartWaitingAsync(autoOnly: true);
        return _run;
    }

    internal BatchSelectionOverview GetSelectionOverview() => new(_publishedStatus, _rows.Select(row =>
        new BatchSelectionJob(row.Job.Request.OriginalFilePath, row.OutputName, row.EngineName,
            row.StatusText, row.StatusTone, row.State == BatchCutStatus.NotStarted,
            row.State == BatchCutStatus.Running)).ToArray());

    internal bool HasSourceJob(string source) => _columns.SelectMany(column => column)
        .Any(row => StringComparer.OrdinalIgnoreCase.Equals(row.Job.Request.OriginalFilePath, source));
    private void EnqueueCore(BatchCutJob job, Func<IProgress<CutProgressUpdate>, ICutEngine>? createEngine,
        BatchCutDecision? initialDecision, Guid? revisionOf, bool autoStart)
    {
        if (_closingFromOwner || (IsRunning && revisionOf is null && !autoStart))
            throw new InvalidOperationException("Bitte warte, bis der laufende Batch beendet ist.");
        if (createEngine is null && _captureEngines is null)
            throw new InvalidOperationException("Keine Schnittmotor-Konfiguration verfügbar.");
        if (_rows.Any(row => row.State is BatchCutStatus.NotStarted or BatchCutStatus.Running &&
            StringComparer.OrdinalIgnoreCase.Equals(row.Job.Request.OutputFilePath, job.Request.OutputFilePath)))
        {
            if (!autoStart) throw new IOException("Ein wartender Auftrag nutzt bereits diese Ausgabedatei. Bitte wähle einen anderen Namen.");
            initialDecision = BatchCutDecision.OutputExists(job.Request.OutputFilePath);
        }

        var previous = revisionOf is { } id
            ? _rows.SingleOrDefault(row => row.Job.Id == id && row.UnderRevision) ??
                throw new InvalidOperationException("Der bisherige Auftrag ist nicht mehr in Überarbeitung.")
            : null;
        var row = new BatchCutRow(job, createEngine, revisionParent: previous)
        {
            AutoStartPending = autoStart && initialDecision is null && _cancellation?.IsCancellationRequested != true
        };
        if (initialDecision is not null)
            row.Apply(new(0, BatchCutStatus.DecisionRequired, Outcome:
                new(job, BatchCutStatus.DecisionRequired, null, null, [], initialDecision)));
        AddRow(row);
        if (previous is not null) RemoveRow(previous);
    }

    private void AddRow(BatchCutRow row)
    {
        _rows.Add(row);
        var column = Column(row);
        _columns[column].Add(row);
        // A newly completed or restored film must not enter an approval selection automatically.
        if (column is not (1 or 4) && !row.Job.IsAutoBatch)
        {
            _boxes[column].SelectedItem = row;
            _boxes[column].ScrollIntoView(row);
        }
        Refresh();
    }

    internal Task StartWaitingAsync() => StartWaitingAsync(autoOnly: false);

    private Task StartWaitingAsync(bool autoOnly)
    {
        if (_closingFromOwner || IsRunning) return _run;
        var pending = _rows.Where(row => row.State == BatchCutStatus.NotStarted &&
            (!autoOnly || row.AutoStartPending)).ToArray();
        if (pending.Length == 0)
        {
            if (autoOnly) SetCompletionNotice(CreateCompletionNotice());
            return Task.CompletedTask;
        }
        if (!_canStart())
        {
            ShowQueueError("Bitte beende zuerst den anderen Schnitt in CAN.");
            if (autoOnly)
            {
                _runError = "Auto-Batch konnte wegen eines anderen Schnitts nicht starten. Bitte anschließend Batch starten.";
                SetCompletionNotice(CreateCompletionNotice());
            }
            return Task.CompletedTask;
        }

        _cancellation = new CancellationTokenSource();
        SetCompletionNotice(null);
        _runError = null;
        _activeJob = (1, pending.Length, pending[0]);
        RefreshRunBanner();
        Refresh();
        _run = RunAsync(pending, _cancellation);
        return _run;
    }

    private async Task RunAsync(BatchCutRow[] pending, CancellationTokenSource cancellation)
    {
        var updates = new BatchProgress();
        var processed = 0;
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(160) };
        timer.Tick += (_, _) => ApplyUpdates();
        timer.Start();
        try
        {

            while (pending.Length > 0 && !cancellation.IsCancellationRequested)
            {
                var current = pending;
                foreach (var row in current) row.AutoStartPending = false;
                _activeJob = (processed + 1, processed + current.Length, current[0]);
                RefreshRunBanner();
                var rowsByJob = current.ToDictionary(row => row.Job);
                var engines = current.Any(row => row.CreateEngine is null) ? _captureEngines?.Invoke() : null;
                var queue = new SerialBatchCutQueue((job, progress) => rowsByJob[job].CreateEngine is { } create
                    ? create(progress)
                    : engines!(job, progress));
                await Task.Run(() => queue.RunAsync(current.Select(row => row.Job), updates, cancellation.Token));
                ApplyUpdates();
                processed += current.Length;
                // Stay in the same run (and keep the main-window banner static)
                // while newly supplied auto jobs are available. Manual waiting
                // jobs are only started by the manual Start command.
                pending = _rows.Where(row => row.State == BatchCutStatus.NotStarted && row.AutoStartPending).ToArray();
            }
        }
        catch (Exception error)
        {
            _runError = "Batch angehalten: " + error.Message;
        }
        finally
        {
            timer.Stop();
            _cancellation = null;
            _activeJob = null;
            cancellation.Dispose();
            RefreshRunBanner();
            SetCompletionNotice(CreateCompletionNotice());
            Refresh();
        }

        void ApplyUpdates()
        {
            var stateChanged = false;
            var protocolChanged = false;
            while (updates.Messages.TryDequeue(out var update))
            {
                var row = pending[update.JobNumber - 1];
                var before = Column(row);
                var previousState = row.State;
                row.Apply(update);
                if (update.Status == BatchCutStatus.Running)
                    _activeJob = (processed + update.JobNumber, processed + pending.Length, row);
                var after = Column(row);
                stateChanged |= row.State != previousState;
                protocolChanged |= ReferenceEquals(_selected, row);
                if (after == before) continue;
                var wasSelected = ReferenceEquals(_selected, row);
                // Moving an unrelated job must not clear a selection in another column.
                _changingSelection = true;
                try
                {
                    _columns[before].Remove(row);
                    _columns[after].Add(row);
                    if (wasSelected)
                    {
                        _selected = null;
                        if (after != 1)
                        {
                            _boxes[after].SelectedItem = row;
                            _selected = row;
                        }
                    }
                }
                finally { _changingSelection = false; }
                stateChanged = true;
            }
            RefreshRunBanner();
            if (stateChanged) Refresh();
            else if (protocolChanged) RefreshProtocol();
            TryShowNextAudioDecision();
        }
    }

    internal void CancelRun()
    {
        if (_cancellation is not { IsCancellationRequested: false } cancellation) return;
        // Explicit cancel must not silently restart waiting jobs.
        foreach (var row in _rows) row.AutoStartPending = false;
        CancelRequested?.Invoke();
        cancellation.Cancel();
        RefreshRunBanner();
        Refresh();
    }

    private void RefreshRunBanner()
    {
        BatchRunStatus? status = null;
        if (_activeJob is { } active)
        {
            var cancelling = _cancellation is { IsCancellationRequested: true };
            var phase = cancelling ? "Schnitt wird abgebrochen und Arbeitsdateien werden bereinigt …"
                : active.Row.CurrentPhase ?? "Auftrag wird vorbereitet …";
            var label = $"Auftrag {active.Number} von {active.Total} · {active.Row.OutputName} · {active.Row.EngineName}";
            status = new BatchRunStatus($"{label}\n{phase}", cancelling ? null : active.Row.CurrentPercentage);
        }
        if (status == _publishedStatus) return;
        _publishedStatus = status;
        RunBanner.UpdateStatus(status);
        RunningStatusChanged?.Invoke(status);
    }

    internal void DismissCompletionNotice() => SetCompletionNotice(null);

    private BatchCompletionNotice CreateCompletionNotice() => new(
        _rows.Count(row => row.State == BatchCutStatus.Succeeded && !row.IsApproved && !row.UnderRevision),
        _rows.Count(row => row.State == BatchCutStatus.DecisionRequired),
        _rows.Count(row => row.State == BatchCutStatus.Failed),
        _rows.Count(row => row.State == BatchCutStatus.Cancelled),
        _rows.Count(row => row.State == BatchCutStatus.NotStarted),
        _runError);

    private void SetCompletionNotice(BatchCompletionNotice? notice)
    {
        if (notice == CompletionNotice) return;
        CompletionNotice = notice;
        CompletionChanged?.Invoke(notice);
    }

    internal async Task CloseFromOwnerAsync()
    {
        _closingFromOwner = true;
        _audioDecisionWindow?.Close();
        CancelRun();
        await _run;
        await Task.WhenAll(_activeUpload, _activeRating, _activeApproval);
        Close();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (_closingFromOwner) return;
        e.Cancel = true;
        var wasInForeground = IsInForeground();
        Dispatcher.BeginInvoke(new Action(() => HideAfterDismissal(wasInForeground)));
    }

    private void HideAfterDismissal(bool wasInForeground)
    {
        if (_closingFromOwner || !IsVisible) return;
        // Hiding the active window lets Windows choose the next foreground window.
        // Hand off while this window still has the foreground after the user's close request.
        if (wasInForeground && Owner is { IsVisible: true, IsEnabled: true, WindowState: not WindowState.Minimized } owner &&
            IsInForeground())
            owner.Activate();
        if (!_closingFromOwner && IsVisible)
        {
            _audioDecisionWindow?.Close();
            Hide();
            CommitGeometry();
        }
    }

    private bool IsInForeground()
    {
        if (!IsActive) return false;
        var handle = new WindowInteropHelper(this).Handle;
        return handle != 0 && handle == GetForegroundWindow();
    }

    [DllImport("user32.dll")]
    private static extern nint GetForegroundWindow();

    private void StartQueueButton_Click(object sender, RoutedEventArgs e) => _ = StartWaitingAsync();
    private void CancelQueueButton_Click(object sender, RoutedEventArgs e) => CancelRun();
    private void CloseButton_Click(object sender, RoutedEventArgs e) => HideAfterDismissal(IsInForeground());
    private void Jobs_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_changingSelection || _boxes.Length == 0 || sender is not ListBox box) return;
        _changingSelection = true;
        try
        {
            // All existing single-row commands remain unambiguous during multi-selection.
            _selected = box.SelectedItems.Count > 1
                ? null : box.SelectedItem as BatchCutRow;
            foreach (var other in _boxes)
                if (other != box) other.SelectedItem = null;
        }
        finally { _changingSelection = false; }
        Refresh();
    }

    private void RemoveButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is not { } row || !CanRemoveRow(row)) return;
        if (row.IsApproved)
        {
            // End optional follow-up work without deleting files or losing the session count.
            _columns[4].Remove(row);
            Refresh();
        }
        else RemoveRow(row);
    }

    private bool CanRemoveRow(BatchCutRow? row) => !_closingFromOwner && !IsRunning &&
        !_uploadInProgress && !_ratingInProgress && !_reviewInProgress && !_approvalInProgress &&
        !_openingRevision && row is not null && _rows.Contains(row) &&
        (row is { IsApproved: true, UnderRevision: false, State: BatchCutStatus.Succeeded }
            ? _columns[4].Contains(row)
            : row.State != BatchCutStatus.Succeeded && row.RevisionParent is null);

    internal int RemoveCompleted()
    {
        var completed = _columns[4].Where(CanRemoveRow).ToArray();
        if (completed.Length == 0) return 0;
        _changingSelection = true;
        try
        {
            foreach (var row in completed) _columns[4].Remove(row);
            if (_selected is { } selected && completed.Contains(selected)) _selected = null;
        }
        finally { _changingSelection = false; }
        // Keep the session history and counters, just as with individual removal.
        Refresh();
        return completed.Length;
    }

    private void RemoveCompleted_Click(object sender, RoutedEventArgs e) => RemoveCompleted();

    private bool CanReturnToPrevious(BatchCutRow? row) => !_closingFromOwner && row is
        { RevisionParent: not null, State: BatchCutStatus.Failed or BatchCutStatus.Cancelled or
            BatchCutStatus.DecisionRequired or BatchCutStatus.NotStarted } && _rows.Contains(row) &&
        (!IsRunning || row.State != BatchCutStatus.NotStarted);

    internal bool ReturnToPrevious(BatchCutRow row, Func<bool> confirm)
    {
        if (!CanReturnToPrevious(row) || !confirm() || !CanReturnToPrevious(row)) return false;
        var previous = row.RevisionParent!;
        if (previous.Result is not { } result || !File.Exists(result.OutputFilePath))
        {
            ShowQueueError("Die bisherige Ausgabe ist nicht erreichbar.\n" + previous.Job.Request.OutputFilePath);
            return false;
        }
        previous.RevisionNotes.Add("Beendeter Korrekturauftrag:" + Environment.NewLine +
            row.DescribeProtocol(includeRevisionParent: false));
        previous.SetRevision(false);
        RemoveRow(row);
        AddRow(previous);
        return true;
    }

    private void ReturnToPrevious_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is { } row) ReturnToPrevious(row, () => MessageBox.Show(this,
            "Korrekturauftrag beenden und den bisherigen Film wieder zur Prüfung stellen?",
            "Zurück zur bisherigen Ausgabe", MessageBoxButton.YesNo, MessageBoxImage.Question,
            MessageBoxResult.No) == MessageBoxResult.Yes);
    }

    private void RemoveRow(BatchCutRow row)
    {
        if (ReferenceEquals(_audioDecisionRow, row)) _audioDecisionWindow?.Close();
        _rows.Remove(row);
        _columns[Column(row)].Remove(row);
        Refresh();
    }

    private static int Column(BatchCutRow row) => row.IsApproved ? 4 : row.State switch
    {
        BatchCutStatus.Succeeded => 1,
        BatchCutStatus.DecisionRequired => 2,
        BatchCutStatus.Failed or BatchCutStatus.Cancelled => 3,
        _ => 0,
    };

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        try { Clipboard.SetText(ProtocolBox.Text); }
        catch (ExternalException) { ShowQueueError("Die Zwischenablage ist belegt. Bitte erneut kopieren."); }
    }

    private async void ReviewButton_Click(object sender, RoutedEventArgs e)
    {
        if (_reviewInProgress || _approvalInProgress || _review is null || _selected is not { Result: { } result } row) return;
        _reviewInProgress = true;
        Refresh();
        string? reviewError = null;
        try
        {
            await Task.Run(() => { using var stream = File.OpenRead(result.OutputFilePath); });
            if (!_closingFromOwner && _rows.Contains(row) && ReferenceEquals(row.Result, result))
                await _review(CreateRowReviewContext(row, result), 0);
        }
        catch (Exception error) { reviewError = FormatOutputError("Schnittprüfung nicht möglich", result.OutputFilePath, error); }
        finally
        {
            _reviewInProgress = false;
            if (!_closingFromOwner)
            {
                Refresh();
                if (reviewError is not null) ShowQueueError(reviewError);
            }
        }
    }

    private bool CanApproveRow(BatchCutRow row, CutResult result) =>
        !_closingFromOwner && !_openingRevision && !row.IsApproved && !row.UnderRevision &&
        row.State == BatchCutStatus.Succeeded && _rows.Contains(row) && ReferenceEquals(row.Result, result) &&
        string.Equals(result.OutputFilePath, row.Job.Request.OutputFilePath, StringComparison.OrdinalIgnoreCase);

    private bool CommitRowApproval(BatchCutRow row, CutResult result)
    {
        if (!CanApproveRow(row, result)) return false;
        row.MarkApproved();
        _columns[1].Remove(row);
        _columns[4].Add(row);
        Refresh();
        return true;
    }

    internal CutReviewContext CreateRowReviewContext(BatchCutRow row, CutResult result)
    {
        var completion = new CutCompletionViewModel(result, reviewIdentity: row.ReviewIdentity);
        if (row.IsApproved) completion.MarkPersonallyApproved();
        return new(completion, this, canApprove: () => !_approvalInProgress && CanApproveRow(row, result),
            commit: () => CommitRowApproval(row, result),
            reportError: message => ReportApprovalError(result.OutputFilePath, message));
    }

    internal async Task<bool> ApproveReviewedAsync(BatchCutRow row)
    {
        if (_approvalInProgress || row.Result is not { } result || !CanApproveRow(row, result)) return false;
        _approvalInProgress = true;
        Refresh();
        try
        {
            return await CutReviewOutput.ApproveAsync(result, row.ReviewIdentity,
                () => CanApproveRow(row, result), () => CommitRowApproval(row, result));
        }
        finally
        {
            _approvalInProgress = false;
            if (!_closingFromOwner) Refresh();
        }
    }

    private sealed record ApprovalCandidate(BatchCutRow Row, CutResult Result, CutOutputIdentity Identity);

    private ApprovalCandidate[] SelectedApprovalCandidates() => ReviewJobs.SelectedItems.OfType<BatchCutRow>()
        .Where(row => row.Result is { } result && row.ReviewIdentity is not null && CanApproveRow(row, result))
        .Select(row => new ApprovalCandidate(row, row.Result!, row.ReviewIdentity!)).ToArray();

    private bool CanStartSelectedApproval => !_closingFromOwner && !_reviewInProgress &&
        !_approvalInProgress && !_openingRevision;

    private bool IsCurrentApproval(ApprovalCandidate candidate) =>
        _columns[1].Contains(candidate.Row) && ReferenceEquals(candidate.Row.ReviewIdentity, candidate.Identity) &&
        CanApproveRow(candidate.Row, candidate.Result);

    internal async Task<int> ApproveSelectedAsync()
    {
        if (!CanStartSelectedApproval) return 0;
        // Freeze the explicitly selected jobs, results and identities before the first await.
        var candidates = SelectedApprovalCandidates();
        if (candidates.Length == 0) return 0;

        _approvalInProgress = true;
        var approved = 0;
        var errors = new List<string>();
        try
        {
            Refresh();
            foreach (var candidate in candidates)
            {
                if (_closingFromOwner) break;
                try
                {
                    if (await CutReviewOutput.ApproveAsync(candidate.Result, candidate.Identity,
                            () => IsCurrentApproval(candidate), () => CommitRowApproval(candidate.Row, candidate.Result)))
                        approved++;
                    else if (!_closingFromOwner)
                        errors.Add("Der geprüfte Schnittstand ist nicht mehr freigabefähig.\n" + candidate.Result.OutputFilePath);
                }
                catch (Exception error)
                {
                    errors.Add(FormatOutputError("Persönliche Freigabe nicht möglich", candidate.Result.OutputFilePath, error));
                }
            }
        }
        finally
        {
            _approvalInProgress = false;
            if (!_closingFromOwner) Refresh();
        }
        if (!_closingFromOwner)
        {
            var summary = $"{approved} von {candidates.Length} ausgewählten Filmen freigegeben.";
            if (errors.Count > 0) ShowQueueError(summary + "\n" + string.Join("\n", errors));
            else QueueStatus.Text += " – " + summary;
        }
        return approved;
    }

    private async void ApproveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!CanStartSelectedApproval) return;
        _activeApproval = ApproveSelectedAsync();
        await _activeApproval;
    }

    private void ShowQueueError(string message)
    {
        QueueStatus.Tag = "Error";
        QueueStatus.Text = message;
    }

    private static string FormatOutputError(string action, string path, Exception error)
    {
        System.Diagnostics.Debug.WriteLine(error);
        var reason = error switch
        {
            FileNotFoundException or DirectoryNotFoundException => "Die Ausgabedatei fehlt, ist leer oder nicht erreichbar.",
            UnauthorizedAccessException => "Auf die Ausgabedatei kann nicht zugegriffen werden.",
            IOException when IsChangedOutputMessage(error.Message) => "Die Ausgabedatei wurde verändert.",
            _ => "Die Ausgabedatei konnte nicht sicher geprüft werden."
        };
        return $"{action}: {reason}\n{path}";
    }

    // The existing identity verifiers signal these specific cases with IOException.
    // Translate only at the UI boundary; never use message text to decide approval.
    private static bool IsChangedOutputMessage(string message) =>
        message.StartsWith("Die Ausgabedatei wurde nach dem Schnitt verändert.", StringComparison.Ordinal) ||
        message.StartsWith("Die Ausgabedatei wurde während der Prüfung verändert.", StringComparison.Ordinal) ||
        message.StartsWith("Die Videodatei hat sich seit der Erfassung geändert.", StringComparison.Ordinal);

    private void ReportApprovalError(string path, string message)
    {
        if (_closingFromOwner) return;
        System.Diagnostics.Debug.WriteLine(message);
        const string prefix = "Persönliche Freigabe nicht möglich: ";
        var detail = message.StartsWith(prefix, StringComparison.Ordinal) ? message[prefix.Length..] : message;
        var reason = IsChangedOutputMessage(detail) ? "Die Ausgabedatei wurde verändert."
            : detail == "Der geprüfte Schnittstand ist nicht mehr freigabefähig." ? detail
            : detail == "Der Kontrollplayer meldete einen Fehler. Keine persönliche Freigabe." ? detail
            : "Die Ausgabe konnte nicht sicher geprüft oder freigegeben werden.";
        ShowQueueError(prefix + reason + "\n" + path);
    }

    private bool WasUploaded(string fingerprint) => _uploadedInThisWindow.Contains(fingerprint) || _wasUploaded(fingerprint);

    private bool UploadPending(BatchCutRow row) => _upload is not null &&
        row.UploadCandidate is { } upload && !WasUploaded(upload.Fingerprint);

    private bool IsChangedUpload(BatchCutlistUpload upload) => upload.IsRevision ||
        upload.RecordingFingerprint is { } recording &&
        (_uploadedRecordingsInThisWindow.Contains(recording) || _wasUploaded(recording));

    // A successful explicit CAN save can update the optional upload snapshot
    // only for the same recording and cut plan, never the film's approval.
    internal void RefreshSavedCutlist(string source, BatchSourceIdentity identity, string rangeKey,
        BatchCutlistUpload? upload, bool uploaded, string? savedPath = null, bool editorial = false)
    {
        if (_closingFromOwner || upload is null && !uploaded && !editorial) return;
        foreach (var row in _columns[1].Concat(_columns[4]).ToArray())
        {
            if (editorial && !StringComparer.OrdinalIgnoreCase.Equals(row.EditableCutlistPath, savedPath)) continue;
            if (row.UnderRevision || row.Job.EditorSnapshot is not { } snapshot || snapshot.Source != identity ||
                snapshot.Work.ForeignOrigin == rangeKey ||
                !StringComparer.OrdinalIgnoreCase.Equals(row.Job.Request.OriginalFilePath, source) ||
                CutlistRangeSnapshot.Fingerprint(row.Job.Request.KeepSegments.Select(keep =>
                    new CutAssistantNext.Cutlists.Editing.CutlistKeepSegment(keep.Start, keep.Duration)).ToArray()) != rangeKey)
                continue;
            row.UpdateUploadCandidate(upload, uploaded);
            if (savedPath is not null) row.EditableCutlistPath = savedPath;
        }
        Refresh();
    }

    internal bool CanEditCutlist(BatchCutRow? row) => _editCutlist is not null && !_editingCutlist &&
        !_closingFromOwner && !_uploadInProgress && !_ratingInProgress && !_reviewInProgress &&
        !_approvalInProgress && !_openingRevision &&
        row is { State: BatchCutStatus.Succeeded, UnderRevision: false, EditableCutlistPath: not null } &&
        (_columns[1].Contains(row) || _columns[4].Contains(row));

    internal void InvalidateReplacedCutlist(string source, BatchSourceIdentity identity, string newRange, string path)
    {
        if (_closingFromOwner) return;
        foreach (var row in _columns.SelectMany(column => column))
        {
            if (row.Job.EditorSnapshot is not { } snapshot || snapshot.Source != identity ||
                !StringComparer.OrdinalIgnoreCase.Equals(row.Job.Request.OriginalFilePath, source) ||
                !StringComparer.OrdinalIgnoreCase.Equals(row.EditableCutlistPath, path) ||
                CutlistRangeSnapshot.Fingerprint(row.Job.Request.KeepSegments.Select(keep =>
                    new CutAssistantNext.Cutlists.Editing.CutlistKeepSegment(keep.Start, keep.Duration)).ToArray()) == newRange)
                continue;
            // The old film retains its own review and upload history. The file at this
            // path no longer describes that film, so don't offer editing/uploading it.
            row.EditableCutlistPath = null;
            row.UpdateUploadCandidate(null, row.CutlistAlreadyUploaded);
        }
        Refresh();
    }

    private void EditCutlist_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is not { } row || !CanEditCutlist(row)) return;
        _editingCutlist = true;
        Refresh();
        try { _editCutlist!(row, this, RatingFeedback); }
        finally { _editingCutlist = false; Refresh(); }
    }

    private bool RatingPending(BatchCutRow row) => _rate is not null && row.Job.CutlistRating is { } context &&
        !_resolvedRatings.Contains(context.Source.Key);

    private async Task RefreshRatingAvailabilityAsync()
    {
        if (_ratingAvailable is null || _ratingInProgress || _closingFromOwner) return;
        var candidates = _columns.SelectMany(column => column).Where(RatingPending).Select(row => row.Job.CutlistRating!)
            .DistinctBy(context => context.Source.Key).ToArray();
        foreach (var context in candidates)
            if (!await _ratingAvailable(context)) _resolvedRatings.Add(context.Source.Key);
        if (!_closingFromOwner)
        {
            RefreshServerActions();
        }
    }

    internal bool CanUploadReviewed(BatchCutRow? row) => !_uploadInProgress && IsUploadEligible(row);

    private bool IsUploadEligible(BatchCutRow? row) => !_closingFromOwner && !_ratingInProgress &&
        row is { IsApproved: true, UnderRevision: false, State: BatchCutStatus.Succeeded } &&
        _columns[4].Contains(row) && UploadPending(row);

    private sealed record UploadCandidate(BatchCutRow Row, BatchCutlistUpload Upload);

    private UploadCandidate[] SelectedUploads() => CompletedJobs.SelectedItems.OfType<BatchCutRow>()
        .Where(CanUploadReviewed).Select(row => new UploadCandidate(row, row.UploadCandidate!))
        .DistinctBy(candidate => candidate.Upload.Fingerprint).ToArray();

    internal async Task<bool> UploadReviewedAsync(BatchCutRow row, Func<bool> confirm)
    {
        if (!CanUploadReviewed(row)) return false;
        return await UploadConfirmedAsync([new(row, row.UploadCandidate!)], confirm) == 1;
    }

    internal Task<int> UploadSelectedAsync(Func<bool> confirm) => UploadConfirmedAsync(SelectedUploads(), confirm);

    private async Task<int> UploadConfirmedAsync(UploadCandidate[] candidates, Func<bool> confirm)
    {
        if (candidates.Length == 0 || _uploadInProgress || !confirm() || _uploadInProgress || _closingFromOwner) return 0;
        _uploadInProgress = true;
        _uploadSummary = $"Cutlists werden hochgeladen (0/{candidates.Length}) …";
        _uploadSummaryError = false;
        Refresh();
        var successful = 0;
        var errors = new List<string>();
        try
        {
            foreach (var (row, upload) in candidates)
            {
                if (_closingFromOwner) break;
                // Consent refers only to the exact snapshot shown before confirmation.
                if (!IsUploadEligible(row) || !ReferenceEquals(row.UploadCandidate, upload))
                {
                    var reason = "Upload nicht ausgeführt: Der bestätigte Cutlist-Stand ist nicht mehr verfügbar oder bereits hochgeladen.";
                    row.ReportUploadOutcome(upload, reason);
                    errors.Add(upload.FileName + ": " + reason);
                    continue;
                }
                row.UploadMessage = "Cutlist wird hochgeladen …";
                Refresh();
                try
                {
                    var result = await _upload!(upload);
                    _uploadedInThisWindow.Add(upload.Fingerprint);
                    if (upload.RecordingFingerprint is { } recording) _uploadedRecordingsInThisWindow.Add(recording);
                    row.ReportUploadOutcome(upload, $"Cutlist erfolgreich hochgeladen. Server-ID {result.CutlistId}.");
                    successful++;
                }
                catch (Exception error)
                {
                    var reason = "Upload fehlgeschlagen. Erneut versuchen. " + error.Message;
                    row.ReportUploadOutcome(upload, reason);
                    errors.Add(upload.FileName + ": " + reason);
                }
                _uploadSummary = $"Cutlist-Uploads: {successful} erfolgreich, {errors.Count} nicht ausgeführt/fehlgeschlagen ({candidates.Length} bestätigt).";
                _uploadSummaryError = errors.Count > 0;
                if (!_closingFromOwner) Refresh();
            }
            return successful;
        }
        finally
        {
            _uploadInProgress = false;
            _uploadSummary = $"{successful} von {candidates.Length} Cutlists erfolgreich hochgeladen.";
            _uploadSummaryError = errors.Count > 0;
            if (errors.Count > 0) _uploadSummary += "\n" + string.Join("\n", errors);
            if (!_closingFromOwner)
                Refresh();
        }
    }

    private async void UploadCutlist_Click(object sender, RoutedEventArgs e)
    {
        var candidates = SelectedUploads();
        if (candidates.Length == 0) return;
        var names = string.Join("\n", candidates.Take(12).Select(candidate =>
            $"{candidate.Upload.FileName} – {candidate.Upload.OriginalFileName}"));
        if (candidates.Length > 12) names += $"\n… und {candidates.Length - 12} weitere ausgewählte Cutlists";
        _activeUpload = UploadConfirmedAsync(candidates, () =>
            MessageBox.Show(this,
                (candidates.Any(candidate => IsChangedUpload(candidate.Upload)) ? "Geänderte Cutlist-Fassungen erneut veröffentlichen? Bisherige Server-Cutlists bleiben erhalten.\n\n" : "") +
                (candidates.Any(candidate => candidate.Upload.IsLegacyRevision) ? "Ältere Uploadnachweise kennen nur die Schnittgrenzen. Bitte prüfe, ob diese korrigierten Fassungen noch nicht veröffentlicht wurden.\n\n" : "") +
                $"{candidates.Length} ausgewählte, hochladbare Cutlist(s) auf den persönlichen Cutlist-Server hochladen?\n\n{names}",
                "Cutlist hochladen", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes);
        await _activeUpload;
    }

    internal async Task<bool> RateReviewedAsync(BatchCutRow row)
    {
        if (!CanRateReviewed(row)) return false;
        var context = row.Job.CutlistRating!;
        _ratingInProgress = true;
        var operation = RatingFeedback.BeginOperation();
        RefreshServerActions();
        try
        {
            if (_ratingAvailable is not null && !await _ratingAvailable(context))
            {
                _resolvedRatings.Add(context.Source.Key);
                row.RatingMessage = "Bewertung nicht verfügbar: bereits versucht oder Bewertungsstatus nicht sicher lesbar.";
                return false;
            }
            if (!await _rate!(context))
            {
                if (_ratingAvailable is not null && !await _ratingAvailable(context))
                    _resolvedRatings.Add(context.Source.Key);
                return false;
            }
            _resolvedRatings.Add(context.Source.Key);
            _ratedInThisWindow.Add(context.Source.Key);
            row.RatingMessage = CutlistFeedbackBanner.RatingSentMessage; // protocol only; transient banner confirms success
            RatingFeedback.ShowRatingSent(operation);
            return true;
        }
        catch (Exception)
        {
            row.RatingMessage = "Der Bewertungsstand konnte nicht gelesen werden. Bitte erneut versuchen.";
            return false;
        }
        finally
        {
            _ratingInProgress = false;
            if (!_closingFromOwner)
            {
                RefreshServerActions();
                RefreshProtocol();
            }
        }
    }

    internal bool CanRateReviewed(BatchCutRow? row) =>
        !_closingFromOwner && !_ratingInProgress && !_uploadInProgress &&
        row is { State: BatchCutStatus.Succeeded, UnderRevision: false, Result: not null } &&
        (_columns[1].Contains(row) || _columns[4].Contains(row)) && RatingPending(row);

    private async void RateCutlist_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is not { } row) return;
        _activeRating = RateReviewedAsync(row);
        await _activeRating;
    }

    internal async Task<bool> OpenRevisionAsync(BatchCutRow row)
    {
        if (!CanRevise(row)) return false;
        _openingRevision = true;
        Refresh();
        try
        {
            if (!await _revise!(row.Job) || _closingFromOwner) return false;
            row.SetRevision(true);
            HideAfterDismissal(IsInForeground());
            return true;
        }
        finally
        {
            _openingRevision = false;
            Refresh();
        }
    }

    private bool CanRevise(BatchCutRow? row) => _revise is not null && !_closingFromOwner && !_openingRevision &&
        !_reviewInProgress && !_approvalInProgress && !_ratingInProgress && !_uploadInProgress &&
        row is { IsApproved: false, Result: not null, Job.EditorSnapshot: not null } &&
        _rows.Contains(row) && !_rows.Any(item => item.UnderRevision);

    internal void EndRevision(Guid id)
    {
        _rows.SingleOrDefault(row => row.Job.Id == id)?.SetRevision(false);
        Refresh();
    }

    internal void RecordSingleAttempt(Guid id, string protocol, SingleBatchCorrection? correction = null)
    {
        var row = _rows.SingleOrDefault(item => item.Job.Id == id && item.UnderRevision);
        if (row is null) return;
        row.RevisionNotes.Add(protocol);
        row.SingleCorrection = correction;
        row.ReviewedCorrection = null;
        Refresh();
    }

    private bool HasSingleCorrection(BatchCutRow? row) => !_closingFromOwner && !_openingRevision &&
        row is { UnderRevision: true, SingleCorrection: not null } && _rows.Contains(row);

    internal async Task<bool> ReviewSingleCorrectionAsync(BatchCutRow row)
    {
        if (!HasSingleCorrection(row) || _reviewInProgress || _approvalInProgress || _review is null) return false;
        var correction = row.SingleCorrection!;
        row.ReviewedCorrection = null;
        _reviewInProgress = true;
        Refresh();
        try
        {
            await Task.Run(() => correction.Identity.Verify(correction.Result.OutputFilePath));
            if (!HasSingleCorrection(row) || !ReferenceEquals(row.SingleCorrection, correction)) return false;
            var completion = correction.Completion ?? new CutCompletionViewModel(correction.Result, reviewIdentity: correction.ReviewIdentity);
            await _review(CreateCorrectionReviewContext(row, correction, completion, this), 0);
            return HasSingleCorrection(row) && ReferenceEquals(row.SingleCorrection, correction) &&
                ReferenceEquals(row.ReviewedCorrection, correction);
        }
        finally
        {
            _reviewInProgress = false;
            if (!_closingFromOwner) Refresh();
        }
    }

    private bool CanApproveCorrection(BatchCutRow row, SingleBatchCorrection correction) =>
        HasSingleCorrection(row) && !row.IsApproved && row.State == BatchCutStatus.Succeeded &&
        ReferenceEquals(row.SingleCorrection, correction) && ReferenceEquals(row.ReviewedCorrection, correction) &&
        string.Equals(correction.Result.OutputFilePath, correction.Job.Request.OutputFilePath, StringComparison.OrdinalIgnoreCase) &&
        !string.Equals(correction.Result.OutputFilePath, row.Job.Request.OutputFilePath, StringComparison.OrdinalIgnoreCase);

    private bool CommitCorrectionApproval(BatchCutRow row, SingleBatchCorrection correction)
    {
        if (!CanApproveCorrection(row, correction)) return false;
        var completed = new BatchCutRow(correction.Job, null, row.DescribeProtocol());
        completed.Apply(new(0, BatchCutStatus.Succeeded, Outcome:
            new(correction.Job, BatchCutStatus.Succeeded, correction.Result, null, [], ReviewIdentity: correction.ReviewIdentity)));
        completed.MarkApproved();
        correction.Completion?.MarkPersonallyApproved();
        RemoveRow(row);
        AddRow(completed);
        _completeRevision?.Invoke(row.Job.Id, correction.Job.CutlistRating);
        return true;
    }

    private void VerifyCorrection(BatchCutRow row, SingleBatchCorrection correction)
    {
        correction.Identity.Verify(correction.Result.OutputFilePath);
        if (!File.Exists(row.Job.Request.OutputFilePath))
            throw new IOException("Der bisherige Film ist nicht mehr erreichbar.");
    }

    private CutReviewContext CreateCorrectionReviewContext(BatchCutRow row, SingleBatchCorrection correction,
        CutCompletionViewModel completion, Window returnWindow, CutCompletionDialog? dialog = null) =>
        new(completion, returnWindow, dialog, canApprove: () => !_approvalInProgress && CanApproveCorrection(row, correction),
            commit: () => CommitCorrectionApproval(row, correction),
            reviewReady: ready =>
            {
                if (!HasSingleCorrection(row) || !ReferenceEquals(row.SingleCorrection, correction)) return;
                row.ReviewedCorrection = ready ? correction : null;
                Refresh();
            }, reportError: message => ReportApprovalError(correction.Result.OutputFilePath, message),
            additionalVerification: () => VerifyCorrection(row, correction),
            approvalNotice: "Der bisherige Film bleibt als Datei erhalten.");

    internal CutReviewContext? FindCorrectionReviewContext(CutCompletionViewModel completion, Window returnWindow,
        CutCompletionDialog? dialog = null)
    {
        var row = _rows.SingleOrDefault(item => HasSingleCorrection(item) &&
            ReferenceEquals(item.SingleCorrection!.Result, completion.Result));
        return row is null ? null : CreateCorrectionReviewContext(row, row.SingleCorrection!, completion, returnWindow, dialog);
    }

    internal async Task<bool> ApproveSingleCorrectionAsync(BatchCutRow row)
    {
        if (_reviewInProgress || _approvalInProgress || row.SingleCorrection is not { } correction ||
            !CanApproveCorrection(row, correction)) return false;
        _approvalInProgress = true;
        Refresh();
        try
        {
            return await CutReviewOutput.ApproveAsync(correction.Result, correction.ReviewIdentity,
                () => CanApproveCorrection(row, correction), () => CommitCorrectionApproval(row, correction),
                () => VerifyCorrection(row, correction));
        }
        finally
        {
            _approvalInProgress = false;
            if (!_closingFromOwner) Refresh();
        }
    }

    private async void ReviewSingleCorrection_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is not { SingleCorrection: { } correction } row) return;
        try { await ReviewSingleCorrectionAsync(row); }
        catch (Exception error) { ShowQueueError(FormatOutputError("Korrekturprüfung nicht möglich", correction.Result.OutputFilePath, error)); }
    }

    private async void ApproveSingleCorrection_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is not { SingleCorrection: { } correction } row) return;
        try { await ApproveSingleCorrectionAsync(row); }
        catch (Exception error) { ShowQueueError(FormatOutputError("Korrekturfreigabe nicht möglich", correction.Result.OutputFilePath, error)); }
    }

    private async void ReviseCutlist_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is { } row) await OpenRevisionAsync(row);
    }

    private void EndRevision_Click(object sender, RoutedEventArgs e) => _endRevision?.Invoke();

    private void Mp4BoxFallback_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is { } row) RequeueMp4BoxFallback(row, () => ConfirmAudioRetry(
            "Alle Tonspuren behalten – keyframebasierter Schnitt mit MP4Box.\n\n" + OtrCanMp4BoxFallbackCutService.Notice));
    }

    internal bool RequeueMp4BoxFallback(BatchCutRow row, Func<bool> confirm)
    {
        if (IsRunning || !_rows.Contains(row) ||
            row is not { State: BatchCutStatus.DecisionRequired, Decision: { CanUseMp4Box: true, FrameTimeOffer: null } } || !confirm()) return false;
        return RequeueAudioChoice(row, AudioRecoveryChoice.Mp4Box);
    }

    internal bool RequeueAudioChoice(BatchCutRow row, AudioRecoveryChoice choice)
    {
        if (!IsRecoveryDecision(row)) return false;
        var job = row.Job with { AacRepairConsent = null, TrackRecoveryConsent = null };
        if (row.Decision!.FrameTimeOffer is { } frameTime)
            return choice == AudioRecoveryChoice.Mp4Box && frameTime.Available &&
                TryRequeue(row, job with { Engine = CutEngineKind.Mp4Box, FrameTimeConsent = frameTime,
                    PrepareVideo = false, UseMp4BoxFallback = false, PreparationDecision = null },
                    confirmedAudioChoice: true);
        var next = choice switch
        {
            AudioRecoveryChoice.Mp4Box when row.Decision!.CanUseMp4Box =>
                job with { Engine = CutEngineKind.Mp4Box, UseMp4BoxFallback = true, PreparationDecision = null },
            AudioRecoveryChoice.OtrCanLight when row.Decision!.CanUseOtrCanLight =>
                job with { Engine = CutEngineKind.OtrCanLight, UseMp4BoxFallback = false, PreparationDecision = null },
            AudioRecoveryChoice.RepairAacGaps when row.Decision!.AacRepair is { } repair =>
                job with { AacRepairConsent = repair.Evidence },
            AudioRecoveryChoice.RetainVerifiedTracks when row.Decision!.VerifiedTracks is { } tracks =>
                job with { TrackRecoveryConsent = tracks },
            AudioRecoveryChoice.ReencodeEac3 when row.Decision!.CanAuthorizeEac3Reencode =>
                job with { Request = job.Request.WithEac3ReencodeConsent() },
            _ => null,
        };
        return next is not null && TryRequeue(row, next, confirmedAudioChoice: true);
    }

    private bool IsRecoveryDecision(BatchCutRow? row) => !_closingFromOwner &&
        row is { State: BatchCutStatus.DecisionRequired, Decision.IsRecoveryDecision: true } && _rows.Contains(row);

    private void TryShowNextAudioDecision()
    {
        if (!IsVisible || !IsActive || _changingAudioDecision || _audioDecisionWindow is not null ||
            _openingRevision || _reviewInProgress) return;
        var row = _columns[2].FirstOrDefault(candidate => IsRecoveryDecision(candidate) &&
            !candidate.Job.IsAutoBatch && !_automaticallyShownAudioDecisions.Contains(candidate.Job.Id));
        if (row is not null) ShowAudioDecision(row, activate: false);
    }

    private void AudioDecision_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is { } row) ShowAudioDecision(row, activate: true);
    }

    private void ShowAudioDecision(BatchCutRow row, bool activate)
    {
        if (_changingAudioDecision || !IsRecoveryDecision(row)) return;
        _changingAudioDecision = true;
        try
        {
            if (_audioDecisionWindow is { } current)
            {
                if (ReferenceEquals(row, _audioDecisionRow)) { if (activate) current.Activate(); return; }
                current.Close();
            }
            var dialog = new BatchAudioDecisionDialog(row.OutputName, row.Decision!, row.DescribeProtocol(),
                choice => RequeueAudioChoice(row, choice)) { Owner = this, ShowActivated = activate };
            _audioDecisionWindow = dialog;
            _audioDecisionRow = row;
            _automaticallyShownAudioDecisions.Add(row.Job.Id);
            dialog.Closed += (_, _) =>
            {
                if (!ReferenceEquals(_audioDecisionWindow, dialog)) return;
                _audioDecisionWindow = null;
                _audioDecisionRow = null;
            };
            dialog.Show();
        }
        finally { _changingAudioDecision = false; }
    }

    private void RetainTracks_Click(object sender, RoutedEventArgs e)
    {
        if (IsRunning || _selected is not { State: BatchCutStatus.DecisionRequired, Decision.VerifiedTracks: { } evidence } row ||
            !ConfirmAudioRetry("Fehlerhafte Tonspur abwählen – framegenauer Schnitt mit " +
                (row.Decision!.LightFailureDiagnosis is not null ? "otr-can Light" : "otr-can") + ".\n\n" + evidence)) return;
        RequeueAudioChoice(row, AudioRecoveryChoice.RetainVerifiedTracks);
    }

    private bool ConfirmAudioRetry(string notice) => MessageBox.Show(this,
        notice + "\n\nDiesen Auftrag erneut einreihen?", "Erneuten Schnitt bestätigen",
        MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes;

    private void CancelJob_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is not { State: BatchCutStatus.DecisionRequired, Decision.IsRecoveryDecision: true } row ||
            MessageBox.Show(this, "Diesen Auftrag abbrechen und das Protokoll behalten?", "Auftrag abbrechen",
                MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;
        _columns[2].Remove(row);
        if (ReferenceEquals(_audioDecisionRow, row)) _audioDecisionWindow?.Close();
        row.CancelDecision();
        _columns[3].Add(row);
        _boxes[3].SelectedItem = row;
        Refresh();
    }

    private void RetryButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is { CanRetry: true } row)
            TryRequeue(row, row.Job with { AacRepairConsent = null, TrackRecoveryConsent = null });
    }

    private void ReencodeEac3Button_Click(object sender, RoutedEventArgs e)
    {
        if (IsRunning || _selected is not { State: BatchCutStatus.DecisionRequired, Decision.CanAuthorizeEac3Reencode: true } row) return;
        if (MessageBox.Show(this, AudioRecoveryOffer.Eac3ReencodeNotice + "\n\nDiesen Auftrag erneut einreihen?",
            "E-AC-3-Neukodierung bestätigen", MessageBoxButton.YesNo, MessageBoxImage.Question,
            MessageBoxResult.No) != MessageBoxResult.Yes) return;
        RequeueAudioChoice(row, AudioRecoveryChoice.ReencodeEac3);
    }

    internal bool RequeueAacRepair(BatchCutRow row, Func<BatchAacRepair, bool> confirm)
    {
        if (IsRunning || !_rows.Contains(row) || row.State != BatchCutStatus.DecisionRequired ||
            row.Decision?.AacRepair is not { } offer || !confirm(offer))
            return false;
        return RequeueAudioChoice(row, AudioRecoveryChoice.RepairAacGaps);
    }

    private void RepairAacButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is not { } row) return;
        RequeueAacRepair(row, offer => MessageBox.Show(this,
            $"„{row.OutputName}“\n\n{offer.Description}\n\n{AacGapRepairService.Notice}\n\nDiesen Auftrag erneut einreihen?",
            "Experimentelle AAC-Zeitlückenreparatur bestätigen", MessageBoxButton.YesNo, MessageBoxImage.Warning,
            MessageBoxResult.No) == MessageBoxResult.Yes);
    }

    private void RetargetButton_Click(object sender, RoutedEventArgs e)
    {
        if (IsRunning || _selected is not { Decision.CanChooseDifferentOutput: true } row) return;
        var dialog = new SaveFileDialog
        {
            Title = "Neues Ausgabeziel wählen", Filter = "MP4-Video|*.mp4", DefaultExt = ".mp4",
            AddExtension = true, OverwritePrompt = false,
            InitialDirectory = row.TargetDirectory, FileName = row.OutputName,
        };
        if (dialog.ShowDialog(this) != true) return;
        try
        {
            var old = row.Job.Request;
            if (!Path.GetExtension(dialog.FileName).Equals(".mp4", StringComparison.OrdinalIgnoreCase))
                throw new ArgumentException("Bitte eine MP4-Ausgabedatei wählen.");
            var target = MovieOutputTargetResolver.Resolve(Path.GetDirectoryName(dialog.FileName),
                Path.GetFileName(dialog.FileName), old.OriginalFilePath, allowBlockedTarget: true);
            if (target.Exists || string.Equals(target.FilePath, row.RevisionParent?.Job.Request.OutputFilePath,
                StringComparison.OrdinalIgnoreCase))
                throw new IOException("Bitte ein freies Ziel wählen. Die bisherige Ausgabe bleibt erhalten.");
            var work = row.Job.UseOutputDirectoryForTemp ? Path.GetDirectoryName(target.FilePath) : old.WorkingDirectory;
            var request = new CutRequest(old.OriginalFilePath, target.FilePath, old.KeepSegments, old.FramesPerSecond,
                sourceFilePath: old.SourceFilePath, workingDirectory: work, allowEac3Reencode: old.AllowEac3Reencode);
            var job = row.Job with { Request = request, AacRepairConsent = null, TrackRecoveryConsent = null };
            if (job.FrameTimeConsent is { } consent)
                job = job with { Engine = consent.Failure.FromLight ? CutEngineKind.OtrCanLight : CutEngineKind.OtrCan,
                    FrameTimeConsent = null, PrepareVideo = consent.Failure.Evidence.NeedsPreparation };
            TryRequeue(row, job);
        }
        catch (Exception error) { ShowQueueError(error.Message); }
    }

    private bool TryRequeue(BatchCutRow row, BatchCutJob job, bool confirmedAudioChoice = false)
    {
        if ((IsRunning && !confirmedAudioChoice) || !_rows.Contains(row)) return false;
        if (_rows.Any(other => other != row && other.State is (BatchCutStatus.NotStarted or BatchCutStatus.Running) &&
            StringComparer.OrdinalIgnoreCase.Equals(other.Job.Request.OutputFilePath, job.Request.OutputFilePath)))
        {
            ShowQueueError("Ein anderer Auftrag verwendet bereits dieses Ausgabeziel.");
            return false;
        }
        var previousProtocol = row.DescribeProtocol(includeRevisionParent: false);
        RemoveRow(row);
        AddRow(new(job, row.CreateEngine, previousProtocol, row.RevisionParent));
        if (_captureEngines is not null) QueueStatus.Text += " · Gespeicherte Werkzeugpfade werden beim Batch-Start übernommen.";
        return true;
    }

    private void Refresh()
    {
        if (StartQueueButton is null) return;
        if (CompletionNotice is not null) SetCompletionNotice(CreateCompletionNotice());
        var waiting = _rows.Count(row => row.State == BatchCutStatus.NotStarted);
        StartQueueButton.IsEnabled = !IsRunning && waiting > 0;
        CancelQueueButton.IsEnabled = _cancellation is { IsCancellationRequested: false };
        CopyButton.IsEnabled = _selected is not null;
        ReviewButton.IsEnabled = !_reviewInProgress && !_approvalInProgress && !_openingRevision &&
            _selected?.Result is not null && _review is not null;
        ReviewButton.Visibility = _selected?.Result is not null ? Visibility.Visible : Visibility.Collapsed;
        var eligible = SelectedApprovalCandidates().Length;
        ApproveButton.Content = $"Ausgewählte Filme als persönlich geprüft freigeben ({eligible})";
        ApproveButton.IsEnabled = CanStartSelectedApproval && eligible > 0;
        ApproveButton.Visibility = ReviewJobs.Items.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        ReviewActions.Visibility = ReviewJobs.Items.Count > 0 || _selected?.Result is not null ? Visibility.Visible : Visibility.Collapsed;
        RefreshServerActions();
        RetryButton.IsEnabled = !IsRunning && _selected is { CanRetry: true };
        var canAuthorizeEac3 = _selected is { State: BatchCutStatus.DecisionRequired, Decision.CanAuthorizeEac3Reencode: true };
        ReencodeEac3Button.Visibility = canAuthorizeEac3 ? Visibility.Visible : Visibility.Collapsed;
        ReencodeEac3Button.IsEnabled = canAuthorizeEac3 && !IsRunning;
        var canRepairAac = _selected is { State: BatchCutStatus.DecisionRequired, Decision.AacRepair: not null };
        RepairAacButton.Visibility = canRepairAac ? Visibility.Visible : Visibility.Collapsed;
        RepairAacButton.IsEnabled = canRepairAac && !IsRunning;
        RetargetButton.IsEnabled = !IsRunning && _selected is { Decision.CanChooseDifferentOutput: true };
        AudioDecisionButton.Content = _selected?.Decision?.FrameTimeOffer is not null
            ? "Bildzeit-Entscheidung öffnen" : "Audio-Entscheidung öffnen";
        SetAction(AudioDecisionButton, IsRecoveryDecision(_selected), true);
        Mp4BoxFallbackButton.Content = _selected?.Decision?.LightFailureDiagnosis is not null
            ? "Alle Tonspuren behalten – mit MP4Box einreihen" : "Mit MP4Box erneut einreihen";
        SetAction(Mp4BoxFallbackButton, _selected is { State: BatchCutStatus.DecisionRequired, Decision: { CanUseMp4Box: true, FrameTimeOffer: null } }, !IsRunning);
        SetAction(RetainTracksButton, _selected is { State: BatchCutStatus.DecisionRequired, Decision.VerifiedTracks: not null }, !IsRunning);
        SetAction(CancelJobButton, _selected is { State: BatchCutStatus.DecisionRequired, Decision.IsRecoveryDecision: true }, true);
        SetAction(ReviseCutlistButton, _selected is { Result: not null, IsApproved: false, UnderRevision: false, Job.EditorSnapshot: not null }, CanRevise(_selected));
        SetAction(EndRevisionButton, _selected is { UnderRevision: true }, !_openingRevision && !_reviewInProgress);
        SetAction(ReturnToPreviousButton, CanReturnToPrevious(_selected), true);
        SetAction(ReviewSingleCorrectionButton, HasSingleCorrection(_selected), !_reviewInProgress && !_approvalInProgress && _review is not null);
        SetAction(ApproveSingleCorrectionButton, HasSingleCorrection(_selected), !_reviewInProgress && !_approvalInProgress &&
            _selected?.ReviewedCorrection?.ReviewIdentity is not null);
        CorrectionApprovalNotice.Visibility = HasSingleCorrection(_selected) ? Visibility.Visible : Visibility.Collapsed;
        QueueStatus.Tag = !IsRunning && _runError is not null ? "Error" : null;
        QueueStatus.Text = _cancellation is { IsCancellationRequested: true } ? "Batch wird abgebrochen …"
            : IsRunning ? "Batch läuft …"
            : _runError is not null ? _runError
            : _rows.Count == 0 ? "Die Warteschlange ist leer." : string.Empty;
        RefreshProtocol();

        SelectionOverviewChanged?.Invoke();

        static void SetAction(Button button, bool visible, bool enabled)
        {
            button.Visibility = visible ? Visibility.Visible : Visibility.Collapsed;
            button.IsEnabled = visible && enabled;
        }
    }

    private void RefreshServerActions()
    {
        foreach (var row in _rows)
            row.SetFollowUpSummary(
                row.Job.CutlistAlreadyRated || (row.Job.RatingHistoryKey ?? row.Job.CutlistRating?.Source.Key) is { } key &&
                    _ratedInThisWindow.Contains(key),
                row.UploadCandidate is { } upload ? WasUploaded(upload.Fingerprint) : row.CutlistAlreadyUploaded,
                row.UploadCandidate is { } changed && !WasUploaded(changed.Fingerprint) && IsChangedUpload(changed),
                row.IsApproved);
        RefreshCounters();
        RemoveButton.IsEnabled = CanRemoveRow(_selected);
        RemoveCompletedButton.IsEnabled = _columns[4].Any(CanRemoveRow);
        var uploads = SelectedUploads().Length;
        UploadCutlistButton.Content = uploads > 1 ? $"Ausgewählte Cutlists hochladen ({uploads})" : "Cutlist auf Server hochladen";
        UploadCutlistButton.Visibility = uploads > 0 ? Visibility.Visible : Visibility.Collapsed;
        RateCutlistButton.Visibility = CanRateReviewed(_selected) ? Visibility.Visible : Visibility.Collapsed;
        EditCutlistButton.Visibility = CanEditCutlist(_selected) ? Visibility.Visible : Visibility.Collapsed;
        var rowFeedback = (_selected?.RatingMessage == CutlistFeedbackBanner.RatingSentMessage ? null : _selected?.RatingMessage)
            ?? _selected?.UploadMessage ?? (_selected?.UploadCandidate is { } attached &&
            _selected.IsApproved && WasUploaded(attached.Fingerprint) ? "Cutlist bereits hochgeladen." : string.Empty);
        UploadFeedback.Text = string.Join("\n", new[] { _uploadSummary, rowFeedback }.Where(message => !string.IsNullOrWhiteSpace(message)));
        UploadFeedback.Tag = _uploadSummaryError || rowFeedback.StartsWith("Upload fehlgeschlagen", StringComparison.Ordinal) ||
            rowFeedback.StartsWith("Upload nicht ausgeführt", StringComparison.Ordinal) ? "Error" : null;
        UploadFeedback.Visibility = string.IsNullOrWhiteSpace(UploadFeedback.Text) ? Visibility.Collapsed : Visibility.Visible;
    }

    private void RefreshCounters()
    {
        Add("Wartend", _rows.Count(row => row.State == BatchCutStatus.NotStarted), "#000000");
        Add("Prüfen", _rows.Count(row => row.State == BatchCutStatus.Succeeded && !row.IsApproved && !row.UnderRevision), "#000000");
        Add("Überarbeitung", _rows.Count(row => row.UnderRevision), "#000000");
        Add("Freigegeben", _rows.Count(row => row.IsApproved), "#166534");
        Add("Cutlists bewertet", _ratedInThisWindow.Count, "#166534");
        Add("Cutlists hochgeladen", _uploadedInThisWindow.Count, "#166534");
        Add("Entscheidungen", _rows.Count(row => row.State == BatchCutStatus.DecisionRequired), "#9A3412");
        Add("Fehler", _rows.Count(row => row.State == BatchCutStatus.Failed), "#B91C1C");
        Add("Abgebrochen", _rows.Count(row => row.State == BatchCutStatus.Cancelled), "#B91C1C");
        var accessibleName = string.Concat(QueueCounters.Inlines.OfType<Run>().Select(run => run.Text));
        if (AutomationProperties.GetName(QueueCounters) != accessibleName)
            AutomationProperties.SetName(QueueCounters, accessibleName);

        void Add(string caption, int count, string color)
        {
            var text = $"{caption}: {count}";
            if (!_counterRuns.TryGetValue(caption, out var run))
            {
                if (QueueCounters.Inlines.Count != 0)
                    QueueCounters.Inlines.Add(new Run(" | ") { Foreground = Brushes.SlateGray });
                run = new Run();
                _counterRuns.Add(caption, run);
                QueueCounters.Inlines.Add(run);
            }
            if (run.Text != text) run.Text = text;
            var foreground = (Color)ColorConverter.ConvertFromString(count == 0 ? "#64748B" : color);
            if (run.Foreground is not SolidColorBrush brush || brush.Color != foreground)
            {
                var next = new SolidColorBrush(foreground);
                next.Freeze();
                run.Foreground = next;
            }
        }
    }

    private void RefreshProtocol()
    {
        var text = _selected is { } row
            ? row.DescribeProtocol()
            : _boxes.Any(box => box.SelectedItems.Count > 1) ? "Wähle einen einzelnen Auftrag für das Protokoll aus."
            : "Wähle einen Auftrag aus.";
        var sameRow = ReferenceEquals(_selected, _protocolRow);
        _protocolRow = _selected;
        if (ProtocolBox.Text == text) return;
        if (!sameRow)
        {
            ProtocolBox.Text = text;
            return;
        }
        var start = ProtocolBox.SelectionStart;
        var length = ProtocolBox.SelectionLength;
        var vertical = ProtocolBox.VerticalOffset;
        var horizontal = ProtocolBox.HorizontalOffset;
        ProtocolBox.Text = text;
        ProtocolBox.Select(Math.Min(start, text.Length), Math.Min(length, Math.Max(0, text.Length - start)));
        ProtocolBox.ScrollToVerticalOffset(vertical);
        ProtocolBox.ScrollToHorizontalOffset(horizontal);
    }

    private sealed class BatchProgress : IProgress<BatchCutUpdate>
    {
        public ConcurrentQueue<BatchCutUpdate> Messages { get; } = new();

        public void Report(BatchCutUpdate update)
        {
            if (update.Progress?.Kind != CutProgressKind.Output) Messages.Enqueue(update);
        }
    }
}

internal sealed record SingleBatchCorrection(BatchCutJob Job, CutResult Result, BatchSourceIdentity Identity,
    CutOutputIdentity? ReviewIdentity = null, CutCompletionViewModel? Completion = null);

internal sealed record BatchSelectionJob(string Source, string OutputName, string EngineName, string Status, string Tone, bool Waiting, bool Running);
internal sealed record BatchSelectionOverview(BatchRunStatus? Running, IReadOnlyList<BatchSelectionJob> Jobs);

internal sealed class BatchCutRow(BatchCutJob job, Func<IProgress<CutProgressUpdate>, ICutEngine>? createEngine,
    string? previousProtocol = null, BatchCutRow? revisionParent = null)
    : INotifyPropertyChanged
{
    private BatchCutOutcome? _outcome;
    private string _runningStatus = "Läuft …";
    private string? _latestPhase;

    internal BatchCutJob Job { get; } = job;
    internal Func<IProgress<CutProgressUpdate>, ICutEngine>? CreateEngine { get; } = createEngine;
    internal BatchCutStatus State { get; private set; }
    internal bool AutoStartPending { get; set; }
    internal CutResult? Result => _outcome?.Result;
    internal CutOutputIdentity? ReviewIdentity => _outcome?.ReviewIdentity;
    internal bool IsApproved { get; private set; }
    internal string? RatingMessage { get; set; }
    internal string? UploadMessage { get; set; }
    internal BatchCutlistUpload? UploadCandidate { get; private set; } = job.OwnCutlistUpload;
    internal string? EditableCutlistPath { get; set; } =
        job.EditorSnapshot is { Work.Own: true } snapshot &&
        !string.Equals(job.SavedCutlistPath, snapshot.Work.ProtectedLocalPath, StringComparison.OrdinalIgnoreCase)
            ? job.SavedCutlistPath : null;
    internal bool CutlistAlreadyUploaded { get; private set; } = job.CutlistAlreadyUploaded;
    internal BatchCutRow? RevisionParent { get; } = revisionParent;
    internal List<string> RevisionNotes { get; } = [];
    internal SingleBatchCorrection? SingleCorrection { get; set; }
    internal SingleBatchCorrection? ReviewedCorrection { get; set; }
    internal BatchCutDecision? Decision => _outcome?.Decision;
    internal string? CurrentPhase => _latestPhase;
    internal double? CurrentPercentage { get; private set; }
    internal bool UnderRevision { get; private set; }
    internal bool CanRetry => State == BatchCutStatus.Failed || State == BatchCutStatus.Cancelled && Decision is null ||
        Decision is { CanChooseDifferentOutput: true };
    public string OutputName => Path.GetFileName(Job.Request.OutputFilePath);
    public string TargetDirectory => Path.GetDirectoryName(Job.Request.OutputFilePath)!;
    public string EngineName => Job.Engine.DisplayName();
    public string StatusTone => IsApproved ? "Approved" : State switch
    {
        BatchCutStatus.DecisionRequired => "Decision",
        BatchCutStatus.Failed or BatchCutStatus.Cancelled => "Error",
        _ => "Normal",
    };
    public string FollowUpSummary { get; private set; } = string.Empty;
    public string StatusText => State switch
    {
        BatchCutStatus.Running => _runningStatus,
        BatchCutStatus.Succeeded when UnderRevision => "In Überarbeitung",
        BatchCutStatus.Succeeded => IsApproved ? "Persönlich geprüft und freigegeben" : "Schnitt fertig – persönliche Prüfung ausstehend",
        BatchCutStatus.DecisionRequired => "Entscheidung erforderlich",
        BatchCutStatus.Failed => "Fehlgeschlagen",
        BatchCutStatus.Cancelled => "Vom Anwender abgebrochen",
        _ => "Nicht gestartet",
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    internal void UpdateUploadCandidate(BatchCutlistUpload? upload, bool uploaded)
    {
        if (UploadCandidate?.Fingerprint == upload?.Fingerprint && CutlistAlreadyUploaded == uploaded) return;
        if (UploadMessage is { } message) RevisionNotes.Add(message);
        UploadMessage = null;
        UploadCandidate = upload;
        CutlistAlreadyUploaded = uploaded;
    }

    internal void ReportUploadOutcome(BatchCutlistUpload upload, string message)
    {
        if (ReferenceEquals(UploadCandidate, upload)) UploadMessage = message;
        else RevisionNotes.Add(message);
    }

    internal void SetFollowUpSummary(bool rated, bool uploaded, bool changed, bool approved)
    {
        var uploadSummary = uploaded ? "Cutlist hochgeladen" : changed
            ? approved ? "Cutlist geändert – Upload möglich" : "Cutlist geändert" : string.Empty;
        var summary = rated && uploadSummary.Length > 0 ? "Cutlist bewertet · " + uploadSummary
            : rated ? "Cutlist bewertet" : uploadSummary;
        if (FollowUpSummary == summary) return;
        FollowUpSummary = summary;
        PropertyChanged?.Invoke(this, new(nameof(FollowUpSummary)));
    }

    internal void SetRevision(bool active)
    {
        UnderRevision = active;
        if (!active)
        {
            SingleCorrection = null;
            ReviewedCorrection = null;
        }
        PropertyChanged?.Invoke(this, new(nameof(StatusText)));
    }

    internal void CancelDecision()
    {
        State = BatchCutStatus.Cancelled;
        PropertyChanged?.Invoke(this, new(nameof(StatusText)));
        PropertyChanged?.Invoke(this, new(nameof(StatusTone)));
    }

    internal void MarkApproved()
    {
        IsApproved = true;
        PropertyChanged?.Invoke(this, new(nameof(StatusText)));
        PropertyChanged?.Invoke(this, new(nameof(StatusTone)));
    }

    internal void Apply(BatchCutUpdate update)
    {
        if (_outcome is not null) return;
        var previous = StatusText;
        var previousTone = StatusTone;
        State = update.Status;
        _outcome = update.Outcome;
        if (update.Progress is { Kind: CutProgressKind.Progress } progress)
        {
            _latestPhase = progress.Message;
            CurrentPercentage = progress.Percentage is >= 0 and <= 100 ? progress.Percentage : null;
            _runningStatus = CurrentPercentage is double measured ? $"Läuft · {measured:0} % im Schritt" : "Läuft …";
        }
        else if (update.Progress?.Kind == CutProgressKind.Status)
        {
            _latestPhase = update.Progress.Message;
            CurrentPercentage = null;
            _runningStatus = "Läuft …";
        }
        if (update.Status != BatchCutStatus.Running)
        {
            CurrentPercentage = null;
            _latestPhase = "Auftrag beendet …";
        }
        if (StatusText != previous)
            PropertyChanged?.Invoke(this, new(nameof(StatusText)));
        if (StatusTone != previousTone)
            PropertyChanged?.Invoke(this, new(nameof(StatusTone)));
    }

    internal string DescribeProtocol(bool includeRevisionParent = true)
    {
        var lines = new List<string>
        {
            $"Auftrag: {Job.Id}",
            $"Schnittmotor: {EngineName}",
            $"Quelle: {Job.Request.OriginalFilePath}",
            Job.DirectCutlistMode switch
            {
                BatchCutlistStorage.Published => "Cutlist: veröffentlichter Schnittstand ohne lokale Kopie.",
                BatchCutlistStorage.Modified => "Cutlist: bearbeiteter Schnittstand, nur für diese Batch-Sitzung übernommen.",
                _ => $"Gespeicherte Cutlist: {Job.SavedCutlistPath ?? "-"}",
            },
            $"Ausgabe: {Job.Request.OutputFilePath}",
            $"TEMP: {Job.Request.WorkingDirectory}",
            $"Status: {StatusText}",
            $"Schnittmodell: {(Job.EditingMode == CutEditingMode.Keep ? "Behalten" : "Entfernen")} · Behaltebereiche: {Job.Request.KeepSegments.Count}",
        };
        lines.AddRange(Job.PreparationNotes);
        if (Job.PreviousJobId is { } previous) lines.Add($"Vorgänger: {previous}");
        if (State == BatchCutStatus.Running && _latestPhase is not null)
            lines.Add("Arbeitsschritt: " + _latestPhase);
        if (!string.IsNullOrWhiteSpace(UploadMessage)) lines.Add(UploadMessage);
        if (!string.IsNullOrWhiteSpace(RatingMessage)) lines.Add(RatingMessage);
        if (!string.IsNullOrWhiteSpace(FollowUpSummary)) lines.Add(FollowUpSummary);
        lines.AddRange(RevisionNotes);
        if (_outcome is not null)
        {
            lines.Add("");
            if (_outcome.Error is { } error) lines.Add(error.ToString());
            if (Decision is { } decision)
            {
                lines.Add(decision.Diagnosis);
                lines.AddRange(decision.Options.Select(option => "• " + option));
                if (decision.UnavailableReasons is { } reasons)
                    lines.AddRange(reasons.Select(reason => "• " + reason));
            }
            if (_outcome.Result?.Notice is { } notice) lines.Add(notice);
            var protocol = _outcome.Protocol;
            for (var index = 0; index < protocol.Count; index++)
            {
                var update = protocol[index];
                if (update.Kind == CutProgressKind.Progress)
                {
                    if (index + 1 < protocol.Count && protocol[index + 1] is
                        { Kind: CutProgressKind.Progress } next && next.Message == update.Message)
                        continue;
                    if (update.Percentage is double percentage && percentage is >= 0 and <= 100)
                    {
                        lines.Add($"{update.Message} ({percentage:0.#} %)");
                        continue;
                    }
                }
                lines.Add(update.Message);
            }
        }
        if (previousProtocol is not null)
        {
            lines.Add("");
            lines.Add("Vorheriger Versuch:");
            lines.Add(previousProtocol);
        }
        if (includeRevisionParent && RevisionParent is { } predecessor)
        {
            lines.Add("");
            lines.Add("Vorgängerauftrag:");
            lines.Add(predecessor.DescribeProtocol());
        }
        return string.Join(Environment.NewLine, lines);
    }
}
