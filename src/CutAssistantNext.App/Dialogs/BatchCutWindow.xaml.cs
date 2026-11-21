using System.Collections.Concurrent;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Cutting;
using Microsoft.Win32;

namespace CutAssistantNext.App.Dialogs;

public partial class BatchCutWindow : Window
{
    private readonly List<BatchCutRow> _rows = [];
    private readonly ObservableCollection<BatchCutRow>[] _columns = [[], [], [], []];
    private readonly Func<bool> _canStart;
    private readonly Func<CutCompletionViewModel, int, Task>? _review;
    private ListBox[] _boxes = [];
    private BatchCutRow? _selected;
    private bool _changingSelection;
    private bool _reviewInProgress;
    private CancellationTokenSource? _cancellation;
    private Task _run = Task.CompletedTask;
    private bool _closingFromOwner;
    private string? _runError;
    private (int Number, int Total, BatchCutRow Row)? _activeJob;
    private BatchRunStatus? _publishedStatus;

    internal event Action<BatchRunStatus?>? RunningStatusChanged;

    internal BatchCutWindow(Func<bool> canStart, Func<CutCompletionViewModel, int, Task>? review = null)
    {
        _canStart = canStart;
        _review = review;
        InitializeComponent();
        _boxes = [CutJobs, ReviewJobs, DecisionJobs, FailedJobs];
        for (var index = 0; index < _boxes.Length; index++)
            _boxes[index].ItemsSource = _columns[index];
        Refresh();
    }

    internal bool IsRunning => _cancellation is not null;
    internal bool HasOpenJobs => _rows.Count > 0;

    internal void Enqueue(BatchCutJob job, Func<IProgress<CutProgressUpdate>, ICutEngine> createEngine,
        BatchCutDecision? initialDecision = null)
    {
        if (_closingFromOwner || IsRunning)
            throw new InvalidOperationException("Bitte warte, bis der laufende Batch beendet ist.");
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
            var queue = new SerialBatchCutQueue((job, progress) => rowsByJob[job].CreateEngine(progress));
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

    internal async Task CloseFromOwnerAsync()
    {
        _closingFromOwner = true;
        CancelRun();
        await _run;
        Close();
    }

    protected override void OnClosing(CancelEventArgs e)
    {
        base.OnClosing(e);
        if (_closingFromOwner) return;
        e.Cancel = true;
        Dispatcher.BeginInvoke(new Action(() =>
        {
            if (!_closingFromOwner && IsVisible) Hide();
        }));
    }

    private void StartQueueButton_Click(object sender, RoutedEventArgs e) => _ = StartWaitingAsync();
    private void CancelQueueButton_Click(object sender, RoutedEventArgs e) => CancelRun();
    private void CloseButton_Click(object sender, RoutedEventArgs e) => Hide();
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
        if (!IsRunning && _selected is { State: not BatchCutStatus.Succeeded } row) RemoveRow(row);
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
        if (row.Result is not { } result || !_rows.Contains(row) || !File.Exists(result.OutputFilePath) || !confirm())
            return false;
        RemoveRow(row);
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

    private void RetryButton_Click(object sender, RoutedEventArgs e)
    {
        if (_selected is { CanRetry: true } row)
            TryRequeue(row, row.Job);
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
                sourceFilePath: old.SourceFilePath, workingDirectory: work);
            TryRequeue(row, row.Job with { Request = request });
        }
        catch (Exception error) { QueueStatus.Text = error.Message; }
    }

    private void TryRequeue(BatchCutRow row, BatchCutJob job)
    {
        if (IsRunning || !_rows.Contains(row)) return;
        if (_rows.Any(other => other != row && other.State == BatchCutStatus.NotStarted &&
            StringComparer.OrdinalIgnoreCase.Equals(other.Job.Request.OutputFilePath, job.Request.OutputFilePath)))
        {
            QueueStatus.Text = "Ein anderer Auftrag verwendet bereits dieses Ausgabeziel.";
            return;
        }
        var previousProtocol = row.DescribeProtocol();
        RemoveRow(row);
        AddRow(new(job, row.CreateEngine, previousProtocol));
    }

    private void Refresh()
    {
        if (StartQueueButton is null) return;
        var waiting = _rows.Count(row => row.State == BatchCutStatus.NotStarted);
        StartQueueButton.IsEnabled = !IsRunning && waiting > 0;
        RemoveButton.IsEnabled = !IsRunning && _selected is { State: not BatchCutStatus.Succeeded };
        CancelQueueButton.IsEnabled = _cancellation is { IsCancellationRequested: false };
        CopyButton.IsEnabled = _selected is not null;
        ReviewButton.IsEnabled = !_reviewInProgress && _selected?.Result is not null && _review is not null;
        ApproveButton.IsEnabled = !_reviewInProgress && _selected?.Result is not null;
        ReviewActions.Visibility = _selected?.Result is not null ? Visibility.Visible : Visibility.Collapsed;
        RetryButton.IsEnabled = !IsRunning && _selected is { CanRetry: true };
        RetargetButton.IsEnabled = !IsRunning && _selected is { Decision.CanChooseDifferentOutput: true };
        QueueStatus.Text = _cancellation is { IsCancellationRequested: true } ? "Batch wird abgebrochen …"
            : IsRunning ? "Batch läuft …"
            : _runError is not null ? _runError
            : _rows.Count == 0 ? "Die Warteschlange ist leer."
            : $"Wartend: {waiting} | Prüfen: {_rows.Count(row => row.State == BatchCutStatus.Succeeded)}"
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

internal sealed class BatchCutRow(BatchCutJob job, Func<IProgress<CutProgressUpdate>, ICutEngine> createEngine,
    string? previousProtocol = null)
    : INotifyPropertyChanged
{
    private BatchCutOutcome? _outcome;
    private string _runningStatus = "Läuft …";
    private string? _latestPhase;

    internal BatchCutJob Job { get; } = job;
    internal Func<IProgress<CutProgressUpdate>, ICutEngine> CreateEngine { get; } = createEngine;
    internal BatchCutStatus State { get; private set; }
    internal CutResult? Result => _outcome?.Result;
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
        BatchCutStatus.Succeeded => "Schnitt fertig – persönliche Prüfung ausstehend",
        BatchCutStatus.DecisionRequired => "Entscheidung erforderlich",
        BatchCutStatus.Failed => "Fehlgeschlagen",
        BatchCutStatus.Cancelled => "Vom Anwender abgebrochen",
        _ => "Nicht gestartet",
    };

    public event PropertyChangedEventHandler? PropertyChanged;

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
