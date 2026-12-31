using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;

namespace CutAssistantNext.App.Dialogs;

internal partial class AutoBatchSelectionWindow : GeometryWindow
{
    private readonly Func<string, CancellationToken, Task<AutoBatchCandidate>> _search;
    private readonly Func<AutoBatchCandidate, CutlistResultRow, CancellationToken, Task> _enqueue;
    private readonly Func<string?> _sourceFolder;
    private readonly BatchCutWindow _batch;
    private readonly Func<AutoBatchCandidate, CancellationToken, CutlistResultRow?> _choose;
    private readonly CancellationTokenSource _lifetime;
    private readonly DispatcherTimer _folderTimer = new() { Interval = TimeSpan.FromSeconds(2) };
    private CancellationTokenSource? _preparationCancellation;
    private Task? _operation;
    private bool _busy;
    private bool _scanning;
    private bool _folderAvailable;
    private bool _exitRequested;
    private bool _closed;
    private string[] _waiting = [];
    private bool _showingRunning;

    internal AutoBatchSelectionWindow(Func<string, CancellationToken, Task<AutoBatchCandidate>> search,
        Func<AutoBatchCandidate, CutlistResultRow, CancellationToken, Task> enqueue,
        BatchCutWindow batch, Func<string?> sourceFolder, CancellationToken ownerToken = default,
        WindowSettingsStore? geometryStore = null,
        Func<AutoBatchCandidate, CancellationToken, CutlistResultRow?>? choose = null)
    {
        _search = search;
        _enqueue = enqueue;
        _batch = batch;
        _sourceFolder = sourceFolder;
        _choose = choose ?? ChooseCutlist;
        _lifetime = CancellationTokenSource.CreateLinkedTokenSource(ownerToken);
        CustomGeometryStore = geometryStore;
        InitializeComponent();
        var view = (ListCollectionView)CollectionViewSource.GetDefaultView(Rows);
        view.SortDescriptions.Add(new(nameof(AutoBatchSelectionRow.LastWriteTimeUtc), ListSortDirection.Descending));
        view.IsLiveSorting = true;
        FilmGrid.ItemsSource = view;
        ModifiedDateColumn.SortDirection = ListSortDirection.Descending;
        _batch.RunningStatusChanged += RunningStatusChanged;
        _batch.SelectionOverviewChanged += RefreshOverview;
        _folderTimer.Tick += async (_, _) => await RefreshFolderAsync();
        Loaded += async (_, _) =>
        {
            _folderTimer.Start();
            await RefreshFolderAsync();
        };
        RefreshOverview();
    }

    internal ObservableCollection<AutoBatchSelectionRow> Rows { get; } = [];
    internal bool HasActivePreparation => _busy;
    internal AutoBatchSelectionRow? SelectedFilm => FilmGrid.SelectedItem as AutoBatchSelectionRow;

