using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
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
    private readonly ObservableCollection<BatchCutRow>[] _columns = [[], [], [], []];
    private readonly Func<bool> _canStart;
    private readonly Func<CutCompletionViewModel, int, Task>? _review;
    private readonly Func<BatchCutlistUpload, Task<CutlistUploadResult>>? _upload;
    private readonly Func<string, bool> _wasUploaded;
    private readonly HashSet<string> _uploadedInThisWindow = [];
    private readonly HashSet<string> _resolvedRatings = [];
    private readonly Func<UsedCutlistRatingContext, Task<bool>>? _rate;
    private readonly Func<Func<BatchCutJob, IProgress<CutProgressUpdate>, ICutEngine>>? _captureEngines;
    private ListBox[] _boxes = [];
    private BatchCutRow? _selected;
    private bool _changingSelection;
    private bool _reviewInProgress;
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

    internal event Action<BatchRunStatus?>? RunningStatusChanged;
    internal event Action<BatchCompletionNotice?>? CompletionChanged;
    internal BatchCompletionNotice? CompletionNotice { get; private set; }

    internal BatchCutWindow(Func<bool> canStart, Func<CutCompletionViewModel, int, Task>? review = null,
        Func<BatchCutlistUpload, Task<CutlistUploadResult>>? upload = null, Func<string, bool>? wasUploaded = null,
        Func<UsedCutlistRatingContext, Task<bool>>? rate = null,
        Func<Func<BatchCutJob, IProgress<CutProgressUpdate>, ICutEngine>>? captureEngines = null,
        WindowSettingsStore? geometryStore = null)
    {
        _canStart = canStart;
        CustomGeometryStore = geometryStore;
        _review = review;
        _upload = upload;
        _wasUploaded = wasUploaded ?? (_ => false);
        _rate = rate;
        _captureEngines = captureEngines;
        InitializeComponent();
        _boxes = [CutJobs, ReviewJobs, DecisionJobs, FailedJobs];
        for (var index = 0; index < _boxes.Length; index++)
            _boxes[index].ItemsSource = _columns[index];
        Refresh();
    }

    internal bool IsRunning => _cancellation is not null;
    internal bool HasOpenJobs => _uploadInProgress || _ratingInProgress ||
        _rows.Any(row => !row.IsApproved || UploadPending(row) || RatingPending(row));

    internal bool OwnsRating(string key) =>
        _resolvedRatings.Contains(key) || _rows.Any(row => row.Job.CutlistRating?.Source.Key == key);

    internal void Enqueue(BatchCutJob job, Func<IProgress<CutProgressUpdate>, ICutEngine>? createEngine = null,
        BatchCutDecision? initialDecision = null)
    {
        if (_closingFromOwner || IsRunning)
            throw new InvalidOperationException("Bitte warte, bis der laufende Batch beendet ist.");
        if (createEngine is null && _captureEngines is null)
            throw new InvalidOperationException("Keine Schnittmotor-Konfiguration verfügbar.");
        if (_rows.Any(row => row.State == BatchCutStatus.NotStarted &&
            StringComparer.OrdinalIgnoreCase.Equals(row.Job.Request.OutputFilePath, job.Request.OutputFilePath)))
            throw new IOException("Ein wartender Auftrag nutzt bereits diese Ausgabedatei. Bitte wähle einen anderen Namen.");

        var row = new BatchCutRow(job, createEngine);
        if (initialDecision is not null)
            row.Apply(new(0, BatchCutStatus.DecisionRequired, Outcome:
                new(job, BatchCutStatus.DecisionRequired, null, null, [], initialDecision)));
        AddRow(row);
    }

    private void AddRow(BatchCutRow row)
    {
        _rows.Add(row);
        var column = Column(row.State);
        _columns[column].Add(row);
        _boxes[column].SelectedItem = row;
        _boxes[column].ScrollIntoView(row);
        Refresh();
    }

    internal Task StartWaitingAsync()
    {
        if (_closingFromOwner || IsRunning) return _run;
        if (!_canStart())
        {
            QueueStatus.Text = "Bitte beende zuerst den anderen Schnitt in CAN.";
            return Task.CompletedTask;
        }
        var pending = _rows.Where(row => row.State == BatchCutStatus.NotStarted).ToArray();
        if (pending.Length == 0) return Task.CompletedTask;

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
        var timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(160) };
        timer.Tick += (_, _) => ApplyUpdates();
        timer.Start();
        try
        {
            var rowsByJob = pending.ToDictionary(row => row.Job);
            var engines = pending.Any(row => row.CreateEngine is null) ? _captureEngines?.Invoke() : null;
            var queue = new SerialBatchCutQueue((job, progress) => rowsByJob[job].CreateEngine is { } create
                ? create(progress)
                : engines!(job, progress));
            await Task.Run(() => queue.RunAsync(pending.Select(row => row.Job), updates, cancellation.Token));
            ApplyUpdates();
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
            var selectedChanged = false;
            while (updates.Messages.TryDequeue(out var update))
            {
                var row = pending[update.JobNumber - 1];
                var before = Column(row.State);
                row.Apply(update);
                if (update.Status == BatchCutStatus.Running)
                    _activeJob = (update.JobNumber, pending.Length, row);
                var after = Column(row.State);
                selectedChanged |= ReferenceEquals(_selected, row);
                if (after == before) continue;
                var wasSelected = ReferenceEquals(_selected, row);
                _columns[before].Remove(row);
                _columns[after].Add(row);
                if (wasSelected) _boxes[after].SelectedItem = row;
            }
            RefreshRunBanner();
            if (selectedChanged) Refresh();
        }
    }

    internal void CancelRun()
    {
        if (_cancellation is not { IsCancellationRequested: false } cancellation) return;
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
        _rows.Count(row => row.State == BatchCutStatus.Succeeded && !row.IsApproved),
        _rows.Count(row => row.State == BatchCutStatus.DecisionRequired),
        _rows.Count(row => row.State == BatchCutStatus.Failed),
        _rows.Count(row => row.State == BatchCutStatus.Cancelled),
        _rows.Count(row => row.State == BatchCutStatus.NotStarted),
        _runError,
        _rows.Count(row => row.IsApproved && (UploadPending(row) || RatingPending(row))));

    private void SetCompletionNotice(BatchCompletionNotice? notice)
    {
        if (notice == CompletionNotice) return;
        CompletionNotice = notice;
        CompletionChanged?.Invoke(notice);
    }

    internal async Task CloseFromOwnerAsync()
    {
        _closingFromOwner = true;
        CancelRun();
        await _run;
        await Task.WhenAll(_activeUpload, _activeRating);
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
            _selected = box.SelectedItem as BatchCutRow;
            foreach (var other in _boxes)
                if (other != box) other.SelectedItem = null;
        }
        finally { _changingSelection = false; }
        Refresh();
    }

    private void RemoveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!IsRunning && !_uploadInProgress && _selected is { } row &&
            row.State != BatchCutStatus.Succeeded)
            RemoveRow(row);
    }

    private void RemoveRow(BatchCutRow row)
    {
        _rows.Remove(row);
        _columns[Column(row.State)].Remove(row);
        Refresh();
    }

    private static int Column(BatchCutStatus state) => state switch
    {
        BatchCutStatus.Succeeded => 1,
        BatchCutStatus.DecisionRequired => 2,
        BatchCutStatus.Failed or BatchCutStatus.Cancelled => 3,
        _ => 0,
    };

    private void CopyButton_Click(object sender, RoutedEventArgs e)
    {
        try { Clipboard.SetText(ProtocolBox.Text); }
        catch (ExternalException) { QueueStatus.Text = "Die Zwischenablage ist belegt. Bitte erneut kopieren."; }
    }

    private async void ReviewButton_Click(object sender, RoutedEventArgs e)
    {
        if (_reviewInProgress || _review is null || _selected?.Result is not { } result) return;
        _reviewInProgress = true;
        Refresh();
        string? reviewError = null;
        try
        {
            await Task.Run(() => { using var stream = File.OpenRead(result.OutputFilePath); });
            if (!_closingFromOwner) await _review(new CutCompletionViewModel(result), 0);
        }
        catch (Exception error) { reviewError = "Schnittprüfung: " + error.Message; }
        finally
        {
            _reviewInProgress = false;
            if (!_closingFromOwner)
            {
                Refresh();
                if (reviewError is not null) QueueStatus.Text = reviewError;
            }
        }
    }

    internal bool ApproveReviewed(BatchCutRow row, Func<bool> confirm)
    {
        if (row.IsApproved || row.Result is not { } result || !_rows.Contains(row) ||
            !File.Exists(result.OutputFilePath) || !confirm())
            return false;
        row.MarkApproved();
        Refresh();
        return true;
    }

    private void ApproveButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is { } row && !ApproveReviewed(row, () =>
            MessageBox.Show(this, $"Ist „{row.OutputName}“ persönlich geprüft und freigegeben?",
                "Film freigeben", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes)
            && row.Result is { } result && !File.Exists(result.OutputFilePath))
            QueueStatus.Text = "Die geschnittene Datei ist nicht mehr erreichbar.";
    }

    private bool WasUploaded(string fingerprint) => _uploadedInThisWindow.Contains(fingerprint) || _wasUploaded(fingerprint);

    private bool UploadPending(BatchCutRow row) => _upload is not null && !row.UploadSkipped &&
        row.Job.OwnCutlistUpload is { } upload && !WasUploaded(upload.Fingerprint);

    private bool RatingPending(BatchCutRow row) => _rate is not null && row.Job.CutlistRating is { } context &&
        !_resolvedRatings.Contains(context.Source.Key);

    internal bool CanUploadReviewed(BatchCutRow? row) =>
        !_closingFromOwner && !_uploadInProgress && !_ratingInProgress &&
        row is { IsApproved: true } && _rows.Contains(row) && UploadPending(row);

    internal async Task<bool> UploadReviewedAsync(BatchCutRow row, Func<bool> confirm)
    {
        if (!CanUploadReviewed(row) || !confirm()) return false;
        var upload = row.Job.OwnCutlistUpload!;
        _uploadInProgress = true;
        row.UploadMessage = "Cutlist wird hochgeladen …";
        Refresh();
        try
        {
            var result = await _upload!(upload);
            _uploadedInThisWindow.Add(upload.Fingerprint);
            row.UploadMessage = $"Cutlist erfolgreich hochgeladen. Server-ID {result.CutlistId}.";
            return true;
        }
        catch (Exception error)
        {
            row.UploadMessage = "Upload fehlgeschlagen. Erneut versuchen. " + error.Message;
            return false;
        }
        finally
        {
            _uploadInProgress = false;
            if (!_closingFromOwner)
            {
                Refresh();
                if (WasUploaded(upload.Fingerprint) && row.UploadMessage is { } success)
                    QueueStatus.Text += " · " + success;
            }
        }
    }

    private async void UploadCutlist_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is not { Job.OwnCutlistUpload: { } upload } row) return;
        _activeUpload = UploadReviewedAsync(row, () =>
            MessageBox.Show(this,
                $"„{upload.FileName}“ für „{upload.OriginalFileName}“ auf den persönlichen Cutlist-Server hochladen?",
                "Cutlist hochladen", MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) == MessageBoxResult.Yes);
        await _activeUpload;
    }

    private void ContinueWithoutUpload_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is not { } row || !CanUploadReviewed(row)) return;
        row.UploadSkipped = true;
        row.UploadMessage = "Persönlich freigegeben. Ohne Cutlist-Upload abgeschlossen.";
        Refresh();
    }

    internal async Task<bool> RateReviewedAsync(BatchCutRow row)
    {
        if (!CanRateReviewed(row)) return false;
        var context = row.Job.CutlistRating!;
        _ratingInProgress = true;
        Refresh();
        try
        {
            if (!await _rate!(context)) return false;
            _resolvedRatings.Add(context.Source.Key);
            row.RatingMessage = "Bewertung abgeschlossen oder übersprungen.";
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
            if (!_closingFromOwner) Refresh();
        }
    }

    private bool CanRateReviewed(BatchCutRow? row) =>
        !_closingFromOwner && !_ratingInProgress && !_uploadInProgress &&
        row is { IsApproved: true } && _rows.Contains(row) && RatingPending(row);

    private async void RateCutlist_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is not { } row) return;
        _activeRating = RateReviewedAsync(row);
        await _activeRating;
    }

    private void RetryButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is { CanRetry: true } row)
            TryRequeue(row, row.Job with { AacRepairConsent = null });
    }

    private void ReencodeEac3Button_Click(object sender, RoutedEventArgs e)
    {
        if (IsRunning || _selected is not { Decision.CanAuthorizeEac3Reencode: true } row) return;
        if (MessageBox.Show(this, AudioRecoveryOffer.Eac3ReencodeNotice + "\n\nDiesen Auftrag erneut einreihen?",
            "E-AC-3-Neukodierung bestätigen", MessageBoxButton.YesNo, MessageBoxImage.Question,
            MessageBoxResult.No) != MessageBoxResult.Yes) return;
        TryRequeue(row, row.Job with { Request = row.Job.Request.WithEac3ReencodeConsent() });
    }

    internal bool RequeueAacRepair(BatchCutRow row, Func<BatchAacRepair, bool> confirm)
    {
        if (IsRunning || !_rows.Contains(row) || row.Decision?.AacRepair is not { } offer || !confirm(offer))
            return false;
        return TryRequeue(row, row.Job with { AacRepairConsent = offer.Evidence });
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
            if (target.Exists) throw new IOException("Dieses Ausgabeziel ist schon belegt.");
            var work = row.Job.UseOutputDirectoryForTemp ? Path.GetDirectoryName(target.FilePath) : old.WorkingDirectory;
            var request = new CutRequest(old.OriginalFilePath, target.FilePath, old.KeepSegments, old.FramesPerSecond,
                sourceFilePath: old.SourceFilePath, workingDirectory: work, allowEac3Reencode: old.AllowEac3Reencode);
            TryRequeue(row, row.Job with { Request = request, AacRepairConsent = null });
        }
        catch (Exception error) { QueueStatus.Text = error.Message; }
    }

    private bool TryRequeue(BatchCutRow row, BatchCutJob job)
    {
        if (IsRunning || !_rows.Contains(row)) return false;
        if (_rows.Any(other => other != row && other.State == BatchCutStatus.NotStarted &&
            StringComparer.OrdinalIgnoreCase.Equals(other.Job.Request.OutputFilePath, job.Request.OutputFilePath)))
        {
            QueueStatus.Text = "Ein anderer Auftrag verwendet bereits dieses Ausgabeziel.";
            return false;
        }
        var previousProtocol = row.DescribeProtocol();
        RemoveRow(row);
        AddRow(new(job, row.CreateEngine, previousProtocol));
        if (_captureEngines is not null) QueueStatus.Text += " · Gespeicherte Werkzeugpfade werden beim Batch-Start übernommen.";
        return true;
    }

    private void Refresh()
    {
        if (StartQueueButton is null) return;
        foreach (var completed in _columns[1].Where(row => row.IsApproved && !UploadPending(row) && !RatingPending(row)).ToArray())
            _columns[1].Remove(completed);
        if (CompletionNotice is not null) SetCompletionNotice(CreateCompletionNotice());
        var waiting = _rows.Count(row => row.State == BatchCutStatus.NotStarted);
        StartQueueButton.IsEnabled = !IsRunning && waiting > 0;
        RemoveButton.IsEnabled = !IsRunning && !_uploadInProgress && _selected is { } row &&
            row.State != BatchCutStatus.Succeeded;
        CancelQueueButton.IsEnabled = _cancellation is { IsCancellationRequested: false };
        CopyButton.IsEnabled = _selected is not null;
        ReviewButton.IsEnabled = !_reviewInProgress && _selected?.Result is not null && _review is not null;
        ApproveButton.IsEnabled = !_reviewInProgress && _selected is { Result: not null, IsApproved: false };
        ApproveButton.Visibility = _selected is { IsApproved: true } ? Visibility.Collapsed : Visibility.Visible;
        ReviewActions.Visibility = _selected?.Result is not null ? Visibility.Visible : Visibility.Collapsed;
        var canUpload = CanUploadReviewed(_selected);
        UploadCutlistButton.Visibility = canUpload ? Visibility.Visible : Visibility.Collapsed;
        ContinueWithoutUploadButton.Visibility = canUpload ? Visibility.Visible : Visibility.Collapsed;
        RateCutlistButton.Visibility = CanRateReviewed(_selected) ? Visibility.Visible : Visibility.Collapsed;
        UploadFeedback.Text = _selected?.RatingMessage ?? _selected?.UploadMessage ?? (_selected?.Job.OwnCutlistUpload is { } attached &&
            _selected.IsApproved && WasUploaded(attached.Fingerprint) ? "Cutlist bereits hochgeladen." : string.Empty);
        UploadFeedback.Visibility = string.IsNullOrWhiteSpace(UploadFeedback.Text) ? Visibility.Collapsed : Visibility.Visible;
        RetryButton.IsEnabled = !IsRunning && _selected is { CanRetry: true };
        var canAuthorizeEac3 = _selected is { Decision.CanAuthorizeEac3Reencode: true };
        ReencodeEac3Button.Visibility = canAuthorizeEac3 ? Visibility.Visible : Visibility.Collapsed;
        ReencodeEac3Button.IsEnabled = canAuthorizeEac3 && !IsRunning;
        var canRepairAac = _selected?.Decision?.AacRepair is not null;
        RepairAacButton.Visibility = canRepairAac ? Visibility.Visible : Visibility.Collapsed;
        RepairAacButton.IsEnabled = canRepairAac && !IsRunning;
        RetargetButton.IsEnabled = !IsRunning && _selected is { Decision.CanChooseDifferentOutput: true };
        QueueStatus.Text = _cancellation is { IsCancellationRequested: true } ? "Batch wird abgebrochen …"
            : IsRunning ? "Batch läuft …"
            : _runError is not null ? _runError
            : _rows.Count == 0 ? "Die Warteschlange ist leer."
            : $"Wartend: {waiting} | Prüfen: {_rows.Count(row => row.State == BatchCutStatus.Succeeded && !row.IsApproved)}"
                + $" | Freigegeben: {_rows.Count(row => row.IsApproved)}"
                + $" | Cutlist-Schritte offen: {_rows.Count(row => row.IsApproved && (UploadPending(row) || RatingPending(row)))}"
                + $" | Entscheidungen: {_rows.Count(row => row.State == BatchCutStatus.DecisionRequired)}"
                + $" | Fehler: {_rows.Count(row => row.State == BatchCutStatus.Failed)}"
                + $" | Abgebrochen: {_rows.Count(row => row.State == BatchCutStatus.Cancelled)}";
        RefreshProtocol();
    }

    private void RefreshProtocol()
    {
        var text = _selected is { } row
            ? row.DescribeProtocol()
            : "Wähle einen Auftrag aus.";
        if (ProtocolBox.Text != text) ProtocolBox.Text = text;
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

internal sealed class BatchCutRow(BatchCutJob job, Func<IProgress<CutProgressUpdate>, ICutEngine>? createEngine,
    string? previousProtocol = null)
    : INotifyPropertyChanged
{
    private BatchCutOutcome? _outcome;
    private string _runningStatus = "Läuft …";
    private string? _latestPhase;

    internal BatchCutJob Job { get; } = job;
    internal Func<IProgress<CutProgressUpdate>, ICutEngine>? CreateEngine { get; } = createEngine;
    internal BatchCutStatus State { get; private set; }
    internal CutResult? Result => _outcome?.Result;
    internal bool IsApproved { get; private set; }
    internal bool UploadSkipped { get; set; }
    internal string? RatingMessage { get; set; }
    internal string? UploadMessage { get; set; }
    internal BatchCutDecision? Decision => _outcome?.Decision;
    internal string? CurrentPhase => _latestPhase;
    internal double? CurrentPercentage { get; private set; }
    internal bool CanRetry => State is BatchCutStatus.Failed or BatchCutStatus.Cancelled || Decision is { CanChooseDifferentOutput: true };
    public string OutputName => Path.GetFileName(Job.Request.OutputFilePath);
    public string TargetDirectory => Path.GetDirectoryName(Job.Request.OutputFilePath)!;
    public string EngineName => Job.Engine == CutEngineKind.Mp4Box ? "MP4Box" : "otr-can";
    public string StatusText => State switch
    {
        BatchCutStatus.Running => _runningStatus,
        BatchCutStatus.Succeeded => IsApproved ? "Persönlich geprüft und freigegeben" : "Schnitt fertig – persönliche Prüfung ausstehend",
        BatchCutStatus.DecisionRequired => "Entscheidung erforderlich",
        BatchCutStatus.Failed => "Fehlgeschlagen",
        BatchCutStatus.Cancelled => "Vom Anwender abgebrochen",
        _ => "Nicht gestartet",
    };

    public event PropertyChangedEventHandler? PropertyChanged;

    internal void MarkApproved()
    {
        IsApproved = true;
        PropertyChanged?.Invoke(this, new(nameof(StatusText)));
    }

    internal void Apply(BatchCutUpdate update)
    {
        if (_outcome is not null) return;
        var previous = StatusText;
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
        if (StatusText != previous) PropertyChanged?.Invoke(this, new(nameof(StatusText)));
    }

    internal string DescribeProtocol()
    {
        var lines = new List<string>
        {
            $"Auftrag: {Job.Id}",
            $"Quelle: {Job.Request.OriginalFilePath}",
            $"Gespeicherte Cutlist: {Job.SavedCutlistPath ?? "–"}",
            $"Ausgabe: {Job.Request.OutputFilePath}",
            $"TEMP: {Job.Request.WorkingDirectory}",
            $"Status: {StatusText}",
            $"Schnittmodell: {(Job.EditingMode == CutEditingMode.Keep ? "Behalten" : "Entfernen")} · Behaltebereiche: {Job.Request.KeepSegments.Count}",
        };
        if (State == BatchCutStatus.Running && _latestPhase is not null)
            lines.Add("Arbeitsschritt: " + _latestPhase);
        if (!string.IsNullOrWhiteSpace(UploadMessage)) lines.Add(UploadMessage);
        if (!string.IsNullOrWhiteSpace(RatingMessage)) lines.Add(RatingMessage);
        if (_outcome is not null)
        {
            lines.Add("");
            if (_outcome.Error is { } error) lines.Add(error.ToString());
            if (Decision is { } decision)
            {
                lines.Add(decision.Diagnosis);
                lines.AddRange(decision.Options.Select(option => "• " + option));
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
        return string.Join(Environment.NewLine, lines);
    }
}
