using System.Collections.ObjectModel;
using System.ComponentModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using Microsoft.Win32;

namespace CutAssistantNext.App.Dialogs;

internal partial class AutoBatchSelectionWindow : GeometryWindow
{
    private readonly Func<string, CancellationToken, Task<AutoBatchCandidate>> _search;
    private readonly Func<AutoBatchCandidate, CutlistResultRow, CancellationToken, Task> _enqueue;
    private readonly Func<string, bool> _alreadyQueued;
    private readonly CancellationToken _ownerToken;
    private CancellationTokenSource? _preparationCancellation;
    private Task? _operation;
    private bool _busy;
    private bool _exitRequested;
    private bool _closed;
    private bool _addingFiles;
    private CutlistSearchResultsViewModel? _observedModel;

    internal AutoBatchSelectionWindow(Func<string, CancellationToken, Task<AutoBatchCandidate>> search,
        Func<AutoBatchCandidate, CutlistResultRow, CancellationToken, Task> enqueue,
        Func<string, bool> alreadyQueued, CancellationToken ownerToken = default, WindowSettingsStore? geometryStore = null)
    {
        _search = search;
        _enqueue = enqueue;
        _alreadyQueued = alreadyQueued;
        _ownerToken = ownerToken;
        CustomGeometryStore = geometryStore;
        InitializeComponent();
        FilmGrid.ItemsSource = Rows;
        RefreshActions();
    }

    internal ObservableCollection<AutoBatchSelectionRow> Rows { get; } = [];
    internal bool HasActivePreparation => _busy;
    internal AutoBatchSelectionRow? SelectedFilm => FilmGrid.SelectedItem as AutoBatchSelectionRow;

    internal void PickFiles()
    {
        if (_busy || _exitRequested || _closed) return;
        try
        {
            var picker = new OpenFileDialog
            {
                Title = "Auto-Batch-CAN – Videodateien auswählen",
                InitialDirectory = VideoFolderPathResolver.Resolve(new VideoFolderSettingsStore().Load().OriginalVideosDirectory),
                Filter = "Videodateien (*.mp4;*.avi;*.mkv;*.mov;*.ts;*.m2ts;*.mpg;*.mpeg;*.wmv;*.webm)|*.mp4;*.avi;*.mkv;*.mov;*.ts;*.m2ts;*.mpg;*.mpeg;*.wmv;*.webm",
                CheckFileExists = true,
                Multiselect = true
            };
            if (picker.ShowDialog(this) == true) AddFiles(picker.FileNames);
        }
        catch (Exception error) { ActionHint.Text = error.Message; }
    }

    internal void AddFiles(IEnumerable<string> paths)
    {
        if (_busy || _exitRequested || _closed) return;
        _addingFiles = true;
        try
        {
            foreach (var path in paths)
            {
                var full = Path.GetFullPath(path);
                if (Rows.Any(row => StringComparer.OrdinalIgnoreCase.Equals(row.SourcePath, full))) continue;
                Rows.Add(new(full, _alreadyQueued(full)));
            }
        }
        finally { _addingFiles = false; }
        // Never move the current selection when more films are added.
        if (FilmGrid.SelectedItem is null && Rows.Count > 0) FilmGrid.SelectedIndex = 0;
        RefreshActions();
    }

    private void AddFiles_Click(object sender, RoutedEventArgs e) => PickFiles();