    internal async Task RefreshFolderAsync()
    {
        if (_scanning || _busy || _exitRequested || _closed) return;
        _scanning = true;
        var token = _lifetime.Token;
        try
        {
            // Directory enumeration and settings-file reads must not block the UI,
            // particularly when the configured source is on a network drive.
            var snapshot = await Task.Run(() => AutoBatchFolderScan.Read(_sourceFolder(), token), token);
            if (_closed || _exitRequested || _busy || token.IsCancellationRequested) return;
            _folderAvailable = snapshot.Error is null;
            var hint = snapshot.Error ?? $"{snapshot.Directory} · {snapshot.Files.Count} Videodateien";
            if (FolderHint.Text != hint) FolderHint.Text = hint;
            if (!_folderAvailable) return; // Keep existing rows on a transient directory error.

            var paths = snapshot.Files.Select(file => file.Path).ToHashSet(StringComparer.OrdinalIgnoreCase);
            var known = Rows.ToDictionary(row => row.SourcePath, StringComparer.OrdinalIgnoreCase);
            var removed = Rows.Where(row => !paths.Contains(row.SourcePath)).ToArray();
            var changed = removed.Length != 0 || snapshot.Files.Any(file =>
                !known.TryGetValue(file.Path, out var row) || row.LastWriteTimeUtc != file.LastWriteTimeUtc);
            if (changed)
            {
                // Preserve the first visible film when scrolled away from the top.
                // At the top, keep the newest files visible. The collection view
                // retains the user's sort and the existing selected row objects.
                var scroll = FilmGrid.Template?.FindName("DG_ScrollViewer", FilmGrid) as ScrollViewer;
                var offset = scroll?.VerticalOffset ?? 0;
                var first = (int)offset;
                var anchor = offset > 0 && first < FilmGrid.Items.Count ? FilmGrid.Items[first] : null;
                foreach (var row in removed) Rows.Remove(row);
                foreach (var file in snapshot.Files)
                {
                    if (known.TryGetValue(file.Path, out var row)) row.UpdateLastWriteTime(file.LastWriteTimeUtc);
                    else Rows.Add(new(file));
                }
                if (scroll is not null)
                {
                    await Dispatcher.InvokeAsync(() =>
                    {
                        if (_closed || _exitRequested) return;
                        var index = anchor is null ? -1 : FilmGrid.Items.IndexOf(anchor);
                        scroll.ScrollToVerticalOffset(index >= 0 ? index + offset - first : offset);
                    }, DispatcherPriority.Loaded);
                }
            }
            if (_closed || _exitRequested) return;
            RefreshOverview();
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { }
        catch (Exception error)
        {
            if (_closed || _exitRequested) return;
            _folderAvailable = false;
            FolderHint.Text = "Quellordner derzeit nicht verfügbar: " + error.Message;
        }
        finally
        {
            _scanning = false;
            RefreshActions();
        }
    }

    private void RunningStatusChanged(BatchRunStatus? status)
    {
        if (_closed || _showingRunning == (status is not null)) return;
        _showingRunning = status is not null;
        AutoRunBanner.UpdateStatus(status);
        IdleStatus.Visibility = status is null ? Visibility.Visible : Visibility.Collapsed;
    }

    private void RefreshOverview()
    {
        if (_closed) return;
        var snapshot = _batch.GetSelectionOverview();
        RunningStatusChanged(snapshot.Running);
        var waiting = snapshot.Jobs.Where(job => job.Waiting)
            .Select(job => $"{job.OutputName} · {job.EngineName}").ToArray();
        if (!_waiting.SequenceEqual(waiting))
        {
            _waiting = waiting;
            WaitingJobs.ItemsSource = waiting;
            WaitingHeading.Text = $"Wartende Aufträge: {waiting.Length}";
        }
        var bySource = snapshot.Jobs.GroupBy(job => job.Source, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.Last(), StringComparer.OrdinalIgnoreCase);
        foreach (var row in Rows)
            if (bySource.TryGetValue(row.SourcePath, out var job))
                row.UpdateBatchStatus(job.Waiting ? "Eingereiht – wartet" : job.Running ? "Läuft" : job.Status, job.Tone);
        RefreshActions();
    }

    private void FilmSelectionChanged(object sender, SelectionChangedEventArgs e) => RefreshActions();

    private async void FilmDoubleClick(object sender, MouseButtonEventArgs e)
    {
        if (e.OriginalSource is DependencyObject source &&
            ItemsControl.ContainerFromElement(FilmGrid, source) is DataGridRow)
            await SelectCutlistAsync();
    }

    private async void SelectCutlist_Click(object sender, RoutedEventArgs e) => await SelectCutlistAsync();

    internal Task SelectCutlistAsync()
    {
        if (_busy || _exitRequested || _closed || !_folderAvailable ||
            SelectedFilm is not { CanSearch: true } row) return Task.CompletedTask;
        if (_batch.HasSourceJob(row.SourcePath))
        {
            row.MarkQueued();
            RefreshOverview();
            return Task.CompletedTask;
        }

        return RunOperationAsync(row, async token =>
        {
            row.SetStatus("Cutlists werden gesucht …");
            RefreshActions();
            var candidate = await _search(row.SourcePath, token);
            token.ThrowIfCancellationRequested();
            if (!candidate.Model.Results.Any(result => result.CanLoad))
            {
                row.SetStatus("Keine passende Cutlist gefunden. " + candidate.Model.Summary);
                return;
            }

            row.SetStatus("Cutlist auswählen");
            RefreshActions();
            var selected = _choose(candidate, token);
            token.ThrowIfCancellationRequested();
            if (selected is null)
            {
                row.SetStatus("Keine Cutlist ausgewählt – erneute Auswahl möglich");
                return;
            }
            if (!selected.CanLoad || !candidate.Model.Results.Contains(selected))
                throw new InvalidOperationException("Bitte eine passende Cutlist auswählen.");

            row.SetStatus("Auftrag wird vorbereitet …");
            RefreshActions();
            // The chosen film and Cutlist are fixed for the duration of preparation.
            // Neither directory discovery nor opening the dialog submits an order.
            await _enqueue(candidate, selected, token);
            row.MarkQueued(selected);
            RefreshOverview();
        });
    }

    private CutlistResultRow? ChooseCutlist(AutoBatchCandidate candidate, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var dialog = new CutlistSearchResultsDialog(candidate.Model, forAutoBatch: true) { Owner = this };
        using var cancellation = token.Register(() =>
            _ = Dispatcher.BeginInvoke(new Action(() => { if (dialog.IsVisible) dialog.Close(); })));
        return dialog.ShowDialog() == true ? dialog.SelectedResult : null;
    }

    private Task RunOperationAsync(AutoBatchSelectionRow row, Func<CancellationToken, Task> action)
    {
        _busy = true;
        var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_lifetime.Token);
        _preparationCancellation = cancellation;
        RefreshActions();
        return _operation = PerformAsync();

        async Task PerformAsync()
        {
            // Establish the tracked operation before entering a modal selection dialog.
            await Task.Yield();
            if (_exitRequested) cancellation.Cancel();
            try
            {
                cancellation.Token.ThrowIfCancellationRequested();
                await action(cancellation.Token);
            }
            catch (AutoBatchSourceExcludedException error) { row.MarkExcluded(error.Message); }
            catch (AutoBatchAlreadyQueuedException) { row.MarkQueued(); RefreshOverview(); }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            { row.SetStatus("Vorbereitung abgebrochen – erneut auswählen möglich"); }
            catch (Exception error) { row.SetStatus("Nicht eingereiht: " + error.Message); }
            finally
            {
                _busy = false;
                _preparationCancellation = null;
                cancellation.Dispose();
                _operation = null;
                RefreshActions();
                if (_exitRequested && !_closed)
                    _ = Dispatcher.BeginInvoke(new Action(() => { if (!_closed) Close(); }));
            }
        }
    }

    private void RefreshActions()
    {
        if (_closed || FilmGrid is null || SelectCutlistButton is null) return;
        var row = SelectedFilm;
        FilmGrid.IsEnabled = !_busy && !_exitRequested;
        SelectCutlistButton.IsEnabled = !_busy && !_exitRequested && _folderAvailable && row?.CanSearch == true;
        var hint = row?.IsQueued == true ? "Der Auftrag bleibt in Batch-CAN. Wähle einen weiteren Film."
            : row is null ? "Wähle einen Film aus der Tabelle." : row.Status;
        if (ActionHint.Text != hint) ActionHint.Text = hint;
    }

    internal void CancelPreparation() => _preparationCancellation?.Cancel();
    private void Exit_Click(object sender, RoutedEventArgs e) => Close();

    protected override void OnClosing(CancelEventArgs e)
    {
        if (_busy)
        {
            _exitRequested = true;
            CancelPreparation();
            e.Cancel = true;
            RefreshActions();
        }
        base.OnClosing(e);
    }

    protected override void OnClosed(EventArgs e)
    {
        _closed = true;
        _folderTimer.Stop();
        _lifetime.Cancel();
        _lifetime.Dispose();
        _batch.RunningStatusChanged -= RunningStatusChanged;
        _batch.SelectionOverviewChanged -= RefreshOverview;
        base.OnClosed(e);
    }

    internal async Task CloseFromOwnerAsync()
    {
        if (_closed) return;
        _exitRequested = true;
        CancelPreparation();
        if (_operation is { } operation) await operation;
        if (!_closed) Close();
    }
}