    private async void FilmSelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (_addingFiles) return;
        ShowCandidate();
        if (SelectedFilm is { CanSearch: true, Candidate: null } && !_busy)
            await SearchSelectedAsync();
    }

    private void ShowCandidate()
    {
        if (_observedModel is not null) _observedModel.PropertyChanged -= ModelChanged;
        var candidate = SelectedFilm?.Candidate;
        _observedModel = candidate?.Model;
        CutlistPanel.DataContext = candidate;
        if (_observedModel is not null) _observedModel.PropertyChanged += ModelChanged;
        RefreshActions();
    }

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CutlistSearchResultsViewModel.CanLoad))
            RefreshActions();
    }

    private void CutlistSelectionChanged(object sender, SelectionChangedEventArgs e) => RefreshActions();

    private void ClearSelection_Click(object sender, RoutedEventArgs e) => ClearCutlistSelection();

    internal void ClearCutlistSelection()
    {
        if (_busy || SelectedFilm is not { CanSearch: true, Candidate: { } candidate } row) return;
        ResultsGrid.SelectedItem = null;
        candidate.Model.SelectedResult = null;
        row.SetStatus("Keine Cutlist ausgewählt – erneute Auswahl möglich");
        RefreshActions();
    }

    private async void Search_Click(object sender, RoutedEventArgs e) => await SearchSelectedAsync();
    private async void Enqueue_Click(object sender, RoutedEventArgs e) => await EnqueueSelectedAsync();

    internal Task SearchSelectedAsync()
    {
        if (_busy || _exitRequested || SelectedFilm is not { CanSearch: true } row) return Task.CompletedTask;
        if (_alreadyQueued(row.SourcePath))
        {
            row.MarkQueued();
            RefreshActions();
            return Task.CompletedTask;
        }
        return RunOperationAsync(row, "Cutlists werden gesucht …", async token =>
        {
            row.SetCandidate(null);
            ShowCandidate();
            var candidate = await _search(row.SourcePath, token);
            token.ThrowIfCancellationRequested();
            row.SetCandidate(candidate);
            row.SetStatus(candidate.Model.Results.Any(result => result.CanLoad)
                ? "Cutlist auswählen"
                : "Keine passende Cutlist gefunden. " + candidate.Model.Summary);
            ShowCandidate();
        });
    }

    internal Task EnqueueSelectedAsync()
    {
        if (_busy || _exitRequested || SelectedFilm is not { CanEnqueue: true, Candidate: { } candidate } row ||
            candidate.Model.SelectedResult is not { } selected) return Task.CompletedTask;
        if (_alreadyQueued(row.SourcePath))
        {
            row.MarkQueued();
            RefreshActions();
            return Task.CompletedTask;
        }
        return RunOperationAsync(row, "Auftrag wird vorbereitet …", async token =>
        {
            // The chosen film and Cutlist are fixed for the duration of preparation.
            // No CutRequest is issued by this window until the explicit submit.
            await _enqueue(candidate, selected, token);
            row.MarkQueued();
        });
    }

    private async Task RunOperationAsync(AutoBatchSelectionRow row, string status, Func<CancellationToken, Task> action)
    {
        _busy = true;
        using var cancellation = CancellationTokenSource.CreateLinkedTokenSource(_ownerToken);
        _preparationCancellation = cancellation;
        row.SetStatus(status);
        RefreshActions();
        try
        {
            _operation = PerformAsync();
            await _operation;
        }
        finally
        {
            _busy = false;
            _preparationCancellation = null;
            _operation = null;
            RefreshActions();
            if (_exitRequested && !_closed) _ = Dispatcher.BeginInvoke(new Action(() => { if (!_closed) Close(); }));
        }

        async Task PerformAsync()
        {
            try { await action(cancellation.Token); }
            catch (AutoBatchSourceExcludedException error) { row.MarkExcluded(error.Message); }
            catch (AutoBatchAlreadyQueuedException) { row.MarkQueued(); }
            catch (OperationCanceledException) when (cancellation.IsCancellationRequested)
            { row.SetStatus("Vorbereitung abgebrochen – erneut auswählen möglich"); }
            catch (Exception error) { row.SetStatus("Nicht eingereiht: " + error.Message); }
        }
    }

    private void RefreshActions()
    {
        if (_closed || FilmGrid is null || SearchButton is null || InBatchButton is null) return;
        var row = SelectedFilm;
        FilmGrid.IsEnabled = !_busy && !_exitRequested;
        AddFilesButton.IsEnabled = !_busy && !_exitRequested;
        SearchButton.IsEnabled = !_busy && !_exitRequested && row?.CanSearch == true;
        CutlistPanel.IsEnabled = !_busy && !_exitRequested && row?.CanSearch == true;
        ClearSelectionButton.IsEnabled = !_busy && !_exitRequested && row?.CanEnqueue == true;
        InBatchButton.IsEnabled = !_busy && !_exitRequested && row?.CanEnqueue == true;
        ActionHint.Text = row?.IsQueued == true ? "Der Auftrag bleibt in Batch-CAN. Wähle einen weiteren Film."
            : row is null ? "Videodateien hinzufügen." : row.Status;
    }

    private void ResultsGrid_Sorting(object sender, DataGridSortingEventArgs e)
    {
        if (SelectedFilm?.Candidate?.ResultsView is not { } view) return;
        e.Handled = true;
        var direction = e.Column.SortDirection == ListSortDirection.Ascending
            ? ListSortDirection.Descending : ListSortDirection.Ascending;
        using (view.DeferRefresh())
        {
            view.SortDescriptions.Clear();
            view.SortDescriptions.Add(new SortDescription(nameof(CutlistResultRow.SourceOrder), ListSortDirection.Ascending));
            view.SortDescriptions.Add(new SortDescription(e.Column.SortMemberPath, direction));
            view.SortDescriptions.Add(new SortDescription(nameof(CutlistResultRow.ServerOrder), ListSortDirection.Descending));
        }
        foreach (var column in ResultsGrid.Columns) column.SortDirection = null;
        e.Column.SortDirection = direction;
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
        if (_observedModel is not null) _observedModel.PropertyChanged -= ModelChanged;
        base.OnClosed(e);
    }

    internal async Task CloseFromOwnerAsync()
    {
        if (_closed) return;
        _exitRequested = true;
        CancelPreparation();
        if (_operation is { } operation) await operation;
        if (!_closed && !_busy) Close();
        // If the busy continuation has not yet run, RunOperationAsync closes the window.
    }
}