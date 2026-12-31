using System.Globalization;
using System.ComponentModel;
using System.IO;
using System.Reflection;
using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Metadata;
using CutAssistantNext.Cutlists.Model;
using CutAssistantNext.Cutlists.Serialization;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Media.Playback;

namespace CutAssistantNext.App.Tests;

[Collection("WpfUi")]
public sealed class CutToolLayoutTests
{
    [Fact]
    public void AutoBatchStartsHiddenDrainsAppendedJobsAndRestartsWithoutManualStart() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-auto-batch-").FullName;
        var source = Path.Combine(root, "source.mp4");
        File.WriteAllText(source, "source");
        var window = new BatchCutWindow(() => true);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = new System.Collections.Concurrent.ConcurrentQueue<string>();
        var status = new List<bool>();
        window.RunningStatusChanged += value => status.Add(value is not null);
        BatchCutJob Make(string name, bool auto = true) => new(CutEngineKind.OtrCanLight,
            new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25))
            { IsAutoBatch = auto };
        ICutEngine Engine(string name, bool wait = false) => new BatchTestEngine(async (request, _, token) =>
        {
            calls.Enqueue(name);
            if (wait)
            {
                started.TrySetResult();
                await release.Task.WaitAsync(token);
            }
            File.WriteAllText(request.OutputFilePath, "cut");
        });
        try
        {
            var manual = Make("manual", false);
            var first = Make("first");
            var second = Make("second");
            var later = Make("later");
            window.Enqueue(manual, _ => Engine("manual"));
            var run = Dispatcher.CurrentDispatcher.Invoke(() => window.EnqueueAutoAsync(first, _ => Engine("first", true)));
            RunOnDispatcher(() => started.Task);
            Assert.True(window.IsRunning);
            Assert.False(window.IsVisible);
            Assert.Same(run, window.EnqueueAutoAsync(second, _ => Engine("second")));
            Assert.False(File.Exists(second.Request.OutputFilePath));
            release.TrySetResult();
            RunOnDispatcher(() => run);
            Assert.Equal(new[] { "first", "second" }, calls.ToArray());
            Assert.False(window.IsVisible);
            Assert.False(window.IsRunning);
            Assert.Equal(2, Get<ListBox>(window, "ReviewJobs").Items.Count);
            Assert.All(Get<ListBox>(window, "ReviewJobs").Items.Cast<BatchCutRow>(), row => Assert.False(row.IsApproved));
            Assert.Single(Get<ListBox>(window, "CutJobs").Items);
            Assert.False(File.Exists(manual.Request.OutputFilePath));
            Assert.Equal(1, status.Count(value => !value)); // no false idle state between the two cohorts
            RunOnDispatcher(() => window.EnqueueAutoAsync(later, _ => Engine("later")));
            Assert.Equal(new[] { "first", "second", "later" }, calls.ToArray());
            Assert.Equal(3, Get<ListBox>(window, "ReviewJobs").Items.Count);
            Assert.False(window.IsVisible);
            Assert.Equal(3, window.CompletionNotice!.Ready);
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.Equal(new[] { "first", "second", "later", "manual" }, calls.ToArray());
        }
        finally
        {
            release.TrySetResult();
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, true);
        }
    });

    [Fact]
    public void AutoBatchRealDecisionsAndFailuresDoNotStopOtherJobs() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-auto-batch-decisions-").FullName;
        var source = Path.Combine(root, "source.mp4");
        File.WriteAllText(source, "source");
        var window = new BatchCutWindow(() => true);
        var calls = 0;
        BatchCutJob Make(string name) => new(CutEngineKind.Mp4Box,
            new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25))
            { IsAutoBatch = true };
        try
        {
            Assert.False(window.HasOpenJobs);
            var collision = Make("occupied");
            File.WriteAllText(collision.Request.OutputFilePath, "keep");
            RunOnDispatcher(() => window.EnqueueAutoAsync(collision, _ => throw new InvalidOperationException("must not execute")));
            var broken = Make("broken");
            RunOnDispatcher(() => window.EnqueueAutoAsync(broken, _ => new BatchTestEngine((_, _, _) =>
                throw new IOException("Schnittfehler"))));
            var next = Make("next");
            RunOnDispatcher(() => window.EnqueueAutoAsync(next, _ => new BatchTestEngine((request, _, _) =>
            {
                calls++;
                File.WriteAllText(request.OutputFilePath, "cut");
                return Task.CompletedTask;
            })));
            Assert.Equal("keep", File.ReadAllText(collision.Request.OutputFilePath));
            Assert.Equal(1, calls);
            Assert.Equal(1, window.CompletionNotice!.Decisions);
            Assert.Equal(1, window.CompletionNotice.Failed);
            Assert.Equal(1, window.CompletionNotice.Ready);
            Assert.False(window.IsVisible);
            var failed = Assert.IsType<BatchCutRow>(Assert.Single(Get<ListBox>(window, "FailedJobs").Items));
            Assert.True(failed.CanRetry);
            Assert.Equal("Error", failed.StatusTone);
            AssertCounter(window, "Fehler: 1", "#B91C1C");
            AssertCounter(window, "Entscheidungen: 1", "#9A3412");
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, true);
        }
    });

    [Fact]
    public void AutoBatchCancelDoesNotRestartAppendedWaitingJobs() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-auto-batch-cancel-").FullName;
        var source = Path.Combine(root, "source.mp4");
        File.WriteAllText(source, "source");
        var window = new BatchCutWindow(() => true);
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var cancelled = 0;
        window.CancelRequested += () => cancelled++;
        BatchCutJob Make(string name) => new(CutEngineKind.Mp4Box,
            new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25))
            { IsAutoBatch = true };
        try
        {
            var first = Make("first");
            var second = Make("second");
            var run = Dispatcher.CurrentDispatcher.Invoke(() => window.EnqueueAutoAsync(first, _ => new BatchTestEngine(async (_, _, token) =>
            {
                entered.TrySetResult();
                await Task.Delay(Timeout.Infinite, token);
            })));
            RunOnDispatcher(() => entered.Task);
            Assert.Same(run, window.EnqueueAutoAsync(second, _ => throw new InvalidOperationException("must not execute")));
            window.CancelRun();
            RunOnDispatcher(() => run);
            Assert.Equal(1, cancelled);
            Assert.Equal(1, window.CompletionNotice!.Cancelled);
            Assert.Equal(1, window.CompletionNotice.Waiting);
            Assert.False(window.IsRunning);
            Assert.False(File.Exists(second.Request.OutputFilePath));
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, true);
        }
    });

    private static async Task<AutoBatchCandidate> SelectionCandidateAsync(string path, CancellationToken token, bool empty = false)
    {
        var media = new MediaAnalysisResult("mp4", null, new FileInfo(path).Length, TimeSpan.FromSeconds(10),
            [new(0, "h264", null, null, null, null, null, 25, null)], []);
        var model = new CutlistSearchResultsViewModel(Path.GetFileName(path), ["Ralf"]);
        var result = CutlistResultRow.FromServer(new CutlistSearchResult
        { Id = "123", Author = "Ralf", CutlistFileName = Path.GetFileName(path) + ".cutlist" }, "https://example.invalid/");
        await model.SearchAsync(_ => Task.FromResult(new CutlistSourceResult(empty ? [] : [result], "Server")),
            _ => Task.FromResult(new CutlistSourceResult([], "Lokal")), token);
        return new(path, BatchSourceIdentity.Read(path), media, model);
    }

    [Fact]
    public void AutoBatchSelectionStaysVisibleAndClosingDoesNotCancelRunningCuts() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-auto-selection-").FullName;
        var sourceDir = Directory.CreateDirectory(Path.Combine(root, "source")).FullName;
        var first = Path.Combine(sourceDir, "first.mp4");
        var second = Path.Combine(sourceDir, "second.mp4");
        File.WriteAllText(first, "one");
        File.WriteAllText(Path.Combine(sourceDir, "ignored.cutlist"), "cutlist");
        var batch = new BatchCutWindow(() => true);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        Task? run = null;
        var calls = 0;
        var searches = 0;
        var selection = new AutoBatchSelectionWindow((path, token) =>
            { searches++; return SelectionCandidateAsync(path, token); },
            (candidate, _, _) =>
            {
                calls++;
                var job = new BatchCutJob(CutEngineKind.OtrCanLight,
                    new CutRequest(candidate.Source, Path.Combine(root, Path.GetFileName(candidate.Source) + ".cut.mp4"),
                        [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25)) { IsAutoBatch = true };
                run = batch.EnqueueAutoAsync(job, _ => new BatchTestEngine(async (request, progress, token) =>
                {
                    progress?.Report(new(CutProgressKind.Progress, "Testschritt") { Percentage = 42 });
                    started.TrySetResult();
                    await release.Task.WaitAsync(token);
                    File.WriteAllText(request.OutputFilePath, "cut");
                }));
                return Task.CompletedTask;
            }, batch, () => sourceDir, geometryStore: new WindowSettingsStore(Path.Combine(root, "geometry.json")),
            choose: (candidate, _) =>
            {
                Assert.Single(candidate.Model.Results);
                Assert.True(candidate.Model.Results[0].IsFavoriteAuthor);
                return candidate.Model.Results[0];
            });
        try
        {
            selection.ShowActivated = false;
            selection.ShowInTaskbar = false;
            selection.Show();
            RunOnDispatcher(async () =>
            {
                async Task Until(Func<bool> condition)
                {
                    using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(6));
                    while (!condition()) await Task.Delay(50, timeout.Token);
                }

                await Until(() => selection.Rows.Count == 1);
                Assert.Equal(0, calls);
                Assert.Equal(0, searches);
                var row = selection.Rows[0];
                var grid = Get<DataGrid>(selection, "FilmGrid");
                grid.SelectedItem = row;
                Assert.Equal(0, searches); // selection alone is not consent
                Assert.True(Get<Button>(selection, "SelectCutlistButton").IsEnabled);
                await selection.SelectCutlistAsync();
                await started.Task;
                var banner = Get<BatchRunBanner>(selection, "AutoRunBanner");
                var bar = (ProgressBar)banner.FindName("BatchProgress");
                var batchBanner = Get<BatchRunBanner>(batch, "RunBanner");
                var batchBar = (ProgressBar)batchBanner.FindName("BatchProgress");
                await Until(() => batchBar.Value == 42);
                Assert.Contains("otr-can Light", ((TextBlock)batchBanner.FindName("BatchDetail")).Text);
                Assert.True(banner.SummaryOnly);
                Assert.Equal(Visibility.Visible, banner.Visibility);
                Assert.Equal("BATCH-CAN LÄUFT – BITTE CAN NICHT BEENDEN!", ((TextBlock)banner.FindName("RunningHeading")).Text);
                Assert.Equal(Visibility.Collapsed, ((StackPanel)banner.FindName("RunningDetails")).Visibility);
                Assert.False(bar.IsIndeterminate);
                Assert.Equal(0, bar.Value);
                Assert.Equal("Läuft", row.Status);
                Assert.True(row.IsQueued);
                Assert.Contains("Ralf", row.CutlistLabel);
                Assert.True(selection.IsVisible);
                Assert.False(batch.IsVisible);
                Assert.False(Get<Button>(selection, "SelectCutlistButton").IsEnabled);
                await selection.SelectCutlistAsync();
                Assert.Equal(1, calls);

                File.WriteAllText(second, "two");
                await Until(() => selection.Rows.Count == 2); // automatic scan, not a manual refresh
                Assert.Same(row, selection.SelectedFilm);
                Assert.Same(row, selection.Rows[0]);
                Assert.Equal(1, searches);
                Assert.Equal(1, calls);
                grid.SelectedItem = selection.Rows[1];
                var next = selection.Rows[1];
                await selection.SelectCutlistAsync();
                Assert.True(next.IsQueued);
                Assert.Equal(2, calls);
                Assert.Equal("Eingereiht – wartet", next.Status);
                Assert.Single(Get<ItemsControl>(selection, "WaitingJobs").Items);
                Assert.Contains("second.mp4", Get<ItemsControl>(selection, "WaitingJobs").Items[0].ToString());
                Assert.True(selection.IsVisible);
                selection.Close();
                Assert.True(batch.IsRunning);
                Assert.False(batch.IsVisible);
                release.TrySetResult();
                await run!;
            });
            Assert.Equal(2, Get<ListBox>(batch, "ReviewJobs").Items.Count);
            Assert.All(Get<ListBox>(batch, "ReviewJobs").Items.Cast<BatchCutRow>(), row => Assert.False(row.IsApproved));
        }
        finally
        {
            release.TrySetResult();
            RunOnDispatcher(selection.CloseFromOwnerAsync);
            RunOnDispatcher(batch.CloseFromOwnerAsync);
            Directory.Delete(root, true);
        }
    });

    [Fact]
    public void AutoBatchFilmOverviewSortsActualDatesAndRetainsSortSelectionAndScroll() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-auto-date-sort-").FullName;
        var sourceDir = Directory.CreateDirectory(Path.Combine(root, "source")).FullName;
        string Make(string name, DateTime timestamp)
        {
            var path = Path.Combine(sourceDir, name);
            File.WriteAllText(path, "source");
            File.SetLastWriteTimeUtc(path, timestamp);
            return path;
        }

        var jan = new DateTime(2026, 1, 31, 12, 0, 0, DateTimeKind.Utc);
        var feb = jan.AddDays(1);
        var newest = Make("zz-newest_25.01.01.MP4", feb);
        Make("zy-older_26.12.31.AVI", jan);
        for (var i = 0; i < 40; i++) Make($"film-{i:00}.mp4", jan.AddDays(-i - 1));
        Make("ignored.mkv", feb.AddDays(1));
        Make("ignored.webm", feb.AddDays(1));
        var batch = new BatchCutWindow(() => true);
        var selection = new AutoBatchSelectionWindow((_, _) => throw new InvalidOperationException("No automatic search"),
            (_, _, _) => throw new InvalidOperationException("No automatic job"), batch, () => sourceDir,
            geometryStore: new WindowSettingsStore(Path.Combine(root, "geometry.json")));
        static IEnumerable<T> Descendants<T>(DependencyObject parent) where T : DependencyObject
        {
            for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                var child = VisualTreeHelper.GetChild(parent, i);
                if (child is T match) yield return match;
                foreach (var item in Descendants<T>(child)) yield return item;
            }
        }
        try
        {
            selection.ShowActivated = false;
            selection.ShowInTaskbar = false;
            selection.Show();
            RunOnDispatcher(async () =>
            {
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(6));
                while (selection.Rows.Count != 42) await Task.Delay(50, timeout.Token);
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                var grid = Get<DataGrid>(selection, "FilmGrid");
                Assert.Equal(new[] { "Film", "Zuletzt geändert", "Zugeordnete Cutlist", "Status / Hinweis" },
                    grid.Columns.Select(column => (string)column.Header));
                Assert.Equal(ListSortDirection.Descending, grid.Columns[1].SortDirection);
                Assert.Equal(nameof(AutoBatchSelectionRow.LastWriteTimeUtc), grid.Columns[1].SortMemberPath);
                var first = Assert.IsType<AutoBatchSelectionRow>(grid.Items[0]);
                Assert.Equal(newest, first.SourcePath);
                grid.UpdateLayout();
                var dateCell = Assert.IsType<TextBlock>(grid.Columns[1].GetCellContent(first));
                Assert.Equal(feb.ToLocalTime().ToString("dd.MM.yyyy", CultureInfo.InvariantCulture), dateCell.Text);
                Assert.Contains("AVI-Aufnahme", selection.Rows.Single(row => row.SourcePath.EndsWith(".AVI")).Status);

                async Task ClickHeader(int column)
                {
                    var header = Descendants<DataGridColumnHeader>(grid)
                        .Single(item => item.Column == grid.Columns[column]);
                    Assert.True(header.IsEnabled);
                    Assert.True(grid.Columns[column].CanUserSort);
                    // Invoke WPF's actual header click implementation; no custom sort handler.
                    typeof(DataGridColumnHeader).GetMethod("OnClick", BindingFlags.Instance | BindingFlags.NonPublic)!
                        .Invoke(header, null);
                    await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                }

                await ClickHeader(1);
                Assert.Equal(ListSortDirection.Ascending, grid.Columns[1].SortDirection);
                Assert.Equal(newest, ((AutoBatchSelectionRow)grid.Items[grid.Items.Count - 1]).SourcePath);
                var dates = grid.Items.Cast<AutoBatchSelectionRow>().Select(row => row.LastWriteTimeUtc).ToArray();
                Assert.Equal(dates.Order(), dates);
                await ClickHeader(0);
                Assert.Equal(ListSortDirection.Ascending, grid.Columns[0].SortDirection);
                var scroll = Assert.IsType<ScrollViewer>(grid.Template.FindName("DG_ScrollViewer", grid));
                scroll.ScrollToVerticalOffset(10);
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                Assert.True(scroll.VerticalOffset > 0);
                var anchor = Assert.IsType<AutoBatchSelectionRow>(grid.Items[(int)scroll.VerticalOffset]);
                grid.SelectedItem = anchor;
                var added = Make("aaa-added.mp4", feb.AddDays(1));
                await selection.RefreshFolderAsync();
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                Assert.Equal(ListSortDirection.Ascending, grid.Columns[0].SortDirection);
                Assert.Equal(added, ((AutoBatchSelectionRow)grid.Items[0]).SourcePath);
                Assert.Same(anchor, selection.SelectedFilm);
                Assert.Same(anchor, grid.Items[(int)scroll.VerticalOffset]);

                await ClickHeader(1);
                await ClickHeader(1);
                Assert.Equal(ListSortDirection.Descending, grid.Columns[1].SortDirection);
                Assert.Equal(added, ((AutoBatchSelectionRow)grid.Items[0]).SourcePath);
                var changed = selection.Rows.Single(row => row.FileName == "film-00.mp4");
                File.SetLastWriteTimeUtc(changed.SourcePath, feb.AddDays(2));
                await selection.RefreshFolderAsync();
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                Assert.Equal(feb.AddDays(2), changed.LastWriteTimeUtc);
                Assert.Same(changed, grid.Items[0]);
                Assert.Same(anchor, selection.SelectedFilm);
                Assert.False(batch.HasOpenJobs);
            });
        }
        finally
        {
            RunOnDispatcher(selection.CloseFromOwnerAsync);
            RunOnDispatcher(batch.CloseFromOwnerAsync);
            Directory.Delete(root, true);
        }
    });

    [Fact]
    public void AutoBatchSelectionKeepsUnissuedSourcesOutOfQueueAndAllowsRetry() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-auto-selection-status-").FullName;
        var sourceDir = Directory.CreateDirectory(Path.Combine(root, "source")).FullName;
        string PathFor(string name) { var p = Path.Combine(sourceDir, name); File.WriteAllText(p, "source"); return p; }
        var good = PathFor("good.mp4");
        var missing = PathFor("missing.mp4");
        var avi = PathFor("old.avi");
        var individual = PathFor("Film_26.12.27_20-15_srtl_95_TVOON_DE_user123.HQk.mp4");
        var batch = new BatchCutWindow(() => true);
        var searches = new List<string>();
        var attempts = 0;
        var choices = 0;
        var configuredFolder = sourceDir;
        var selection = new AutoBatchSelectionWindow((path, token) =>
        {
            searches.Add(path);
            return SelectionCandidateAsync(path, token, empty: path == missing);
        }, (candidate, _, _) =>
        {
            attempts++;
            if (attempts == 1) throw new AutoBatchDecisionRequiredException("Bitte Schnittgrenzen prüfen.");
            return batch.EnqueueAutoAsync(new BatchCutJob(CutEngineKind.Mp4Box,
                new CutRequest(candidate.Source, Path.Combine(root, "cut.mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25))
                { IsAutoBatch = true },
                _ => new BatchTestEngine((request, _, _) => { File.WriteAllText(request.OutputFilePath, "cut"); return Task.CompletedTask; }));
        }, batch, () => configuredFolder, geometryStore: new WindowSettingsStore(Path.Combine(root, "geometry.json")),
            choose: (candidate, _) => ++choices == 1 ? null : candidate.Model.Results[0]);
        try
        {
            RunOnDispatcher(async () =>
            {
                await selection.RefreshFolderAsync();
                Assert.Equal(4, selection.Rows.Count);
                var grid = Get<DataGrid>(selection, "FilmGrid");
                AutoBatchSelectionRow Row(string path) => selection.Rows.Single(row => row.SourcePath == path);
                Assert.Contains("Individualisierte R-Group-Aufnahme", Row(individual).Status);
                Assert.Contains("AVI-Aufnahme", Row(avi).Status);
                foreach (var excluded in new[] { individual, avi })
                {
                    grid.SelectedItem = Row(excluded);
                    await selection.SelectCutlistAsync();
                }
                Assert.Empty(searches);
                grid.SelectedItem = Row(missing);
                await selection.SelectCutlistAsync();
                Assert.Contains("Keine passende Cutlist gefunden", Row(missing).Status);
                Assert.Equal(0, choices);
                grid.SelectedItem = Row(good);
                var row = Row(good);
                await selection.SelectCutlistAsync();
                Assert.Contains("erneute Auswahl", row.Status);
                Assert.Equal(0, attempts);
                Assert.False(batch.HasOpenJobs);
                await selection.SelectCutlistAsync();
                Assert.Contains("Bitte Schnittgrenzen prüfen", row.Status);
                Assert.False(batch.HasOpenJobs);
                Assert.Empty(Get<ListBox>(batch, "FailedJobs").Items);
                Assert.Empty(Get<ListBox>(batch, "DecisionJobs").Items);
                await selection.SelectCutlistAsync();
                Assert.True(row.IsQueued);
                Assert.Equal(2, attempts);
                Assert.Single(Get<ListBox>(batch, "ReviewJobs").Items);
                Assert.Contains("persönliche Prüfung", row.Status);
                configuredFolder = Path.Combine(root, "temporarily-unavailable");
                await selection.RefreshFolderAsync();
                Assert.Contains("nicht verfügbar", Get<TextBlock>(selection, "FolderHint").Text);
                Assert.Same(row, selection.SelectedFilm);
                Assert.False(Get<Button>(selection, "SelectCutlistButton").IsEnabled);
                configuredFolder = sourceDir;
                File.Delete(missing);
                await selection.RefreshFolderAsync();
                Assert.Equal(3, selection.Rows.Count);
                Assert.Same(row, selection.SelectedFilm);
            });
        }
        finally
        {
            RunOnDispatcher(selection.CloseFromOwnerAsync);
            RunOnDispatcher(batch.CloseFromOwnerAsync);
            Directory.Delete(root, true);
        }
    });

    [Fact]
    public void AutoBatchCutlistDialogUsesExistingResultsAndExplicitBatchButton() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-auto-dialog-").FullName;
        var path = Path.Combine(root, "film.mp4");
        File.WriteAllText(path, "source");
        try
        {
            RunOnDispatcher(async () =>
            {
                var candidate = await SelectionCandidateAsync(path, CancellationToken.None);
                var dialog = new CutlistSearchResultsDialog(candidate.Model, forAutoBatch: true)
                    { ShowActivated = false, ShowInTaskbar = false };
                typeof(GeometryWindow).GetProperty("CustomGeometryStore", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .SetValue(dialog, new WindowSettingsStore(Path.Combine(root, "geometry.json")));
                Exception? failure = null;
                dialog.Loaded += (_, _) => dialog.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                {
                    try
                    {
                        var confirm = Get<Button>(dialog, "LoadSelectedButton");
                        Assert.Equal("In Batch-CAN", confirm.Content);
                        Assert.Equal("Abbrechen", Get<Button>(dialog, "ContinueButton").Content);
                        Assert.False(confirm.IsEnabled);
                        var results = Get<DataGrid>(dialog, "ResultsGrid");
                        results.SelectedItem = candidate.Model.Results[0];
                        Assert.True(confirm.IsEnabled);
                        confirm.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    }
                    catch (Exception error) { failure = error; dialog.Close(); }
                }));
                var accepted = dialog.ShowDialog();
                if (failure is not null) throw failure;
                Assert.True(accepted);
                Assert.Same(candidate.Model.Results[0], dialog.SelectedResult);
            });
        }
        finally { Directory.Delete(root, true); }
    });

    [Fact]
    public void AutoBatchFilmOverviewReflectsRealBatchStatesAndApprovalColors() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-auto-overview-states-").FullName;
        var sourceDir = Directory.CreateDirectory(Path.Combine(root, "source")).FullName;
        var sources = new[] { "occupied", "failed", "successful" }.Select(name =>
        {
            var path = Path.Combine(sourceDir, name + ".mp4");
            File.WriteAllText(path, "source");
            return path;
        }).ToArray();
        var batch = new BatchCutWindow(() => true);
        var selection = new AutoBatchSelectionWindow((_, _) => throw new InvalidOperationException("No automatic search"),
            (_, _, _) => throw new InvalidOperationException("No automatic job"), batch, () => sourceDir,
            geometryStore: new WindowSettingsStore(Path.Combine(root, "geometry.json")));
        BatchCutJob Make(string path) => new(CutEngineKind.Mp4Box,
            new CutRequest(path, Path.Combine(root, Path.GetFileName(path)), [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25))
            { IsAutoBatch = true };
        try
        {
            RunOnDispatcher(async () =>
            {
                await selection.RefreshFolderAsync();
                var collision = Make(sources[0]);
                File.WriteAllText(collision.Request.OutputFilePath, "keep");
                await batch.EnqueueAutoAsync(collision, _ => throw new InvalidOperationException("Must not execute"));
                await batch.EnqueueAutoAsync(Make(sources[1]), _ => new BatchTestEngine((_, _, _) =>
                    throw new IOException("Schnittfehler")));
                await batch.EnqueueAutoAsync(Make(sources[2]), _ => new BatchTestEngine((request, _, _) =>
                {
                    File.WriteAllText(request.OutputFilePath, "cut");
                    return Task.CompletedTask;
                }));
                AutoBatchSelectionRow Row(int index) => selection.Rows.Single(row => row.SourcePath == sources[index]);
                Assert.All(selection.Rows, row => Assert.True(row.IsQueued));
                Assert.Equal("Decision", Row(0).StatusTone);
                Assert.Equal("Error", Row(1).StatusTone);
                Assert.Equal("Normal", Row(2).StatusTone);
                Assert.Contains("persönliche Prüfung", Row(2).Status);
                var reviewed = Assert.IsType<BatchCutRow>(Assert.Single(Get<ListBox>(batch, "ReviewJobs").Items));
                Assert.False(reviewed.IsApproved);
                Assert.True(await batch.ApproveReviewedAsync(reviewed));
                Assert.Equal("Approved", Row(2).StatusTone);
                Assert.Contains("freigegeben", Row(2).Status);
                Assert.Equal("keep", File.ReadAllText(collision.Request.OutputFilePath));
                Assert.False(batch.IsVisible);
            });
        }
        finally
        {
            RunOnDispatcher(selection.CloseFromOwnerAsync);
            RunOnDispatcher(batch.CloseFromOwnerAsync);
            Directory.Delete(root, true);
        }
    });

    [Fact]
    public void AutoBatchMotorDropdownUsesPreviouslyStoredChoiceAndAllThreeMotors() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-auto-motor-ui-").FullName;
        try
        {
            var store = new AutoBatchSettingsStore(Path.Combine(root, "auto.json"));
            store.Save(CutEngineKind.Mp4Box);
            var model = new CutlistSettingsViewModel(CutlistSettings.CreateDefault(), CutlistServerSettings.CreateDefault(), store.Load());
            var dialog = new CutlistSettingsDialog(model);
            try
            {
                dialog.ShowActivated = false;
                dialog.ShowInTaskbar = false;
                dialog.Show();
                dialog.Dispatcher.Invoke(() => { }, System.Windows.Threading.DispatcherPriority.ApplicationIdle);
                var combo = Get<ComboBox>(dialog, "AutoBatchEngineSelector");
                Assert.Equal(3, combo.Items.Count);
                Assert.Equal(CutEngineKind.Mp4Box, combo.SelectedValue);
                combo.SelectedValue = CutEngineKind.OtrCan;
                Assert.Equal(CutEngineKind.OtrCan, model.AutoBatchEngine);
                Assert.Equal(CutEngineKind.Mp4Box, store.Load()); // no saving on selection alone
                store.Save(model.AutoBatchEngine);
                Assert.Equal(CutEngineKind.OtrCan, store.Load());
            }
            finally { dialog.Close(); }
        }
        finally { Directory.Delete(root, true); }
    });
    [Theory]
    [InlineData("missing-review")]
    [InlineData("missing-approval")]
    [InlineData("changed-approval")]
    public void BatchOutputErrorIsGermanBoldRedAndKeepsTheConcretePath(string scenario)
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-output-error-").FullName;
        var source = Path.Combine(root, "source.mp4");
        File.WriteAllText(source, "source");
        var reviewCalls = 0;
        var window = new BatchCutWindow(() => true, (_, _) =>
        {
            reviewCalls++;
            return Task.CompletedTask;
        });
        try
        {
            BatchCutJob Make(string name) => new(CutEngineKind.Mp4Box,
                new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25));
            var first = Make("first");
            var second = Make("second");
            foreach (var job in new[] { first, second })
                window.Enqueue(job, _ => new BatchTestEngine((request, _, _) =>
                {
                    File.WriteAllText(request.OutputFilePath, "original");
                    return Task.CompletedTask;
                }));
            RunOnDispatcher(window.StartWaitingAsync);
            var list = Get<ListBox>(window, "ReviewJobs");
            var original = Assert.IsType<BatchCutRow>(list.Items[0]);
            var other = Assert.IsType<BatchCutRow>(list.Items[1]);
            var status = Get<TextBlock>(window, "QueueStatus");
            list.SelectedItem = original;
            var path = first.Request.OutputFilePath;
            if (scenario.StartsWith("missing", StringComparison.Ordinal))
                File.Move(path, path + ".saved");
            else
            {
                var stamp = File.GetLastWriteTimeUtc(path);
                File.WriteAllText(path, "modified");
                File.SetLastWriteTimeUtc(path, stamp);
            }

            var button = Get<Button>(window, scenario == "missing-review" ? "ReviewButton" : "ApproveButton");
            RunOnDispatcher(async () =>
            {
                await Dispatcher.Yield();
                button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                while (!Equals(status.Tag, "Error")) await Task.Delay(10, timeout.Token);
            });
            Assert.Contains(scenario.StartsWith("missing", StringComparison.Ordinal)
                ? "Die Ausgabedatei fehlt" : "Die Ausgabedatei wurde verändert.", status.Text);
            Assert.Contains(path, status.Text);
            Assert.DoesNotContain("Could not find", status.Text);
            Assert.Equal(FontWeights.Bold, status.FontWeight);
            Assert.Equal(Color.FromRgb(0xB9, 0x1C, 0x1C), Assert.IsType<SolidColorBrush>(status.Foreground).Color);
            Assert.False(original.IsApproved);
            Assert.False(other.IsApproved);
            Assert.Equal(0, reviewCalls);
            Assert.Equal("original", File.ReadAllText(second.Request.OutputFilePath));

            // Normal queue status has its original appearance again on refresh.
            list.SelectedItem = other;
            Assert.Equal(FontWeights.Normal, status.FontWeight);
            Assert.Equal(Color.FromRgb(0x4B, 0x55, 0x63), Assert.IsType<SolidColorBrush>(status.Foreground).Color);
            AssertCounter(window, "Prüfen: 2", "#000000");
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BatchReviewApprovalIsBoundToTheOpenedRowNotTheLaterSelection(bool changeOutput)
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-approval-context-").FullName;
        var source = Path.Combine(root, "source.mp4");
        File.WriteAllText(source, "source");
        var opened = new TaskCompletionSource<CutReviewContext>(TaskCreationOptions.RunContinuationsAsynchronously);
        var window = new BatchCutWindow(() => true, (context, _) =>
        {
            opened.TrySetResult(context);
            return Task.CompletedTask;
        });
        try
        {
            BatchCutJob Make(string name) => new(CutEngineKind.Mp4Box,
                new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25));
            var first = Make("first");
            var second = Make("second");
            foreach (var job in new[] { first, second })
                window.Enqueue(job, _ => new BatchTestEngine((request, _, _) =>
                {
                    File.WriteAllText(request.OutputFilePath, "original");
                    return Task.CompletedTask;
                }));
            RunOnDispatcher(window.StartWaitingAsync);
            var list = Get<ListBox>(window, "ReviewJobs");
            var original = Assert.IsType<BatchCutRow>(list.Items[0]);
            var other = Assert.IsType<BatchCutRow>(list.Items[1]);
            list.SelectedItem = original;
            window.Dispatcher.BeginInvoke(new Action(() =>
                Get<Button>(window, "ReviewButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent))));
            RunOnDispatcher(() => opened.Task);
            Assert.False(original.IsApproved);
            list.SelectedItem = other;
            if (changeOutput)
            {
                var stamp = File.GetLastWriteTimeUtc(first.Request.OutputFilePath);
                File.WriteAllText(first.Request.OutputFilePath, "modified");
                File.SetLastWriteTimeUtc(first.Request.OutputFilePath, stamp);
                RunOnDispatcher(async () =>
                {
                    var error = await Assert.ThrowsAsync<IOException>(() => opened.Task.Result.ApproveAsync(() => true));
                    opened.Task.Result.ReportError("Persönliche Freigabe nicht möglich: " + error.Message);
                });
                var status = Get<TextBlock>(window, "QueueStatus");
                Assert.Contains("Die Ausgabedatei wurde verändert.", status.Text);
                Assert.Contains(first.Request.OutputFilePath, status.Text);
                Assert.DoesNotContain(second.Request.OutputFilePath, status.Text);
                Assert.Equal(FontWeights.Bold, status.FontWeight);
                Assert.Equal(Color.FromRgb(0xB9, 0x1C, 0x1C), Assert.IsType<SolidColorBrush>(status.Foreground).Color);
                Assert.False(original.IsApproved);
            }
            else
            {
                RunOnDispatcher(async () => Assert.True(await opened.Task.Result.ApproveAsync(() => true)));
                Assert.True(original.IsApproved);
                Assert.DoesNotContain(original, list.Items.Cast<BatchCutRow>());
                RunOnDispatcher(async () => Assert.False(await opened.Task.Result.ApproveAsync(() => true)));
            }
            Assert.False(other.IsApproved);
            Assert.Contains(other, list.Items.Cast<BatchCutRow>());
            Assert.False(Get<Button>(window, "ApproveButton").Focusable);
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
    });

    [Theory]
    [InlineData("2.0.0.74", "Build 74")]
    [InlineData("2.0.0.75", "Build 75")]
    [InlineData("2.1.3.120", "Build 120")]
    public void BuildLabelUsesTheRevisionOfTheProgramVersion(string version, string expected) =>
        Assert.Equal(expected, ApplicationVersion.FormatBuildLabel(Version.Parse(version)));

    [Fact]
    public void BatchCanIsSecondInToolsAndOpensItsOwnWindow() => OnUiThread(window =>
    {
        var spotlight = Get<MenuItem>(window, "SpotlightMenuItem");
        var batch = Get<MenuItem>(window, "BatchCutMenuItem");
        var tools = Assert.IsType<MenuItem>(ItemsControl.ItemsControlFromItemContainer(batch));
        Assert.Equal("Werkzeuge", tools.Header);
        Assert.Same(spotlight, tools.Items[0]);
        Assert.Same(batch, tools.Items[1]);

        window.ShowActivated = false;
        window.ShowInTaskbar = false;
        window.Show();
        Get<Button>(window, "OpenBatchCanButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        var batchWindow = Field<BatchCutWindow>(window, "_batchCutWindow");
        Assert.True(batchWindow.IsVisible);
        Assert.Equal("Batch-CAN – Schnittaufträge", batchWindow.Title);
        batchWindow.Close();
        Pump();
        Assert.False(batchWindow.IsVisible);
        batch.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        Assert.Same(batchWindow, Field<BatchCutWindow>(window, "_batchCutWindow"));
        Assert.True(batchWindow.IsVisible);
    });

    [Fact]
    public void BatchWindowShowsEachResultAndKeepsLogsWithTheRightJob() => OnUiThread(_ =>
    {
        const string copyPhase = "Geprüfte Ausgabe ins Zielverzeichnis kopieren";
        const string diagnostic = "Dateiübernahme: technische Diagnose";
        var reviewOpened = new TaskCompletionSource<CutCompletionViewModel>(TaskCreationOptions.RunContinuationsAsynchronously);
        var window = new BatchCutWindow(() => true, (completion, index) =>
        {
            Assert.Equal(0, index);
            reviewOpened.TrySetResult(completion.Completion);
            return Task.CompletedTask;
        });
        var root = Path.Combine(Path.GetTempPath(), $"can-batch-ui-{Guid.NewGuid():N}");
        var first = Job("first", CutEngineKind.Mp4Box);
        var second = Job("second", CutEngineKind.OtrCan);
        var decision = Job("decision", CutEngineKind.Mp4Box);
        Directory.CreateDirectory(root);
        foreach (var job in new[] { first, second, decision })
            File.WriteAllText(job.Request.OriginalFilePath, "Schnittquelle");
        File.WriteAllText(decision.Request.OutputFilePath, "vorhandenes Ziel");
        try
        {
            window.Enqueue(first, _ => new BatchTestEngine((_, progress, _) =>
            {
                progress?.Report(new(CutProgressKind.Output, "MP4Box-Protokoll"));
                return Task.FromException(new IOException("Quelle fehlt"));
            }));
            Assert.Throws<IOException>(() => window.Enqueue(first, _ => throw new InvalidOperationException()));
            window.Enqueue(decision, _ => throw new InvalidOperationException("Dieser Motor darf nicht starten."));
            window.Enqueue(second, _ => new BatchTestEngine((request, progress, _) =>
            {
                progress?.Report(new(CutProgressKind.Output, "otr-can-Protokoll"));
                foreach (var percentage in new[] { 1, 24, 63 })
                    progress?.Report(new(CutProgressKind.Progress, copyPhase) { Percentage = percentage });
                progress?.Report(new(CutProgressKind.Output, diagnostic));
                progress?.Report(new(CutProgressKind.Output, diagnostic));
                progress?.Report(new(CutProgressKind.Progress, copyPhase) { Percentage = 91 });
                progress?.Report(new(CutProgressKind.Progress, copyPhase) { Percentage = 100 });
                progress?.Report(new(CutProgressKind.Progress, "Ohne Messwert"));
                progress?.Report(new(CutProgressKind.Progress, "Ohne Messwert"));
                File.WriteAllText(request.OutputFilePath, "geprüfte Ausgabe");
                return Task.CompletedTask;
            }));

            var cutting = Get<ListBox>(window, "CutJobs");
            var review = Get<ListBox>(window, "ReviewJobs");
            var decisions = Get<ListBox>(window, "DecisionJobs");
            var failed = Get<ListBox>(window, "FailedJobs");
            Assert.Equal(3, cutting.Items.Count);
            AssertCounter(window, "Wartend: 3", "#000000");
            AssertCounter(window, "Freigegeben: 0", "#64748B");
            Assert.True(Get<Button>(window, "StartQueueButton").IsEnabled);
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.False(Get<Button>(window, "StartQueueButton").IsEnabled);
            Assert.Empty(cutting.Items);
            Assert.Single(review.Items);
            Assert.Single(decisions.Items);
            Assert.Single(failed.Items);
            AssertCounter(window, "Wartend: 0", "#64748B");
            AssertCounter(window, "Prüfen: 1", "#000000");
            AssertCounter(window, "Entscheidungen: 1", "#9A3412");
            AssertCounter(window, "Fehler: 1", "#B91C1C");
            Assert.Equal("Decision", ((BatchCutRow)decisions.Items[0]).StatusTone);
            Assert.Equal("Error", ((BatchCutRow)failed.Items[0]).StatusTone);
            Assert.Equal(3, new[] { review, decisions, failed }.SelectMany(box => box.Items.Cast<BatchCutRow>())
                .Select(row => row.Job.Id).Distinct().Count());

            var protocol = Get<TextBox>(window, "ProtocolBox");
            failed.SelectedIndex = 0;
            Assert.Contains("Fehlgeschlagen", protocol.Text);
            Assert.Contains("Quelle fehlt", protocol.Text);
            Assert.Contains("MP4Box-Protokoll", protocol.Text);
            Assert.DoesNotContain("otr-can-Protokoll", protocol.Text);
            decisions.SelectedIndex = 0;
            Assert.Contains("Entscheidung erforderlich", protocol.Text);
            Assert.Contains("Der Zielname ist bereits belegt", protocol.Text);
            Assert.Equal("vorhandenes Ziel", File.ReadAllText(decision.Request.OutputFilePath));
            review.SelectedIndex = 0;
            Assert.Contains("Schnitt fertig – persönliche Prüfung ausstehend", protocol.Text);
            Assert.Equal(Visibility.Visible, Get<StackPanel>(window, "ReviewActions").Visibility);
            Assert.Contains(second.Request.OutputFilePath, protocol.Text);
            Assert.Contains("otr-can-Protokoll", protocol.Text);
            Assert.DoesNotContain("Quelle fehlt", protocol.Text);
            Assert.Equal(
                [$"{copyPhase} (63 %)", diagnostic, diagnostic, $"{copyPhase} (100 %)", "Ohne Messwert"],
                protocol.Text.Split(Environment.NewLine)
                    .Where(line => line.StartsWith(copyPhase, StringComparison.Ordinal) ||
                        line == diagnostic || line == "Ohne Messwert"));
            window.Dispatcher.BeginInvoke(new Action(() =>
                Get<Button>(window, "ReviewButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent))));
            RunOnDispatcher(() => reviewOpened.Task);
            Assert.Equal(second.Request.OutputFilePath, reviewOpened.Task.Result.OutputFilePath);
            var completed = Assert.IsType<BatchCutRow>(review.SelectedItem);
            Assert.False(completed.IsApproved); // Opening the player does not personally approve.
            Assert.Single(review.Items);
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(completed)));
            Assert.Empty(review.Items);
            var done = Get<ListBox>(window, "CompletedJobs");
            Assert.Same(completed, Assert.Single(done.Items.Cast<object>()));
            Assert.Equal("Approved", completed.StatusTone);
            AssertCounter(window, "Freigegeben: 1", "#166534");
            AssertCounter(window, "Prüfen: 0", "#64748B");
            done.SelectedItem = completed;
            Assert.Contains("Persönlich geprüft und freigegeben", protocol.Text);
            Assert.True(Get<Button>(window, "ReviewButton").IsEnabled);
            Assert.Equal(Visibility.Visible, Get<StackPanel>(window, "ReviewActions").Visibility);
            RunOnDispatcher(async () => Assert.False(await window.ApproveReviewedAsync(completed)));
            Assert.Equal("geprüfte Ausgabe", File.ReadAllText(second.Request.OutputFilePath));
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            File.Delete(second.Request.OutputFilePath);
            File.Delete(decision.Request.OutputFilePath);
            foreach (var job in new[] { first, second, decision })
                File.Delete(job.Request.OriginalFilePath);
            Directory.Delete(root);
        }

        BatchCutJob Job(string name, CutEngineKind kind) => new(kind,
            new CutRequest(Path.Combine(root, $"{name}.input.mp4"), Path.Combine(root, $"{name}.mp4"),
                [new(TimeSpan.Zero, TimeSpan.FromSeconds(2))], 25, workingDirectory: root));
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void DismissingAnInactiveBatchWindowDoesNotActivateItsOwner(bool closeUsingTitleBar) => OnUiThread(owner =>
    {
        owner.ShowActivated = false;
        owner.ShowInTaskbar = false;
        owner.Show();
        var window = new BatchCutWindow(() => true)
        {
            Owner = owner, ShowActivated = false, ShowInTaskbar = false
        };
        var ownerActivations = 0;
        var closed = false;
        try
        {
            window.Show();
            Pump();
            Assert.False(window.IsActive);
            owner.Activated += (_, _) => ownerActivations++;
            window.Closed += (_, _) => closed = true;
            if (closeUsingTitleBar)
                window.Close();
            else
                Get<Button>(window, "CloseButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Pump();
            Assert.True(owner.IsVisible);
            Assert.Equal(0, ownerActivations);
            Assert.False(window.IsVisible);
            Assert.False(closed);
            Assert.False(owner.Topmost);
        }
        finally { RunOnDispatcher(window.CloseFromOwnerAsync); }
        Assert.True(closed);
    });

    [Fact]
    public void ClosingBatchWindowKeepsRunningAndOwnerShutdownCancelsWithoutStartingNext() => OnUiThread(host =>
    {
        var window = new BatchCutWindow(() => true) { ShowActivated = false, ShowInTaskbar = false };
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var root = Path.Combine(Path.GetTempPath(), $"can-batch-close-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        var source = Path.Combine(root, "source.mp4");
        var savedCutlist = source + ".cutlist";
        File.WriteAllText(source, "Schnittquelle");
        var cutlist = new CutlistDocument(
            new CutlistGeneralMetadata { ApplyToFile = "source.mp4", NoOfCuts = 1 },
            [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], new CutlistInfoMetadata());
        CutlistFileWriter.WriteSafely(savedCutlist, cutlist);
        var cutlistBytes = File.ReadAllBytes(savedCutlist);
        BatchCutJob Job(string name) => new(CutEngineKind.Mp4Box,
            new CutRequest(source, Path.Combine(root, name + ".mp4"),
                [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25))
            { SavedCutlistPath = savedCutlist };
        var completed = Job("completed");
        var called = false;
        window.Show();
        var closed = false;
        try
        {
            window.Enqueue(completed, _ => new BatchTestEngine((request, _, _) =>
            {
                File.WriteAllText(request.OutputFilePath, "Fertiger Film");
                return Task.CompletedTask;
            }));
            RunOnDispatcher(window.StartWaitingAsync);
            window.Enqueue(Job("one"), _ => new BatchTestEngine((_, _, token) =>
            {
                entered.TrySetResult();
                return Task.Delay(Timeout.Infinite, token);
            }));
            window.Enqueue(Job("two"), _ => { called = true; throw new InvalidOperationException(); });
            _ = window.Dispatcher.Invoke(window.StartWaitingAsync);
            RunOnDispatcher(() => entered.Task);
            window.Close();
            Pump();
            Assert.False(window.IsVisible);
            Assert.True(window.IsRunning);
            Assert.True(window.HasOpenJobs);

            RunOnDispatcher(window.CloseFromOwnerAsync);
            closed = true;
            Assert.False(called);
            var cancelled = Assert.IsType<BatchCutRow>(Assert.Single(Get<ListBox>(window, "FailedJobs").Items));
            Assert.Equal("Vom Anwender abgebrochen", cancelled.StatusText);
            var pending = Assert.IsType<BatchCutRow>(Assert.Single(Get<ListBox>(window, "CutJobs").Items));
            Assert.Equal("Nicht gestartet", pending.StatusText);
            Assert.Equal("Fertiger Film", File.ReadAllText(completed.Request.OutputFilePath));
            Assert.Equal(cutlistBytes, File.ReadAllBytes(savedCutlist));
            Assert.Equal(TimeSpan.FromSeconds(1), Assert.Single(CutlistFileReader.Read(savedCutlist).Cuts).Duration);

            var reopened = new BatchCutWindow(() => true);
            try { Assert.False(reopened.HasOpenJobs); }
            finally { RunOnDispatcher(reopened.CloseFromOwnerAsync); }
        }
        finally
        {
            if (!closed) RunOnDispatcher(window.CloseFromOwnerAsync);
            File.Delete(completed.Request.OutputFilePath);
            File.Delete(savedCutlist);
            File.Delete(source);
            Directory.Delete(root);
        }
    });

    private static void RunOnDispatcher(Func<Task> action)
    {
        var dispatcher = Dispatcher.CurrentDispatcher;
        var frame = new DispatcherFrame();
        var task = dispatcher.Invoke(action).WaitAsync(TimeSpan.FromSeconds(10));
        _ = task.ContinueWith(_ => dispatcher.BeginInvoke(new Action(() => frame.Continue = false)),
            TaskScheduler.Default);
        Dispatcher.PushFrame(frame);
        task.GetAwaiter().GetResult();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void BatchCompletionUpdatesBannersWithoutChangingWindowActivation(bool hideBatch) => OnUiThread(host =>
    {
        host.ShowActivated = false;
        host.ShowInTaskbar = false;
        host.Show();
        Get<MenuItem>(host, "BatchCutMenuItem").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        var window = Field<BatchCutWindow>(host, "_batchCutWindow");
        var mainBanner = Get<BatchRunBanner>(host, "MainBatchBanner");
        var batchBanner = Get<BatchRunBanner>(window, "RunBanner");
        var mainBar = (ProgressBar)mainBanner.FindName("BatchProgress");
        var batchBar = (ProgressBar)batchBanner.FindName("BatchProgress");
        var mainHeading = Assert.IsType<TextBlock>(mainBanner.FindName("RunningHeading"));
        var mainDetail = Assert.IsType<TextBlock>(mainBanner.FindName("BatchDetail"));
        var mainPercent = Assert.IsType<TextBlock>(mainBanner.FindName("BatchPercent"));
        var mainDetails = Assert.IsType<StackPanel>(mainBanner.FindName("RunningDetails"));
        var mainRunning = Assert.IsType<Border>(mainBanner.FindName("RunningBorder"));
        var batchDetails = Assert.IsType<StackPanel>(batchBanner.FindName("RunningDetails"));
        var measured = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var advance = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var measuredAgain = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finish = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        window.RunningStatusChanged += status =>
        {
            if (status?.Percentage == 42 && status.Detail.Contains("Auftrag 2 von 2", StringComparison.Ordinal))
                measured.TrySetResult();
            if (status?.Percentage == 73) measuredAgain.TrySetResult();
        };
        var changes = 0;
        EventHandler changed = (_, _) => changes++;
        var watched = new (DependencyObject Target, DependencyProperty Property)[]
        {
            (mainHeading, TextBlock.TextProperty), (mainDetail, TextBlock.TextProperty),
            (mainPercent, TextBlock.TextProperty), (mainBar, ProgressBar.ValueProperty),
            (mainBar, ProgressBar.IsIndeterminateProperty), (mainDetails, UIElement.VisibilityProperty),
            (mainRunning, UIElement.VisibilityProperty), (mainBanner, UIElement.VisibilityProperty)
        }.Select(w => (w.Target, Descriptor: DependencyPropertyDescriptor.FromProperty(w.Property, w.Target.GetType()))).ToArray();
        var source = Path.GetTempFileName();
        var first = Job("first", CutEngineKind.Mp4Box);
        var second = Job("second", CutEngineKind.OtrCan);
        try
        {
            window.Enqueue(first, _ => new BatchTestEngine((_, _, _) => throw new IOException("Testfehler")));
            window.Enqueue(second, _ => new BatchTestEngine(async (request, progress, token) =>
            {
                progress?.Report(new(CutProgressKind.Progress, "Segmente verarbeiten") { Percentage = 42 });
                await advance.Task.WaitAsync(token);
                progress?.Report(new(CutProgressKind.Progress, "Ausgabe prüfen") { Percentage = 73 });
                await finish.Task.WaitAsync(token);
                File.WriteAllText(request.OutputFilePath, "Ergebnis");
            }));
            Assert.Equal(Visibility.Collapsed, mainBanner.Visibility);
            var run = Dispatcher.CurrentDispatcher.Invoke(window.StartWaitingAsync);
            Assert.Equal(Visibility.Visible, mainBanner.Visibility);
            Assert.Equal(Visibility.Visible, batchBanner.Visibility);
            Assert.True(mainBanner.SummaryOnly);
            Assert.False(batchBanner.SummaryOnly);
            Assert.Equal("BATCH-CAN LÄUFT – BITTE CAN NICHT BEENDEN!", mainHeading.Text);
            Assert.Equal(FontWeights.Bold, mainHeading.FontWeight);
            Assert.Equal(Color.FromRgb(185, 28, 28), Assert.IsType<SolidColorBrush>(mainHeading.Foreground).Color);
            Assert.Equal(Visibility.Collapsed, mainDetails.Visibility);
            Assert.Equal(Visibility.Visible, batchDetails.Visibility);
            Assert.False(mainBar.IsIndeterminate);
            Assert.True(batchBar.IsIndeterminate);
            foreach (var (target, descriptor) in watched) descriptor.AddValueChanged(target, changed);
            if (hideBatch)
            {
                window.Close();
                Pump();
            }
            Assert.Equal(!hideBatch, window.IsVisible);
            Assert.False(host.ConfirmBatchDeparture(() => false));
            Assert.True(window.IsRunning);
            RunOnDispatcher(() => measured.Task);
            var detail = Assert.IsType<TextBlock>(batchBanner.FindName("BatchDetail")).Text;
            Assert.Contains(Path.GetFileName(second.Request.OutputFilePath), detail);
            Assert.Contains("otr-can", detail, StringComparison.OrdinalIgnoreCase);
            Assert.Contains("Segmente verarbeiten", detail);
            Assert.False(batchBar.IsIndeterminate);
            Assert.Equal(42, batchBar.Value);
            advance.TrySetResult();
            RunOnDispatcher(() => measuredAgain.Task);
            Assert.Equal(73, batchBar.Value);
            Assert.Contains("Ausgabe prüfen", Assert.IsType<TextBlock>(batchBanner.FindName("BatchDetail")).Text);
            Assert.Equal(0, changes);
            Assert.Equal(string.Empty, mainDetail.Text);
            Assert.Equal(string.Empty, mainPercent.Text);
            Assert.False(mainBar.IsIndeterminate);
            Assert.Equal(0, mainBar.Value);
            Assert.Equal(Visibility.Visible, mainRunning.Visibility);
            Assert.Equal(Visibility.Collapsed, mainDetails.Visibility);
            var ownerWasActive = host.IsActive;
            var batchWasActive = window.IsActive;
            var activationChanges = 0;
            host.Activated += (_, _) => activationChanges++;
            host.Deactivated += (_, _) => activationChanges++;
            window.Activated += (_, _) => activationChanges++;
            window.Deactivated += (_, _) => activationChanges++;
            finish.TrySetResult();
            RunOnDispatcher(() => run);
            Assert.Equal(0, activationChanges);
            Assert.Equal(ownerWasActive, host.IsActive);
            Assert.Equal(batchWasActive, window.IsActive);
            Assert.False(host.Topmost);
            Assert.Equal(Visibility.Visible, mainBanner.Visibility);
            Assert.Equal(Visibility.Collapsed, mainRunning.Visibility);
            Assert.Equal(Visibility.Collapsed, batchBanner.Visibility);
            Assert.Equal(!hideBatch, window.IsVisible);
            Assert.Equal(1, window.CompletionNotice!.Ready);
            Assert.Equal(1, window.CompletionNotice.Failed);
            Assert.Contains("Ergebnisse zur Prüfung bereit", Assert.IsType<TextBlock>(mainBanner.FindName("CompletionHeading")).Text);
            Assert.Contains("Fehlgeschlagen: 1", Assert.IsType<TextBlock>(mainBanner.FindName("CompletionDetail")).Text);
            Assert.IsType<Button>(mainBanner.FindName("OpenBatchButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.True(window.IsVisible);
            Assert.IsType<Button>(mainBanner.FindName("DismissCompletionButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(Visibility.Collapsed, mainBanner.Visibility);
            Assert.Null(window.CompletionNotice);
        }
        finally
        {
            foreach (var (target, descriptor) in watched) descriptor.RemoveValueChanged(target, changed);
            RunOnDispatcher(window.CloseFromOwnerAsync);
            typeof(MainWindow).GetField("_batchCutWindow", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(host, null);
            File.Delete(first.Request.OutputFilePath);
            File.Delete(second.Request.OutputFilePath);
            File.Delete(source);
        }

        BatchCutJob Job(string name, CutEngineKind kind) => new(kind,
            new CutRequest(source, source + "." + name + ".mp4", [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25));
    });

    [Fact]
    public void BatchMainWarningRemainsStaticUntilCancelledRunHasFinished() => OnUiThread(host =>
    {
        host.ShowActivated = false;
        host.ShowInTaskbar = false;
        host.Show();
        Get<MenuItem>(host, "BatchCutMenuItem").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
        var window = Field<BatchCutWindow>(host, "_batchCutWindow");
        var mainBanner = Get<BatchRunBanner>(host, "MainBatchBanner");
        var batchBanner = Get<BatchRunBanner>(window, "RunBanner");
        var warning = Assert.IsType<Border>(mainBanner.FindName("RunningBorder"));
        var heading = Assert.IsType<TextBlock>(mainBanner.FindName("RunningHeading"));
        var source = Path.GetTempFileName();
        var job = new BatchCutJob(CutEngineKind.OtrCanLight,
            new CutRequest(source, source + ".mp4", [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25));
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var cleaningUp = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var release = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        try
        {
            window.Enqueue(job, _ => new BatchTestEngine(async (_, _, token) =>
            {
                entered.TrySetResult();
                try { await Task.Delay(Timeout.Infinite, token); }
                catch (OperationCanceledException)
                {
                    cleaningUp.TrySetResult();
                    await release.Task;
                    throw;
                }
            }));
            var run = Dispatcher.CurrentDispatcher.Invoke(window.StartWaitingAsync);
            RunOnDispatcher(() => entered.Task);
            window.CancelRun();
            RunOnDispatcher(() => cleaningUp.Task);
            Assert.True(window.IsRunning);
            Assert.False(host.ConfirmBatchDeparture(() => false));
            Assert.Equal(Visibility.Visible, warning.Visibility);
            Assert.Equal("BATCH-CAN LÄUFT – BITTE CAN NICHT BEENDEN!", heading.Text);
            Assert.Equal(string.Empty, Assert.IsType<TextBlock>(mainBanner.FindName("BatchDetail")).Text);
            Assert.False(Assert.IsType<ProgressBar>(mainBanner.FindName("BatchProgress")).IsIndeterminate);
            Assert.Contains("Schnitt wird abgebrochen", Assert.IsType<TextBlock>(batchBanner.FindName("BatchDetail")).Text);
            release.TrySetResult();
            RunOnDispatcher(() => run);
            Assert.False(window.IsRunning);
            Assert.Equal(Visibility.Collapsed, warning.Visibility);
            Assert.Equal(Visibility.Visible, Assert.IsType<Border>(mainBanner.FindName("CompletionBorder")).Visibility);
            Assert.Equal(1, window.CompletionNotice!.Cancelled);
        }
        finally
        {
            release.TrySetResult();
            RunOnDispatcher(window.CloseFromOwnerAsync);
            typeof(MainWindow).GetField("_batchCutWindow", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(host, null);
            File.Delete(job.Request.OutputFilePath);
            File.Delete(source);
        }
    });

    [Fact]
    public void BatchB8CountsOnlyEligibleSelectionAndMovesToCompleted() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-b8-selection-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var ratings = 0;
        var uploads = 0;
        var reviews = 0;
        var window = new BatchCutWindow(() => true, review: (_, _) => { reviews++; return Task.CompletedTask; },
            upload: _ => { uploads++; return Task.FromResult(new CutlistUploadResult("42", "OK")); },
            rate: _ => { ratings++; return Task.FromResult(true); });
        try
        {
            var rating = new UsedCutlistRatingContext(CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source("12345"), source);
            var approvedRating = new UsedCutlistRatingContext(CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source("67890"), source);
            var jobs = new[] { Make("plain"), Make("rating") with { CutlistRating = rating },
                Make("upload") with { OwnCutlistUpload = new("movie.cutlist", "movie.mp4", "owned", [1]) },
                Make("unselected"), Make("revision"), Make("already-approved") with { CutlistRating = approvedRating },
                Make("empty-output"), Make("failed") };
            foreach (var job in jobs)
                window.Enqueue(job, _ => new BatchTestEngine((request, _, _) =>
                {
                    if (job == jobs[^1]) throw new IOException("Testfehler");
                    File.WriteAllText(request.OutputFilePath, job == jobs[^2] ? "" : "result");
                    return Task.CompletedTask;
                }));
            RunOnDispatcher(window.StartWaitingAsync);
            var list = Get<ListBox>(window, "ReviewJobs");
            var cut = Get<ListBox>(window, "CutJobs");
            var failed = Get<ListBox>(window, "FailedJobs");
            var decisions = Get<ListBox>(window, "DecisionJobs");
            var done = Get<ListBox>(window, "CompletedJobs");
            var approve = Get<Button>(window, "ApproveButton");
            Assert.Equal(SelectionMode.Extended, list.SelectionMode);
            Assert.Equal(SelectionMode.Extended, done.SelectionMode);
            Assert.All(new[] { cut, failed, decisions }, box => Assert.Equal(SelectionMode.Single, box.SelectionMode));
            Assert.Empty(list.SelectedItems); // Finishing a cut never selects it for approval.
            AssertCount(0);
            var rows = list.Items.Cast<BatchCutRow>().ToArray();
            Assert.Equal(7, rows.Length);
            Assert.Null(rows[6].ReviewIdentity);
            Assert.Equal(BatchCutStatus.Failed, Assert.IsType<BatchCutRow>(Assert.Single(failed.Items.Cast<object>())).State);

            // Neither inspecting nor selecting a film constitutes approval.
            list.SelectedItems.Add(rows[0]);
            AssertCount(1);
            RunOnDispatcher(async () =>
            {
                Get<Button>(window, "ReviewButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                while (reviews == 0 || !Get<Button>(window, "ReviewButton").IsEnabled) await Task.Delay(10, timeout.Token);
            });
            Assert.False(rows[0].IsApproved);
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(rows[5])));
            Assert.Same(rows[5], Assert.Single(done.Items.Cast<object>()));
            rows[4].SetRevision(true);
            foreach (var index in new[] { 1, 2, 4, 6 }) list.SelectedItems.Add(rows[index]);
            AssertCount(3);
            Assert.False(Get<Button>(window, "ReviewButton").IsEnabled);
            Assert.False(Get<Button>(window, "RemoveButton").IsEnabled);
            Assert.False(Get<Button>(window, "CopyButton").IsEnabled);
            Assert.Equal(Visibility.Collapsed, Get<Button>(window, "RateCutlistButton").Visibility);
            Assert.Equal(Visibility.Collapsed, Get<Button>(window, "UploadCutlistButton").Visibility);
            Assert.False(approve.IsDefault);
            Assert.False(approve.Focusable);
            Assert.All(rows.Take(5), row => Assert.False(row.IsApproved));

            RunOnDispatcher(async () =>
            {
                approve.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                await Field<Task>(window, "_activeApproval");
            });
            Assert.All(rows.Take(3), row => Assert.True(row.IsApproved));
            Assert.False(rows[3].IsApproved);
            Assert.False(rows[4].IsApproved);
            Assert.False(rows[6].IsApproved);
            Assert.DoesNotContain(rows[0], list.Items.Cast<BatchCutRow>());
            Assert.DoesNotContain(rows[1], list.Items.Cast<BatchCutRow>());
            Assert.DoesNotContain(rows[2], list.Items.Cast<BatchCutRow>());
            Assert.Equal(4, done.Items.Count);
            Assert.Equal(0, ratings);
            Assert.Equal(0, uploads);
            AssertCount(0);
            AssertCounter(window, "Freigegeben: 4", "#166534");

            // Optional actions remain explicit and completed films remain accessible.
            list.SelectedItems.Clear();
            done.SelectedItem = rows[1];
            Assert.Equal(Visibility.Visible, Get<Button>(window, "RateCutlistButton").Visibility);
            RunOnDispatcher(async () => Assert.True(await window.RateReviewedAsync(rows[1])));
            Assert.Contains(rows[1], done.Items.Cast<BatchCutRow>());
            Assert.Equal("Cutlist bewertet", rows[1].FollowUpSummary);
            done.SelectedItem = rows[2];
            Assert.Equal(Visibility.Visible, Get<Button>(window, "UploadCutlistButton").Visibility);
            RunOnDispatcher(async () => Assert.True(await window.UploadReviewedAsync(rows[2], () => true)));
            Assert.Contains(rows[2], done.Items.Cast<BatchCutRow>());
            Assert.Equal("Cutlist hochgeladen", rows[2].FollowUpSummary);
            Assert.Equal(1, ratings);
            Assert.Equal(1, uploads);
            Assert.Contains(rows[3], list.Items.Cast<BatchCutRow>());
            Assert.Contains(rows[4], list.Items.Cast<BatchCutRow>());
            Assert.Contains(rows[6], list.Items.Cast<BatchCutRow>());
            Assert.Equal("source", File.ReadAllText(source));
            Assert.All(rows.Take(6), row => Assert.Equal("result", File.ReadAllText(row.Job.Request.OutputFilePath)));

            // Selecting a non-review column clears the approval selection; no failed/waiting job can be approved.
            list.SelectedItem = rows[3];
            AssertCount(1);
            failed.SelectedIndex = 0;
            Assert.Empty(list.SelectedItems);
            AssertCount(0);
            window.Enqueue(Make("waiting"), _ => throw new InvalidOperationException("Must not start"));
            AssertCount(0);
            RunOnDispatcher(async () => Assert.Equal(0, await window.ApproveSelectedAsync()));
            Assert.False(Assert.IsType<BatchCutRow>(Assert.Single(cut.Items.Cast<object>())).IsApproved);
            Assert.False(Assert.IsType<BatchCutRow>(Assert.Single(failed.Items.Cast<object>())).IsApproved);

            void AssertCount(int count)
            {
                Assert.Equal($"Ausgewählte Filme als persönlich geprüft freigeben ({count})", approve.Content);
                Assert.Equal(count > 0, approve.IsEnabled);
            }
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        BatchCutJob Make(string name) => new(CutEngineKind.Mp4Box,
            new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25));
    });

    [Fact]
    public void BatchB8SnapshotAndPartialFailuresNeverApproveOtherOrChangedFilms() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-b8-snapshot-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var window = new BatchCutWindow(() => true);
        try
        {
            foreach (var name in new[] { "valid", "missing", "changed", "locked", "revision", "late-selection" })
                window.Enqueue(new BatchCutJob(CutEngineKind.Mp4Box,
                    new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25)),
                    _ => new BatchTestEngine((request, _, _) =>
                    {
                        File.WriteAllText(request.OutputFilePath, "original");
                        return Task.CompletedTask;
                    }));
            RunOnDispatcher(window.StartWaitingAsync);
            var list = Get<ListBox>(window, "ReviewJobs");
            var rows = list.Items.Cast<BatchCutRow>().ToArray();
            string PathOf(int index) => rows[index].Job.Request.OutputFilePath;
            File.Move(PathOf(1), PathOf(1) + ".saved");
            var stamp = File.GetLastWriteTimeUtc(PathOf(2));
            File.WriteAllText(PathOf(2), "modified"); // Same length and timestamp: only the hash detects it.
            File.SetLastWriteTimeUtc(PathOf(2), stamp);
            using (var locked = new FileStream(PathOf(3), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                foreach (var row in rows.Take(5)) list.SelectedItems.Add(row);
                var button = Get<Button>(window, "ApproveButton");
                Assert.Equal("Ausgewählte Filme als persönlich geprüft freigeben (5)", button.Content);
                var changedSelection = false;
                // Change the selection and one job's status at the start of the command, after the snapshot.
                button.IsEnabledChanged += (_, e) =>
                {
                    if ((bool)e.NewValue || changedSelection) return;
                    changedSelection = true;
                    rows[4].SetRevision(true);
                    list.SelectedItems.Clear();
                    list.SelectedItem = rows[5];
                    Assert.False(button.IsEnabled);
                    Assert.Equal(0, window.ApproveSelectedAsync().GetAwaiter().GetResult());
                    Assert.False(window.ApproveReviewedAsync(rows[5]).GetAwaiter().GetResult());
                };
                RunOnDispatcher(async () => Assert.Equal(1, await window.ApproveSelectedAsync()));
                Assert.True(changedSelection);
                Assert.True(button.IsEnabled);
                Assert.Equal("Ausgewählte Filme als persönlich geprüft freigeben (1)", button.Content);
                Assert.True(rows[0].IsApproved);
                Assert.All(rows.Skip(1), row => Assert.False(row.IsApproved));
                Assert.DoesNotContain(rows[0], list.Items.Cast<BatchCutRow>());
                Assert.Equal(5, list.Items.Count);
                var status = Get<TextBlock>(window, "QueueStatus");
                Assert.Equal("Error", status.Tag);
                Assert.Equal(FontWeights.Bold, status.FontWeight);
                Assert.Contains("1 von 5 ausgewählten Filmen freigegeben.", status.Text);
                Assert.Contains("Die Ausgabedatei fehlt", status.Text);
                Assert.Contains("Die Ausgabedatei wurde verändert", status.Text);
                Assert.DoesNotContain(PathOf(5), status.Text);
                foreach (var index in new[] { 1, 2, 3, 4 }) Assert.Contains(PathOf(index), status.Text);
            }
            Assert.Equal("original", File.ReadAllText(PathOf(0)));
            Assert.Equal("original", File.ReadAllText(PathOf(1) + ".saved"));
            Assert.Equal("modified", File.ReadAllText(PathOf(2)));
            Assert.Equal("source", File.ReadAllText(source));
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
    });

    [Fact]
    public void BatchB8DoesNotOfferApprovalForRunningCancelledOrWaitingJobs() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-b8-running-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var window = new BatchCutWindow(() => true);
        try
        {
            window.Enqueue(Make("running"), _ => new BatchTestEngine(async (_, _, token) =>
            {
                started.SetResult();
                await Task.Delay(Timeout.InfiniteTimeSpan, token);
            }));
            window.Enqueue(Make("waiting"), _ => throw new InvalidOperationException("Next job must not start"));
            var cutting = Get<ListBox>(window, "CutJobs");
            var review = Get<ListBox>(window, "ReviewJobs");
            var failed = Get<ListBox>(window, "FailedJobs");
            var approve = Get<Button>(window, "ApproveButton");
            var running = (BatchCutRow)cutting.Items[0];
            RunOnDispatcher(async () =>
            {
                var run = window.StartWaitingAsync();
                await started.Task;
                using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
                while (running.State != BatchCutStatus.Running) await Task.Delay(10, timeout.Token);
                cutting.SelectedItem = running;
                Assert.False(approve.IsEnabled);
                Assert.Equal(0, await window.ApproveSelectedAsync());
                Assert.False(running.IsApproved);
                window.CancelRun();
                await run;
            });
            Assert.Empty(review.Items);
            Assert.Same(running, Assert.Single(failed.Items.Cast<object>()));
            Assert.Equal(BatchCutStatus.Cancelled, running.State);
            Assert.Equal("Error", running.StatusTone);
            AssertCounter(window, "Abgebrochen: 1", "#B91C1C");
            failed.SelectedItem = running;
            Assert.False(approve.IsEnabled);
            RunOnDispatcher(async () => Assert.Equal(0, await window.ApproveSelectedAsync()));
            var waiting = Assert.IsType<BatchCutRow>(Assert.Single(cutting.Items.Cast<object>()));
            cutting.SelectedItem = waiting;
            Assert.Equal(BatchCutStatus.NotStarted, waiting.State);
            Assert.False(approve.IsEnabled);
            Assert.False(running.IsApproved);
            Assert.False(waiting.IsApproved);
            Assert.True(window.HasOpenJobs);
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        BatchCutJob Make(string name) => new(CutEngineKind.Mp4Box,
            new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25));
    });

    [Fact]
    public void OwnCutlistUploadRequiresConsentAndKeepsApprovedResultOnFailure() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-upload-").FullName;
        var source = Path.Combine(root, "source.mp4");
        var cutlistPath = source + ".cutlist";
        File.WriteAllText(source, "Testquelle");
        var cuts = new[] { new KeepSegment(TimeSpan.Zero, TimeSpan.FromSeconds(1)) };
        var document = new CutlistDocument(new CutlistGeneralMetadata { ApplyToFile = "source.mp4", NoOfCuts = 1 },
            [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))],
            new CutlistInfoMetadata { Author = "Lokaler Autor", SuggestedMovieName = "Mein Film" });
        CutlistFileWriter.WriteSafely(cutlistPath, document);
        var original = File.ReadAllBytes(cutlistPath);
        var persisted = CutlistFileReader.Read(cutlistPath);
        var historyPath = Path.Combine(root, "history");
        var history = new CutAssistantNext.App.Services.CutlistUploadHistory(historyPath);
        Assert.Null(history.CaptureOwn(cutlistPath, persisted));
        history.RememberOwn(document);
        var upload = Assert.IsType<CutAssistantNext.App.Services.BatchCutlistUpload>(
            new CutAssistantNext.App.Services.CutlistUploadHistory(historyPath).CaptureOwn(cutlistPath, persisted));
        var calls = 0;
        var window = new BatchCutWindow(() => true, upload: request =>
        {
            Assert.Equal(upload, request);
            Assert.Equal("source.mp4.cutlist", request.FileName);
            if (++calls == 1) throw new IOException("Testserver nicht erreichbar");
            history.RememberUploaded(request.Fingerprint);
            return Task.FromResult(new CutAssistantNext.App.Services.CutlistUploadResult("42", "OK"));
        }, wasUploaded: history.WasUploaded);
        try
        {
            Enqueue("own-one", true);
            Enqueue("own-two", true);
            Enqueue("foreign", false);
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.Equal(3, window.CompletionNotice!.Ready);
            Assert.Equal(0, window.CompletionNotice.Decisions);
            var list = Get<ListBox>(window, "ReviewJobs");
            var first = Assert.IsType<BatchCutRow>(list.Items[0]);
            var other = Assert.IsType<BatchCutRow>(list.Items[1]);
            var foreign = Assert.IsType<BatchCutRow>(list.Items[2]);
            Assert.False(window.CanUploadReviewed(first));
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(first)));
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(other)));
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(foreign)));
            Assert.True(first.IsApproved);
            Assert.Equal(0, window.CompletionNotice!.Ready);
            Assert.False(window.HasOpenJobs);
            Assert.DoesNotContain("Cutlist-Schritte offen", window.CompletionNotice!.Detail);
            Assert.DoesNotContain(foreign, list.Items.Cast<BatchCutRow>());
            Assert.Empty(list.Items);
            var done = Get<ListBox>(window, "CompletedJobs");
            Assert.Equal(3, done.Items.Count);
            Assert.False(window.CanUploadReviewed(foreign));
            Assert.True(window.CanUploadReviewed(first));

            done.SelectedItem = first;
            Assert.Equal(Visibility.Visible, Get<Button>(window, "UploadCutlistButton").Visibility);
            RunOnDispatcher(async () => Assert.False(await window.UploadReviewedAsync(first, () => false)));
            Assert.Equal(0, calls);

            RunOnDispatcher(async () => Assert.False(await window.UploadReviewedAsync(first, () => true)));
            Assert.True(first.IsApproved);
            Assert.True(window.CanUploadReviewed(first));
            Assert.Contains("Upload fehlgeschlagen", first.UploadMessage);
            AssertCounter(window, "Cutlists hochgeladen: 0", "#64748B");
            RunOnDispatcher(async () => Assert.True(await window.UploadReviewedAsync(first, () => true)));
            Assert.True(first.IsApproved);
            Assert.Contains("Server-ID 42", first.UploadMessage);
            Assert.False(window.CanUploadReviewed(first));
            Assert.False(window.CanUploadReviewed(other));
            Assert.Empty(list.Items);
            Assert.Equal(3, done.Items.Count);
            Assert.Equal("Cutlist hochgeladen", first.FollowUpSummary);
            Assert.Equal("Cutlist hochgeladen", other.FollowUpSummary);
            Assert.False(window.HasOpenJobs);
            AssertCounter(window, "Freigegeben: 3", "#166534");
            AssertCounter(window, "Cutlists hochgeladen: 1", "#166534");
            Assert.True(new CutAssistantNext.App.Services.CutlistUploadHistory(historyPath).WasUploaded(upload.Fingerprint));
            Assert.Equal(original, File.ReadAllBytes(cutlistPath));
            Assert.Equal(2, calls);
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        void Enqueue(string name, bool own) => window.Enqueue(
            new BatchCutJob(CutEngineKind.Mp4Box,
                new CutRequest(source, Path.Combine(root, name + ".mp4"), cuts, 25))
            { SavedCutlistPath = cutlistPath, OwnCutlistUpload = own ? upload : null },
            _ => new BatchTestEngine((request, _, _) =>
            {
                File.WriteAllText(request.OutputFilePath, "Ergebnis");
                return Task.CompletedTask;
            }));
    });

    [Fact]
    public void BatchCutlistRevisionUploadsOnlyMatchingPersonallyReleasedVersionsAndCountsEachSuccess() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-upload-revision-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var identity = BatchSourceIdentity.Read(source);
        var plan = new CutPlan(TimeSpan.FromSeconds(10));
        plan.Add(new(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4)));
        var corrected = new CutPlan(TimeSpan.FromSeconds(10));
        corrected.Add(new(TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(4)));
        var naming = new CutAssistantNext.App.State.CutNamingState("{Title}",
            CutAssistantNext.Core.Naming.NameTemplateContextFactory.Create(source));
        var history = new CutlistUploadHistory(Path.Combine(root, "history"));
        var scope = CutlistUploadHistory.ServerScope("https://example.invalid/account/");
        var cutlistPath = source + ".cutlist";
        var sent = new List<string>();
        var failNext = false;
        var window = new BatchCutWindow(() => true, wasUploaded: history.WasUploaded, upload: upload =>
        {
            if (failNext) { failNext = false; throw new IOException("Testfehler"); }
            sent.Add(upload.Fingerprint);
            history.RememberUploaded(upload);
            return Task.FromResult(new CutlistUploadResult(sent.Count.ToString(), "OK"));
        }, editCutlist: (_, _, _) => true);
        try
        {
            var original = MakeDocument(plan, "Original");
            var first = Capture(original);
            window.Enqueue(MakeJob("original", plan, first), CreateEngine);
            window.Enqueue(MakeJob("foreign", plan, null, foreign: true), CreateEngine);
            RunOnDispatcher(window.StartWaitingAsync);
            var review = Get<ListBox>(window, "ReviewJobs");
            var done = Get<ListBox>(window, "CompletedJobs");
            var row = (BatchCutRow)review.Items[0];
            var foreignRow = (BatchCutRow)review.Items[1];
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(row)));
            RunOnDispatcher(async () => Assert.True(await window.UploadReviewedAsync(row, () => true)));
            AssertCounter(window, "Cutlists hochgeladen: 1", "#166534");
            Assert.Equal("Cutlist hochgeladen", row.FollowUpSummary);
            Assert.False(window.CanUploadReviewed(row));
            Assert.Same(row, Assert.Single(done.Items.Cast<object>()));
            Assert.True(window.CanEditCutlist(row));
            Assert.False(window.CanEditCutlist(foreignRow));

            var metadata = MakeDocument(plan, "Bewusst korrigierter Kommentar");
            var second = Capture(metadata);
            var range = CutlistRangeSnapshot.FromPlan(plan).Key;
            window.RefreshSavedCutlist(source, identity with { Length = identity.Length + 1 }, range, second, false);
            Assert.False(window.CanUploadReviewed(row));
            window.RefreshSavedCutlist(source, identity, CutlistRangeSnapshot.FromPlan(corrected).Key, second, false);
            Assert.False(window.CanUploadReviewed(row));
            window.RefreshSavedCutlist(source, identity, range, second, false, "other.cutlist", editorial: true);
            Assert.False(window.CanUploadReviewed(row));
            window.RefreshSavedCutlist(source, identity, range, second, false, cutlistPath, editorial: true);
            Assert.True(row.IsApproved);
            window.RefreshSavedCutlist(source, identity, range, null, false, cutlistPath, editorial: true);
            Assert.False(window.CanUploadReviewed(row));
            Assert.True(row.IsApproved);
            window.RefreshSavedCutlist(source, identity, range, second, false, cutlistPath, editorial: true);
            Assert.Equal("Cutlist geändert – Upload möglich", row.FollowUpSummary);
            Assert.True(window.CanUploadReviewed(row));
            Assert.Null(foreignRow.UploadCandidate);
            Assert.False(foreignRow.IsApproved);
            AssertCounter(window, "Cutlists hochgeladen: 1", "#166534");
            RunOnDispatcher(async () => Assert.False(await window.UploadReviewedAsync(row, () => false)));
            failNext = true;
            RunOnDispatcher(async () => Assert.False(await window.UploadReviewedAsync(row, () => true)));
            Assert.Equal("Cutlist geändert – Upload möglich", row.FollowUpSummary);
            AssertCounter(window, "Cutlists hochgeladen: 1", "#166534");
            RunOnDispatcher(async () => Assert.True(await window.UploadReviewedAsync(row, () => true)));
            Assert.Equal("Cutlist hochgeladen", row.FollowUpSummary);
            Assert.False(window.CanUploadReviewed(row));
            AssertCounter(window, "Cutlists hochgeladen: 2", "#166534");
            done.SelectedItem = row;
            window.RefreshSavedCutlist(source, identity, range, null, true);
            Assert.False(window.CanUploadReviewed(row));
            AssertCounter(window, "Cutlists hochgeladen: 2", "#166534");

            var revisedCut = MakeDocument(corrected, "Korrigierte Schnittgrenzen");
            var third = Capture(revisedCut);
            window.InvalidateReplacedCutlist(source, identity, CutlistRangeSnapshot.FromPlan(corrected).Key, cutlistPath);
            Assert.True(row.IsApproved);
            Assert.False(window.CanEditCutlist(row));
            Assert.Null(row.UploadCandidate);
            AssertCounter(window, "Cutlists hochgeladen: 2", "#166534");
            window.RefreshSavedCutlist(source, identity, CutlistRangeSnapshot.FromPlan(corrected).Key, third, false);
            Assert.False(window.CanUploadReviewed(row));
            window.Enqueue(MakeJob("korrektur", corrected, null), CreateEngine);
            RunOnDispatcher(window.StartWaitingAsync);
            var correctedRow = review.Items.Cast<BatchCutRow>().Single(r => r.Job.Request.OutputFilePath.EndsWith("korrektur.mp4"));
            window.RefreshSavedCutlist(source, identity, CutlistRangeSnapshot.FromPlan(corrected).Key, third, false);
            Assert.Equal("Cutlist geändert", correctedRow.FollowUpSummary);
            Assert.False(window.CanUploadReviewed(correctedRow));
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(correctedRow)));
            Assert.Equal("Cutlist geändert – Upload möglich", correctedRow.FollowUpSummary);
            RunOnDispatcher(async () => Assert.True(await window.UploadReviewedAsync(correctedRow, () => true)));
            Assert.Equal(3, sent.Distinct().Count());
            Assert.Equal(new[] { first.Fingerprint, second.Fingerprint, third.Fingerprint }, sent);
            AssertCounter(window, "Cutlists hochgeladen: 3", "#166534");
            Assert.Equal(2, done.Items.Count);
            Assert.Equal("result", File.ReadAllText(row.Job.Request.OutputFilePath));
            Assert.Equal("source", File.ReadAllText(source));
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        CutlistDocument MakeDocument(CutPlan cutPlan, string comment)
        {
            var cuts = CutlistKeepSegmentBuilder.Build(cutPlan);
            return new(new CutlistGeneralMetadata { ApplyToFile = Path.GetFileName(source), OriginalFileSizeBytes = identity.Length,
                NoOfCuts = cuts.Count }, cuts, new CutlistInfoMetadata { UserComment = comment, Author = "Ich" });
        }
        BatchCutlistUpload Capture(CutlistDocument document)
        {
            CutlistFileWriter.WriteSafely(cutlistPath, document, overwriteExisting: File.Exists(cutlistPath));
            history.RememberOwn(document);
            return Assert.IsType<BatchCutlistUpload>(history.CaptureOwn(cutlistPath, document, scope));
        }
        BatchCutJob MakeJob(string name, CutPlan cutPlan, BatchCutlistUpload? upload, bool foreign = false)
        {
            var work = new CutlistWorkState();
            if (foreign) work.Import(cutPlan, true, false, null, null, false);
            else work.Start(cutPlan);
            return new(CutEngineKind.Mp4Box, CutRequestFactory.Create(source, Path.Combine(root, name + ".mp4"), cutPlan))
            {
                OwnCutlistUpload = upload, SavedCutlistPath = foreign ? null : cutlistPath,
                EditorSnapshot = new(identity, cutPlan.MediaDuration, work.Capture(), naming, null, null, false, false),
            };
        }
        ICutEngine CreateEngine(IProgress<CutProgressUpdate> _) => new BatchTestEngine((request, _, _) =>
        {
            File.WriteAllText(request.OutputFilePath, "result");
            return Task.CompletedTask;
        });
    });

    [Fact]
    public void BatchKeepsCompletedRowsAndTreatsRatingAndUploadAsOptional()
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-follow-up-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var rating = new CutAssistantNext.App.Services.UsedCutlistRatingContext(
            CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source(), source);
        var calls = 0;
        var window = new BatchCutWindow(() => true, upload: _ => throw new InvalidOperationException(),
            rate: context => { Assert.Same(rating, context); return Task.FromResult(++calls == 2); });
        try
        {
            var rated = Make("rated", CutEngineKind.OtrCan) with { CutlistRating = rating };
            var skipped = Make("skipped", CutEngineKind.Mp4Box) with
            { OwnCutlistUpload = new("movie.cutlist", "movie.mp4", "owned", [1]) };
            foreach (var job in new[] { rated, skipped, Make("pending", CutEngineKind.Mp4Box) })
                window.Enqueue(job, _ => new BatchTestEngine((request, _, _) =>
                {
                    File.WriteAllText(request.OutputFilePath, "result");
                    return Task.CompletedTask;
                }));
            RunOnDispatcher(window.StartWaitingAsync);

            var list = Get<ListBox>(window, "ReviewJobs");
            var done = Get<ListBox>(window, "CompletedJobs");
            var ratedRow = (BatchCutRow)list.Items[0];
            var skippedRow = (BatchCutRow)list.Items[1];
            var pendingRow = (BatchCutRow)list.Items[2];
            Assert.True(window.CanRateReviewed(ratedRow));
            RunOnDispatcher(async () => Assert.False(await window.RateReviewedAsync(ratedRow)));
            Assert.False(ratedRow.IsApproved);
            Assert.Equal(1, calls);
            AssertCounter(window, "Cutlists bewertet: 0", "#64748B");
            RunOnDispatcher(async () => Assert.True(await window.RateReviewedAsync(ratedRow)));
            Assert.False(ratedRow.IsApproved); // A successful rating is not personal release either.
            Assert.Contains(ratedRow, list.Items.Cast<BatchCutRow>());
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(ratedRow)));
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(skippedRow)));
            Assert.Equal(1, window.CompletionNotice!.Ready);
            Assert.True(window.HasOpenJobs); // The third film still needs personal review.

            done.SelectedItem = skippedRow;
            Assert.Null(window.FindName("ContinueWithoutUploadButton"));
            Assert.True(window.CanUploadReviewed(skippedRow));
            Assert.Contains(skippedRow, done.Items.Cast<BatchCutRow>());

            Assert.DoesNotContain(ratedRow, list.Items.Cast<BatchCutRow>());
            RunOnDispatcher(async () => Assert.False(await window.RateReviewedAsync(ratedRow)));
            Assert.DoesNotContain(ratedRow, list.Items.Cast<BatchCutRow>());
            Assert.Single(list.Items);
            Assert.Equal(2, done.Items.Count);
            Assert.False(window.CanRateReviewed(ratedRow));
            AssertCounter(window, "Freigegeben: 2", "#166534");
            Assert.Equal("Cutlist-Bewertung gesendet.", Get<CutlistFeedbackBanner>(window, "RatingFeedback").SuccessMessage);
            list.SelectedItem = pendingRow;
            Assert.False(Get<Button>(window, "RemoveButton").IsEnabled);
            Get<Button>(window, "RemoveButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Contains(pendingRow, list.Items.Cast<BatchCutRow>());
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(pendingRow)));
            Assert.False(window.HasOpenJobs);
            Assert.True(window.CanUploadReviewed(skippedRow));
            done.SelectedItem = skippedRow;
            Assert.True(Get<Button>(window, "RemoveButton").IsEnabled);
            Get<Button>(window, "RemoveButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Empty(list.Items);
            Assert.Equal(2, done.Items.Count);
            Assert.DoesNotContain(skippedRow, done.Items.Cast<BatchCutRow>());
            Assert.False(window.CanUploadReviewed(skippedRow));
            RunOnDispatcher(async () => Assert.False(await window.UploadReviewedAsync(skippedRow, () => true)));
            Assert.Equal("result", File.ReadAllText(skipped.Request.OutputFilePath));
            Assert.Equal("source", File.ReadAllText(source));
            AssertCounter(window, "Freigegeben: 3", "#166534");
            AssertCounter(window, "Cutlists bewertet: 1", "#166534");

        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        BatchCutJob Make(string name, CutEngineKind engine) => new(engine,
            new CutRequest(source, Path.Combine(root, name + ".mp4"),
                [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25));
    });

    [Fact]
    public void BatchForeignCutlistsRemainInCompletedWithoutMandatoryRating()
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-foreign-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var rating = new CutAssistantNext.App.Services.UsedCutlistRatingContext(
            CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source(), source);
        var ratingDecisions = 0;
        var window = new BatchCutWindow(() => true, upload: _ => throw new InvalidOperationException(),
            rate: _ => Task.FromResult(++ratingDecisions == 2));
        try
        {
            Enqueue("Direkt vom Server", null, BatchCutlistStorage.Published, null);
            Enqueue("Lokale Kopie", "copy.cutlist", null, null);
            Enqueue("Metadaten bearbeitet", "metadata.cutlist", null, null);
            Enqueue("Schnitte zurückgesetzt", null, BatchCutlistStorage.Published, rating);
            RunOnDispatcher(window.StartWaitingAsync);
            var list = Get<ListBox>(window, "ReviewJobs");
            var rows = list.Items.Cast<BatchCutRow>().ToArray();
            Assert.Equal(4, rows.Length);
            foreach (var row in rows)
            {
                RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(row)));
                Assert.False(window.CanUploadReviewed(row));
            }

            var withRating = rows[^1];
            var done = Get<ListBox>(window, "CompletedJobs");
            Assert.False(window.HasOpenJobs);
            Assert.Equal(0, ratingDecisions);
            Assert.Empty(list.Items);
            Assert.Equal(4, done.Items.Count);
            RunOnDispatcher(async () => Assert.False(await window.RateReviewedAsync(withRating)));
            Assert.Equal(4, done.Items.Count);
            RunOnDispatcher(async () => Assert.True(await window.RateReviewedAsync(withRating)));
            Assert.Empty(list.Items);
            Assert.Equal(4, done.Items.Count);
            Assert.False(window.HasOpenJobs);
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        void Enqueue(string name, string? copy, BatchCutlistStorage? direct,
            CutAssistantNext.App.Services.UsedCutlistRatingContext? context) =>
            window.Enqueue(new BatchCutJob(CutEngineKind.Mp4Box,
                new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25))
            { SavedCutlistPath = copy, DirectCutlistMode = direct, CutlistRating = context },
                _ => new BatchTestEngine((request, _, _) =>
                {
                    File.WriteAllText(request.OutputFilePath, "result");
                    return Task.CompletedTask;
                }));
    });

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void TwoApprovedFilmsRemainInCompletedAndCountUniqueRatings(bool sharedRating) => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-b7-two-ratings-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var firstRating = new UsedCutlistRatingContext(CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source("12345"), source);
        var secondRating = sharedRating ? firstRating : new UsedCutlistRatingContext(
            CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source("67890"), source);
        var calls = 0;
        var window = new BatchCutWindow(() => true, rate: _ => { calls++; return Task.FromResult(true); });
        try
        {
            foreach (var (name, rating) in new[] { ("first", firstRating), ("second", secondRating), ("unapproved", firstRating) })
            {
                var job = new BatchCutJob(CutEngineKind.Mp4Box,
                    new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25))
                    { CutlistRating = rating };
                window.Enqueue(job, _ => new BatchTestEngine((request, _, _) =>
                {
                    File.WriteAllText(request.OutputFilePath, "result");
                    return Task.CompletedTask;
                }));
            }
            RunOnDispatcher(window.StartWaitingAsync);
            var list = Get<ListBox>(window, "ReviewJobs");
            var rows = list.Items.Cast<BatchCutRow>().ToArray();
            Assert.Equal(3, rows.Length);
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(rows[0])));
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(rows[1])));
            var done = Get<ListBox>(window, "CompletedJobs");
            Assert.Equal(2, done.Items.Count);
            RunOnDispatcher(async () => Assert.True(await window.RateReviewedAsync(rows[0])));
            Assert.DoesNotContain(rows[0], list.Items.Cast<BatchCutRow>());
            Assert.Equal(!sharedRating, window.CanRateReviewed(rows[1]));
            if (!sharedRating) RunOnDispatcher(async () => Assert.True(await window.RateReviewedAsync(rows[1])));
            Assert.Same(rows[2], Assert.Single(list.Items.Cast<object>()));
            Assert.False(rows[2].IsApproved);
            Assert.True(window.HasOpenJobs);
            Assert.Equal(sharedRating ? 1 : 2, calls);
            Assert.Equal(2, done.Items.Count);
            Assert.All(rows, row => Assert.Equal("Cutlist bewertet", row.FollowUpSummary));
            AssertCounter(window, $"Cutlists bewertet: {(sharedRating ? 1 : 2)}", "#166534");
            Assert.All(rows, row => Assert.Equal("result", File.ReadAllText(row.Job.Request.OutputFilePath)));
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
    });

    [Fact]
    public void TableauShowsVerifiedHistoryWithoutCountingItAsThisSessionsTransfers() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-tableau-history-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var window = new BatchCutWindow(() => true,
            upload: _ => throw new InvalidOperationException("No upload allowed"),
            rate: _ => throw new InvalidOperationException("No rating allowed"));
        try
        {
            var counters = Get<TextBlock>(window, "QueueCounters");
            Assert.Equal("Wartend: 0 | Prüfen: 0 | Überarbeitung: 0 | Freigegeben: 0 | Cutlists bewertet: 0 | Cutlists hochgeladen: 0 | Entscheidungen: 0 | Fehler: 0 | Abgebrochen: 0",
                string.Concat(counters.Inlines.OfType<Run>().Select(run => run.Text)));
            Assert.Equal(FontWeights.Bold, counters.FontWeight);
            Assert.All(counters.Inlines.OfType<Run>().Where(run => run.Text != " | "),
                run => Assert.Equal(Color.FromRgb(0x64, 0x74, 0x8B), Assert.IsType<SolidColorBrush>(run.Foreground).Color));
            var job = new BatchCutJob(CutEngineKind.Mp4Box,
                new CutRequest(source, Path.Combine(root, "result.mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25))
                { CutlistAlreadyRated = true, CutlistAlreadyUploaded = true };
            window.Enqueue(job, _ => new BatchTestEngine((request, _, _) =>
            {
                File.WriteAllText(request.OutputFilePath, "result");
                return Task.CompletedTask;
            }));
            RunOnDispatcher(window.StartWaitingAsync);
            var review = Get<ListBox>(window, "ReviewJobs");
            var row = Assert.IsType<BatchCutRow>(Assert.Single(review.Items.Cast<object>()));
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(row)));
            var done = Get<ListBox>(window, "CompletedJobs");
            done.SelectedItem = row;
            Assert.Equal("Cutlist bewertet · Cutlist hochgeladen", row.FollowUpSummary);
            Assert.False(window.CanRateReviewed(row));
            Assert.False(window.CanUploadReviewed(row));
            AssertCounter(window, "Cutlists bewertet: 0", "#64748B");
            AssertCounter(window, "Cutlists hochgeladen: 0", "#64748B");
            AssertCounter(window, "Freigegeben: 1", "#166534");
            Assert.False(window.HasOpenJobs);
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
    });

    private static void AssertCounter(BatchCutWindow window, string label, string color)
    {
        var counters = Get<TextBlock>(window, "QueueCounters");
        Assert.Equal(FontWeights.Bold, counters.FontWeight);
        var run = Assert.Single(counters.Inlines.OfType<Run>(), run => run.Text == label);
        Assert.Equal((Color)ColorConverter.ConvertFromString(color), Assert.IsType<SolidColorBrush>(run.Foreground).Color);
    }

    [Fact]
    public void Build79BatchUploadConfirmsOnceProtectsSnapshotsAndReportsEachResult() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-b79-upload-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var sent = new List<string>();
        var confirmations = 0;
        var window = new BatchCutWindow(() => true, upload: upload =>
        {
            sent.Add(upload.Fingerprint);
            return upload.Fingerprint == "failed" ? throw new IOException("Testfehler") : Task.FromResult(new CutlistUploadResult("42", "OK"));
        });
        try
        {
            foreach (var name in new[] { "ok", "failed", "changed", "unselected", "unapproved" })
            {
                var job = new BatchCutJob(CutEngineKind.Mp4Box,
                    new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25))
                    { OwnCutlistUpload = new(name + ".cutlist", "movie.mp4", name, [1]) };
                window.Enqueue(job, _ => new BatchTestEngine((request, _, _) =>
                {
                    File.WriteAllText(request.OutputFilePath, "result");
                    return Task.CompletedTask;
                }));
            }
            RunOnDispatcher(window.StartWaitingAsync);
            var review = Get<ListBox>(window, "ReviewJobs");
            var rows = review.Items.Cast<BatchCutRow>().ToArray();
            foreach (var row in rows.Take(4)) RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(row)));
            var done = Get<ListBox>(window, "CompletedJobs");
            foreach (var row in rows.Take(3)) done.SelectedItems.Add(row);
            Assert.Equal("Ausgewählte Cutlists hochladen (3)", Get<Button>(window, "UploadCutlistButton").Content);
            RunOnDispatcher(async () => Assert.Equal(0, await window.UploadSelectedAsync(() => { confirmations++; return false; })));
            Assert.Empty(sent);
            RunOnDispatcher(async () => Assert.Equal(1, await window.UploadSelectedAsync(() =>
            {
                confirmations++;
                rows[2].UpdateUploadCandidate(new("changed.cutlist", "movie.mp4", "new-revision", [2]), false);
                done.SelectedItem = rows[3]; // neither selection change nor a new revision extends consent
                return true;
            })));
            Assert.Equal(2, confirmations);
            Assert.Equal(new[] { "ok", "failed" }, sent);
            Assert.Contains("Server-ID 42", rows[0].UploadMessage);
            Assert.Contains("Testfehler", rows[1].UploadMessage);
            Assert.Contains(rows[2].RevisionNotes, message => message.Contains("nicht ausgeführt"));
            Assert.True(window.CanUploadReviewed(rows[2]));
            Assert.False(window.CanUploadReviewed(rows[0]));
            Assert.False(window.CanUploadReviewed(rows[4]));
            Assert.Equal("Error", Get<TextBlock>(window, "UploadFeedback").Tag);
            AssertCounter(window, "Cutlists hochgeladen: 1", "#166534");
            Assert.Equal(4, done.Items.Count);
            Assert.Single(review.Items);
            // Removing completed entries is independent of follow-up actions and keeps all files/session counts.
            Assert.Equal(4, window.RemoveCompleted());
            Assert.Empty(done.Items);
            Assert.Same(rows[4], Assert.Single(review.Items.Cast<BatchCutRow>()));
            Assert.All(rows, row => Assert.Equal("result", File.ReadAllText(row.Job.Request.OutputFilePath)));
            Assert.Equal("source", File.ReadAllText(source));
            AssertCounter(window, "Freigegeben: 4", "#166534");
            AssertCounter(window, "Cutlists hochgeladen: 1", "#166534");
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
    });

    [Fact]
    public void Build79BatchProgressKeepsCounterRunsSelectionAndBackgroundSession() => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-b79-refresh-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var entered = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finish = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var window = new BatchCutWindow(() => true) { ShowActivated = false, ShowInTaskbar = false };
        try
        {
            BatchCutJob Make(string name) => new(CutEngineKind.Mp4Box,
                new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25));
            window.Show();
            window.Enqueue(Make("first"), _ => new BatchTestEngine((request, _, _) =>
            {
                File.WriteAllText(request.OutputFilePath, "result");
                return Task.CompletedTask;
            }));
            window.Enqueue(Make("second"), _ => new BatchTestEngine(async (request, progress, token) =>
            {
                progress!.Report(new(CutProgressKind.Progress, "Testschritt") { Percentage = 12 });
                entered.SetResult();
                await finish.Task.WaitAsync(token);
                progress.Report(new(CutProgressKind.Progress, "Testschritt") { Percentage = 90 });
                File.WriteAllText(request.OutputFilePath, "result");
            }));
            var review = Get<ListBox>(window, "ReviewJobs");
            var counters = Get<TextBlock>(window, "QueueCounters");
            var runs = counters.Inlines.OfType<Run>().ToArray();
            var operation = window.Dispatcher.Invoke(window.StartWaitingAsync);
            RunOnDispatcher(async () => { await entered.Task; await Task.Delay(400); });
            var first = Assert.IsType<BatchCutRow>(Assert.Single(review.Items));
            review.SelectedItem = first;
            var protocol = Get<TextBox>(window, "ProtocolBox");
            protocol.Select(0, 7);
            Assert.Equal("In den Hintergrund", Get<Button>(window, "CloseButton").Content);
            Get<Button>(window, "CloseButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.False(window.IsVisible);
            Assert.True(window.IsRunning);
            window.Show();
            Assert.Same(first, review.SelectedItem);
            finish.SetResult();
            RunOnDispatcher(() => operation);
            Assert.Equal(2, review.Items.Count);
            Assert.Same(first, review.SelectedItem);
            Assert.Equal(7, protocol.SelectionLength);
            Assert.Equal(runs, counters.Inlines.OfType<Run>().ToArray());
            AssertCounter(window, "Prüfen: 2", "#000000");
            Assert.False(first.IsApproved);
            Assert.Equal(0, window.RemoveCompleted());
        }
        finally
        {
            finish.TrySetResult();
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
    });

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void ApprovedRowCanBeRemovedWithoutSendingOptionalActions(bool withUpload) => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-b7-remove-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        var cutlist = source + ".cutlist";
        File.WriteAllText(source, "source");
        File.WriteAllText(cutlist, "cutlist");
        var rating = new UsedCutlistRatingContext(CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source(), source);
        var calls = 0;
        var window = new BatchCutWindow(() => true,
            upload: _ => { calls++; return Task.FromResult(new CutlistUploadResult("42", "OK")); },
            rate: _ => { calls++; return Task.FromResult(true); });
        try
        {
            var job = new BatchCutJob(CutEngineKind.Mp4Box,
                new CutRequest(source, Path.Combine(root, "result.mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25))
            {
                SavedCutlistPath = cutlist,
                CutlistRating = rating,
                OwnCutlistUpload = withUpload ? new("movie.cutlist", "movie.mp4", "owned", [1]) : null
            };
            window.Enqueue(job, _ => new BatchTestEngine((request, _, _) =>
            {
                File.WriteAllText(request.OutputFilePath, "result");
                return Task.CompletedTask;
            }));
            RunOnDispatcher(window.StartWaitingAsync);
            var list = Get<ListBox>(window, "ReviewJobs");
            var row = Assert.IsType<BatchCutRow>(Assert.Single(list.Items.Cast<object>()));
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(row)));
            Assert.False(window.HasOpenJobs);
            var done = Get<ListBox>(window, "CompletedJobs");
            done.SelectedItem = row;
            Assert.True(Get<Button>(window, "RemoveButton").IsEnabled);
            Assert.True(window.CanRateReviewed(row));
            Get<Button>(window, "RemoveButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Empty(list.Items);
            Assert.Empty(done.Items);
            RunOnDispatcher(async () => Assert.False(await window.RateReviewedAsync(row)));
            RunOnDispatcher(async () => Assert.False(await window.UploadReviewedAsync(row, () => true)));
            Assert.Equal(0, calls);
            Assert.True(row.IsApproved);
            Assert.False(window.HasOpenJobs);
            Assert.Equal("source", File.ReadAllText(source));
            Assert.Equal("cutlist", File.ReadAllText(cutlist));
            Assert.Equal("result", File.ReadAllText(job.Request.OutputFilePath));
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
    });

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void OnlyRunningServerActionCountsAsOpenAfterPersonalApproval(bool ratingAction) => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-b7-running-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var rating = new UsedCutlistRatingContext(CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source(), source);
        var started = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var finish = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var calls = 0;
        var window = new BatchCutWindow(() => true,
            upload: async _ => { calls++; started.SetResult(); await finish.Task; return new("42", "OK"); },
            rate: async _ => { calls++; started.SetResult(); await finish.Task; return true; });
        try
        {
            var job = new BatchCutJob(CutEngineKind.Mp4Box,
                new CutRequest(source, Path.Combine(root, "result.mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25))
            {
                CutlistRating = ratingAction ? rating : null,
                OwnCutlistUpload = ratingAction ? null : new("movie.cutlist", "movie.mp4", "owned", [1])
            };
            window.Enqueue(job, _ => new BatchTestEngine((request, _, _) =>
            {
                File.WriteAllText(request.OutputFilePath, "result");
                return Task.CompletedTask;
            }));
            RunOnDispatcher(window.StartWaitingAsync);
            var row = (BatchCutRow)Get<ListBox>(window, "ReviewJobs").Items[0];
            RunOnDispatcher(async () => Assert.True(await window.ApproveReviewedAsync(row)));
            var list = Get<ListBox>(window, "CompletedJobs");
            list.SelectedItem = row;
            Assert.True(Get<Button>(window, "RemoveButton").IsEnabled);
            Assert.False(window.HasOpenJobs);
            Assert.Equal(0, calls);
            RunOnDispatcher(async () =>
            {
                var operation = ratingAction ? window.RateReviewedAsync(row) : window.UploadReviewedAsync(row, () => true);
                await started.Task;
                Assert.True(window.HasOpenJobs);
                Assert.False(Get<Button>(window, "RemoveButton").IsEnabled);
                Assert.False(Get<Button>(window, "RemoveCompletedButton").IsEnabled);
                Assert.Equal(0, window.RemoveCompleted());
                Get<Button>(window, "RemoveButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Same(row, Assert.Single(list.Items.Cast<object>()));
                Assert.False(await window.RateReviewedAsync(row));
                Assert.False(await window.UploadReviewedAsync(row, () => true));
                finish.SetResult();
                Assert.True(await operation);
            });
            Assert.False(window.HasOpenJobs);
            Assert.True(row.IsApproved);
            Assert.Equal(1, calls);
            Assert.Same(row, Assert.Single(list.Items.Cast<object>()));
            AssertCounter(window, ratingAction ? "Cutlists bewertet: 1" : "Cutlists hochgeladen: 1", "#166534");
        }
        finally
        {
            finish.TrySetResult();
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
    });

    [Fact]
    public void ConfirmedBatchFallbackKeepsRequestAndDoesNotStartBeforeBatchStart()
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-fallback-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var attempts = new List<BatchCutJob>();
        var job = new BatchCutJob(CutEngineKind.OtrCan,
            new CutRequest(source, Path.Combine(root, "result.mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))]))
        {
            SavedCutlistPath = Path.Combine(root, "saved.cutlist"),
            CutlistRating = new(CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source(), source),
            OwnCutlistUpload = new("saved.cutlist", "movie.mp4", "test", [1]),
        };
        var window = new BatchCutWindow(() => true, captureEngines: () => (attempt, _) =>
        {
            attempts.Add(attempt);
            return new BatchTestEngine((request, _, _) =>
            {
                File.WriteAllText(request.OutputFilePath, "result");
                return Task.CompletedTask;
            });
        });
        try
        {
            window.Enqueue(job, initialDecision: new("Tonfehler", [], CanUseMp4Box: true, IsAudioDecision: true));
            var decision = Assert.IsType<BatchCutRow>(Assert.Single(Get<ListBox>(window, "DecisionJobs").Items.Cast<object>()));
            Assert.False(window.RequeueMp4BoxFallback(decision, () => false));
            Assert.True(window.RequeueMp4BoxFallback(decision, () => true));
            Assert.Empty(attempts);
            RunOnDispatcher(window.StartWaitingAsync);
            var attempt = Assert.Single(attempts);
            Assert.Equal(CutEngineKind.Mp4Box, attempt.Engine);
            Assert.True(attempt.UseMp4BoxFallback);
            Assert.Same(job.Request, attempt.Request);
            Assert.Same(job.OwnCutlistUpload, attempt.OwnCutlistUpload);
            Assert.Same(job.CutlistRating, attempt.CutlistRating);
            Assert.Equal(job.SavedCutlistPath, attempt.SavedCutlistPath);
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
    });

    [Fact]
    public void BatchRevisionBlocksApprovalAndPreservesPreviousOutputAndProtocol()
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-revision-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var opened = false;
        BatchCutJob? restored = null;
        var window = new BatchCutWindow(() => true, revise: job =>
        {
            restored = job;
            return Task.FromResult(opened);
        });
        var naming = new CutAssistantNext.App.State.CutNamingState("{Title}",
            CutAssistantNext.Core.Naming.NameTemplateContextFactory.Create(source));
        var job = Make("original") with
        {
            EditorSnapshot = new(BatchSourceIdentity.Read(source), TimeSpan.FromSeconds(2),
                new CutAssistantNext.App.Services.CutlistWorkState().Capture(), naming, null, null, false, false),
            DirectCutlistMode = BatchCutlistStorage.Modified,
        };
        var engine = new BatchTestEngine((request, _, _) =>
        {
            File.WriteAllText(request.OutputFilePath, "result");
            return Task.CompletedTask;
        });
        try
        {
            window.Enqueue(job, _ => engine);
            RunOnDispatcher(window.StartWaitingAsync);
            var list = Get<ListBox>(window, "ReviewJobs");
            var row = Assert.IsType<BatchCutRow>(Assert.Single(list.Items.Cast<object>()));
            RunOnDispatcher(async () => Assert.False(await window.OpenRevisionAsync(row)));
            Assert.False(row.UnderRevision);
            opened = true;
            RunOnDispatcher(async () => Assert.True(await window.OpenRevisionAsync(row)));
            Assert.Same(job, restored);
            Assert.True(row.UnderRevision);
            RunOnDispatcher(async () => Assert.False(await window.ApproveReviewedAsync(row)));
            window.EndRevision(job.Id);
            Assert.False(row.UnderRevision);
            RunOnDispatcher(async () => Assert.True(await window.OpenRevisionAsync(row)));

            var failed = Make("failed") with { PreviousJobId = job.Id };
            window.Enqueue(failed, _ => new BatchTestEngine((_, _, _) => throw new IOException("Korrektur fehlgeschlagen")),
                revisionOf: job.Id);
            RunOnDispatcher(window.StartWaitingAsync);
            var failure = Assert.IsType<BatchCutRow>(Assert.Single(Get<ListBox>(window, "FailedJobs").Items.Cast<object>()));
            Assert.False(window.ReturnToPrevious(failure, () => false));
            Assert.Empty(list.Items);
            Assert.True(window.ReturnToPrevious(failure, () => true));
            Assert.Same(row, Assert.Single(list.Items.Cast<object>()));
            Assert.False(row.UnderRevision);
            Assert.False(row.IsApproved);
            Assert.Contains("Korrektur fehlgeschlagen", row.DescribeProtocol());
            Assert.Equal("result", File.ReadAllText(job.Request.OutputFilePath));
            RunOnDispatcher(async () => Assert.True(await window.OpenRevisionAsync(row)));

            var corrected = Make("corrected") with { PreviousJobId = job.Id };
            window.Enqueue(corrected, _ => engine, revisionOf: job.Id);
            Assert.Empty(list.Items);
            Assert.Equal("result", File.ReadAllText(job.Request.OutputFilePath));
            RunOnDispatcher(window.StartWaitingAsync);
            var revised = Assert.IsType<BatchCutRow>(Assert.Single(list.Items.Cast<object>()));
            Assert.Equal(corrected.Id, revised.Job.Id);
            Assert.Contains(job.Id.ToString(), revised.DescribeProtocol());
            Assert.Contains(job.Request.OutputFilePath, revised.DescribeProtocol());
            Assert.Contains("Korrektur fehlgeschlagen", revised.DescribeProtocol());
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        BatchCutJob Make(string name) => new(CutEngineKind.OtrCan,
            new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))]));
    });

    [Fact]
    public void AudioPopupShowsTheFilmAndProvenGapAndKeepsDetailsAndRefusalSeparate()
        => OnUiThread(_ =>
    {
        var choices = 0;
        var decision = new BatchCutDecision("Diagnose", [], CanUseMp4Box: true, IsAudioDecision: true, AudioGap: new(1, 23.5m));
        var dialog = new BatchAudioDecisionDialog("Beispielfilm.mp4", decision, "Vollständiges Protokoll\nTonspur 1",
            _ => { choices++; return true; }) { ShowActivated = false };
        dialog.Show();
        Assert.Equal("Beispielfilm.mp4", Assert.IsType<TextBlock>(dialog.DecisionView.FindName("FilmName")).Text);
        Assert.Contains(23.5m.ToString(CultureInfo.CurrentCulture) + " Millisekunden", Assert.IsType<TextBlock>(dialog.DecisionView.FindName("DiagnosisText")).Text);
        Assert.Equal(Visibility.Visible, Assert.IsType<Button>(dialog.DecisionView.FindName("RetryButton")).Visibility);
        Assert.Equal(Visibility.Collapsed, Assert.IsType<Button>(dialog.DecisionView.FindName("RepairButton")).Visibility);
        Assert.IsType<Button>(dialog.DecisionView.FindName("DetailsButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.Equal("Vollständiges Protokoll\nTonspur 1", Assert.IsType<TextBox>(dialog.DecisionView.FindName("Protocol")).Text);
        Assert.Equal(Visibility.Visible, Assert.IsType<TextBox>(dialog.DecisionView.FindName("Protocol")).Visibility);
        Assert.IsType<Button>(dialog.DecisionView.FindName("CancelButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        Assert.False(dialog.IsVisible);
        Assert.Equal(0, choices);
        Assert.DoesNotContain("Millisekunden", BatchAudioDecisionDialog.DescribeProblem(null));
    });

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void LightAudioPopupShowsOnlyAvailableAlternativesWithMatchingLabels(bool tracksAvailable, bool mp4Available)
        => OnUiThread(_ =>
    {
        var choices = new List<AudioRecoveryChoice>();
        var decision = new BatchCutDecision("Kanalprüfung fehlgeschlagen", [], CanUseMp4Box: mp4Available,
            VerifiedTracks: tracksAvailable ? "AC-3 entfällt; AAC bleibt" : null, IsAudioDecision: true,
            LightFailureDiagnosis: "otr-can Light: Kanalprüfung fehlgeschlagen");
        var dialog = new BatchAudioDecisionDialog("Beispielfilm.mp4", decision, "Technisches Protokoll",
            choice => { choices.Add(choice); return true; }) { ShowActivated = false };
        dialog.Show();
        Assert.Contains("otr-can Light", dialog.Title);
        Assert.Equal(dialog.Title, Assert.IsType<TextBlock>(dialog.DecisionView.FindName("HeadingText")).Text);
        var question = Assert.IsType<TextBlock>(dialog.DecisionView.FindName("DecisionQuestion"));
        Assert.Equal("Wie möchtest Du den Film schneiden?", question.Text);
        Assert.Equal(tracksAvailable || mp4Available ? Visibility.Visible : Visibility.Collapsed, question.Visibility);
        var tracks = Assert.IsType<Button>(dialog.DecisionView.FindName("TrackButton"));
        var mp4 = Assert.IsType<Button>(dialog.DecisionView.FindName("RetryButton"));
        Assert.Equal(tracksAvailable ? Visibility.Visible : Visibility.Collapsed, tracks.Visibility);
        Assert.Equal(mp4Available ? Visibility.Visible : Visibility.Collapsed, mp4.Visibility);
        Assert.Equal(tracks.Width, mp4.Width);
        var trackTexts = Assert.IsType<StackPanel>(tracks.Content).Children.OfType<TextBlock>().Select(text => text.Text);
        var mp4Texts = Assert.IsType<StackPanel>(mp4.Content).Children.OfType<TextBlock>().Select(text => text.Text);
        Assert.Equal(new[] { "Fehlerhafte Tonspur abwählen", "Framegenauer Schnitt mit otr-can Light" }, trackTexts);
        Assert.Equal(new[] { "Alle Tonspuren behalten", "Keyframebasierter Schnitt mit MP4Box" }, mp4Texts);
        if (tracksAvailable) Assert.Contains("AC-3 entfällt; AAC bleibt", Assert.IsType<TextBlock>(dialog.DecisionView.FindName("TrackStatusText")).Text);
        Assert.Equal(mp4Available ? Visibility.Visible : Visibility.Collapsed, Assert.IsType<TextBlock>(dialog.DecisionView.FindName("Mp4BoxHintText")).Visibility);
        Assert.Equal("Abbrechen", Assert.IsType<Button>(dialog.DecisionView.FindName("CancelButton")).Content);
        if (tracksAvailable || mp4Available)
        {
            (tracksAvailable ? tracks : mp4).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(tracksAvailable ? AudioRecoveryChoice.RetainVerifiedTracks : AudioRecoveryChoice.Mp4Box, Assert.Single(choices));
        }
        else
        {
            Assert.IsType<Button>(dialog.DecisionView.FindName("CancelButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Empty(choices);
        }
        Assert.False(dialog.IsVisible);
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void AudioChoiceWhileBatchIsRunningWaitsForTheNextStart(bool light)
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-audio-deferred-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var hold = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var running = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var attempts = new List<string>();
        var window = new BatchCutWindow(() => true, captureEngines: () => (job, _) =>
            new BatchTestEngine(async (request, _, _) =>
            {
                attempts.Add(request.OutputFilePath);
                if (job.Engine == CutEngineKind.OtrCan)
                {
                    running.SetResult();
                    await hold.Task;
                }
                File.WriteAllText(request.OutputFilePath, "result");
            }));
        try
        {
            var decision = Make("audio-error");
            var other = Make("other");
            window.Enqueue(decision, initialDecision: new("Tonfehler", [], CanUseMp4Box: true, IsAudioDecision: true, CanUseOtrCanLight: light));
            window.Enqueue(other);
            var row = Assert.IsType<BatchCutRow>(Assert.Single(Get<ListBox>(window, "DecisionJobs").Items.Cast<object>()));
            RunOnDispatcher(async () =>
            {
                var active = window.StartWaitingAsync();
                await running.Task;
                Assert.False(window.RequeueAudioChoice(row, AudioRecoveryChoice.RepairAacGaps));
                Assert.True(window.RequeueAudioChoice(row, light ? AudioRecoveryChoice.OtrCanLight : AudioRecoveryChoice.Mp4Box));
                Assert.Equal(other.Request.OutputFilePath, Assert.Single(attempts));
                hold.TrySetResult();
                await active;
                Assert.Single(attempts);
            });
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.Equal(new[] { other.Request.OutputFilePath, decision.Request.OutputFilePath }, attempts);
        }
        finally
        {
            hold.TrySetResult();
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        BatchCutJob Make(string name) => new(CutEngineKind.OtrCan,
            new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))]));
    });

    [Fact]
    public void FrameTimeChoiceRequeuesOnlyAffectedJobForNextStart()
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-frame-time-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var hold = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var running = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var attempts = new List<BatchCutJob>();
        var window = new BatchCutWindow(() => true, captureEngines: () => (job, _) =>
            new BatchTestEngine(async (request, _, _) =>
            {
                attempts.Add(job);
                if (job.Engine == CutEngineKind.OtrCan) { running.SetResult(); await hold.Task; }
                File.WriteAllText(request.OutputFilePath, "result");
            }));
        try
        {
            var affected = Make("frame-error") with { Engine = CutEngineKind.OtrCanLight };
            var other = Make("other");
            var evidence = new FrameTimeFallbackEvidence(affected.Request, new(1, 1, "hash"), null, false, "index", "times", "keys");
            var offer = new FrameTimeFallbackOffer(new(true, new InvalidDataException("Bildzeitfehler"), evidence), true, null);
            window.Enqueue(affected, initialDecision: new(offer.Diagnosis, [], CanUseMp4Box: true, FrameTimeOffer: offer));
            window.Enqueue(other);
            var row = Assert.IsType<BatchCutRow>(Assert.Single(Get<ListBox>(window, "DecisionJobs").Items.Cast<object>()));
            RunOnDispatcher(async () =>
            {
                var active = window.StartWaitingAsync();
                await running.Task;
                Assert.False(window.RequeueAudioChoice(row, AudioRecoveryChoice.RetainVerifiedTracks));
                Assert.True(window.RequeueAudioChoice(row, AudioRecoveryChoice.Mp4Box));
                Assert.False(window.RequeueAudioChoice(row, AudioRecoveryChoice.Mp4Box));
                Assert.Equal(other.Id, Assert.Single(attempts).Id);
                hold.TrySetResult();
                await active;
                Assert.Single(attempts);
            });
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.Equal(2, attempts.Count);
            Assert.Equal(affected.Id, attempts[1].Id);
            Assert.Equal(CutEngineKind.Mp4Box, attempts[1].Engine);
            Assert.Same(offer, attempts[1].FrameTimeConsent);
            Assert.Same(affected.Request, attempts[1].Request);
        }
        finally
        {
            hold.TrySetResult();
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }
        BatchCutJob Make(string name) => new(CutEngineKind.OtrCan,
            new CutRequest(source, Path.Combine(root, name + ".mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 50));
    });

    [Fact]
    public void PersonallyReviewedSingleCorrectionFinishesOnlyOneBatchJobAndKeepsBothFiles()
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-single-correction-").FullName;
        var source = Path.Combine(root, "source.mp4");
        File.WriteAllText(source, "source");
        var plan = new CutAssistantNext.Core.Editing.CutPlan(TimeSpan.FromSeconds(2));
        var naming = new CutAssistantNext.App.State.CutNamingState("{Title}",
            CutAssistantNext.Core.Naming.NameTemplateContextFactory.Create(source));
        var previous = Make("previous");
        var corrected = Make("corrected") with { PreviousJobId = previous.Id };
        var reviews = 0;
        var approvals = 0;
        var ratings = 0;
        var uploads = 0;
        var window = new BatchCutWindow(() => true,
            review: (item, _) =>
            {
                Assert.Equal(corrected.Request.OutputFilePath, item.Completion.OutputFilePath);
                item.SetReady(true); // Test double for a successful player load, not personal approval.
                reviews++;
                return Task.CompletedTask;
            }, upload: _ => { uploads++; return Task.FromResult(new CutAssistantNext.App.Services.CutlistUploadResult("42", "ok")); },
            rate: _ => { ratings++; return Task.FromResult(true); }, revise: _ => Task.FromResult(true),
            completeRevision: (id, _) => { Assert.Equal(previous.Id, id); approvals++; });
        try
        {
            window.Enqueue(previous, _ => new BatchTestEngine((request, _, _) =>
            {
                File.WriteAllText(request.OutputFilePath, "previous output");
                return Task.CompletedTask;
            }));
            RunOnDispatcher(window.StartWaitingAsync);
            var list = Get<ListBox>(window, "ReviewJobs");
            var row = Assert.IsType<BatchCutRow>(Assert.Single(list.Items.Cast<object>()));
            RunOnDispatcher(async () => Assert.True(await window.OpenRevisionAsync(row)));
            File.WriteAllText(corrected.Request.OutputFilePath, "corrected output");
            var correctionResult = CutResult.Planned(corrected.Request.OutputFilePath, corrected.Request.KeepSegments);
            CutOutputIdentity? reviewIdentity = null;
            RunOnDispatcher(async () => reviewIdentity = await CutReviewOutput.CaptureAsync(correctionResult, correctionResult.OutputFilePath));
            var correction = new SingleBatchCorrection(corrected, correctionResult,
                BatchSourceIdentity.Read(corrected.Request.OutputFilePath), reviewIdentity);
            window.RecordSingleAttempt(previous.Id, "Einzelprotokoll", correction);
            RunOnDispatcher(async () => Assert.False(await window.ApproveSingleCorrectionAsync(row)));
            RunOnDispatcher(async () => Assert.False(await window.ApproveReviewedAsync(row)));
            RunOnDispatcher(async () => Assert.True(await window.ReviewSingleCorrectionAsync(row)));
            Assert.False(row.IsApproved);
            Assert.True(row.UnderRevision);
            RunOnDispatcher(async () => Assert.True(await window.ApproveSingleCorrectionAsync(row)));
            RunOnDispatcher(async () => Assert.False(await window.ApproveSingleCorrectionAsync(row)));
            RunOnDispatcher(async () => Assert.False(await window.ApproveReviewedAsync(row)));
            Assert.Empty(list.Items);
            var done = Get<ListBox>(window, "CompletedJobs");
            var approved = Assert.IsType<BatchCutRow>(Assert.Single(done.Items.Cast<object>()));
            Assert.True(approved.IsApproved);
            Assert.Equal(corrected.Id, approved.Job.Id);
            Assert.Contains("Einzelprotokoll", approved.DescribeProtocol());
            Assert.Contains(previous.Request.OutputFilePath, approved.DescribeProtocol());
            RunOnDispatcher(async () => Assert.True(await window.RateReviewedAsync(approved)));
            Assert.Same(approved, Assert.Single(done.Items.Cast<object>()));
            RunOnDispatcher(async () => Assert.True(await window.UploadReviewedAsync(approved, () => true)));
            RunOnDispatcher(async () => Assert.False(await window.RateReviewedAsync(approved)));
            RunOnDispatcher(async () => Assert.False(await window.UploadReviewedAsync(approved, () => true)));
            Assert.Empty(list.Items);
            Assert.Same(approved, Assert.Single(done.Items.Cast<object>()));
            Assert.Equal(1, approvals);
            Assert.Equal(1, reviews);
            Assert.Equal(1, ratings);
            Assert.Equal(1, uploads);
            Assert.Equal("previous output", File.ReadAllText(previous.Request.OutputFilePath));
            Assert.Equal("corrected output", File.ReadAllText(corrected.Request.OutputFilePath));
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        BatchCutJob Make(string name) => new(CutEngineKind.OtrCan,
            CutRequestFactory.Create(source, Path.Combine(root, name + ".mp4"), plan))
        {
            CutlistRating = new(CutAssistantNext.App.Tests.Services.CutlistRatingTests.Source(), source),
            OwnCutlistUpload = new("movie.cutlist", "source.mp4", "same-fingerprint", [1]),
            EditorSnapshot = new(BatchSourceIdentity.Read(source), plan.MediaDuration,
                new CutAssistantNext.App.Services.CutlistWorkState().Capture(), naming, null, null, false, false),
        };
    });

    [Fact]
    public void BatchRetryUsesNewSettingsAndKeepsTheWholeRunningSnapshot()
        => OnUiThread(_ =>
    {
        var root = Directory.CreateTempSubdirectory("can-batch-tool-snapshot-").FullName;
        var source = Path.Combine(root, "movie.mp4");
        File.WriteAllText(source, "source");
        var current = "old";
        var calls = new List<(string Tool, CutRequest Request)>();
        var window = new BatchCutWindow(() => true, captureEngines: () =>
        {
            var frozen = current;
            return (_, _) => new BatchTestEngine((request, _, _) =>
            {
                calls.Add((frozen, request));
                if (calls.Count == 1)
                {
                    current = "new";
                    throw new IOException("Falsches Werkzeug");
                }
                File.WriteAllText(request.OutputFilePath, "result");
                return Task.CompletedTask;
            });
        });
        var first = Make("first", CutEngineKind.Mp4Box);
        var second = Make("second", CutEngineKind.OtrCan);
        try
        {
            window.Enqueue(first);
            window.Enqueue(second);
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.Equal(["old", "old"], calls.Select(call => call.Tool));

            Get<ListBox>(window, "FailedJobs").SelectedIndex = 0;
            Get<Button>(window, "RetryButton").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            RunOnDispatcher(window.StartWaitingAsync);
            Assert.Equal(["old", "old", "new"], calls.Select(call => call.Tool));
            Assert.Same(first.Request, calls[^1].Request);
            var retry = Get<ListBox>(window, "ReviewJobs").Items.Cast<BatchCutRow>()
                .Single(row => row.Job.Id == first.Id);
            Assert.Equal(first.SavedCutlistPath, retry.Job.SavedCutlistPath);
            Assert.Contains("Falsches Werkzeug", retry.DescribeProtocol());
        }
        finally
        {
            RunOnDispatcher(window.CloseFromOwnerAsync);
            Directory.Delete(root, recursive: true);
        }

        BatchCutJob Make(string name, CutEngineKind engine) => new(engine,
            new CutRequest(source, Path.Combine(root, name + ".mp4"),
                [new(TimeSpan.Zero, TimeSpan.FromSeconds(1))], 25)) { SavedCutlistPath = name + ".cutlist" };
    });

    private sealed class BatchTestEngine(Func<CutRequest, IProgress<CutProgressUpdate>?, CancellationToken, Task> run) : ICutEngine
    {
        public Task RunAsync(CutRequest request, IProgress<CutProgressUpdate>? progress = null, CancellationToken cancellationToken = default) =>
            run(request, progress, cancellationToken);
    }

    [Fact]
    public void FourCutTooltipsFollowConfiguredKeysInEveryLayoutAndMode() => OnUiThread(window =>
    {
        var shortcuts = new PlaybackShortcuts();
        typeof(MainWindow).GetField("_shortcuts", BindingFlags.Instance | BindingFlags.NonPublic)!.SetValue(window, shortcuts);
        var refresh = typeof(MainWindow).GetMethod("UpdateShortcutTooltips", BindingFlags.Instance | BindingFlags.NonPublic)!;
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        (PlaybackShortcut Action, string ButtonName, string Caption, string DefaultKey, ShortcutGesture Custom, string CustomKey)[] bindings =
        {
            (PlaybackShortcut.CutStart, "CutStartButton", "Schnittanfang setzen", "A", new(Key.Q), "Q"),
            (PlaybackShortcut.CutEnd, "CutEndButton", "Schnittende setzen", "E", new(Key.W), "W"),
            (PlaybackShortcut.VideoStart, "VideoStartButton", "Videoanfang setzen", "Umschalt + A", new(Key.R, ModifierKeys.Shift), "Umschalt + R"),
            (PlaybackShortcut.VideoEnd, "VideoEndButton", "Videoende setzen", "Umschalt + E", new(Key.T, ModifierKeys.Control), "Strg + T"),
        };

        refresh.Invoke(window, null);
        foreach (var binding in bindings)
            Assert.Equal($"{binding.Caption} ({binding.DefaultKey})", Get<Button>(window, binding.ButtonName).ToolTip);

        foreach (var binding in bindings)
            Assert.Null(shortcuts.Assign(binding.Action, binding.Custom));
        refresh.Invoke(window, null);
        foreach (var mode in new[] { CutEditingMode.Remove, CutEditingMode.Keep })
        {
            plan.Initialize(TimeSpan.FromSeconds(12), mode);
            foreach (var layout in new[] { InterfaceLayout.Standard, InterfaceLayout.PowerUser, InterfaceLayout.PowerUser2 })
            {
                window.ApplyCutToolLayout(layout);
                Pump();
                foreach (var binding in bindings)
                {
                    var button = Get<Button>(window, binding.ButtonName);
                    Assert.Equal($"{binding.Caption} ({binding.CustomKey})", button.ToolTip);
                    Assert.True(ToolTipService.GetShowOnDisabled(button));
                }
            }
        }

        foreach (var binding in bindings)
            Assert.Null(shortcuts.Assign(binding.Action, new ShortcutGesture(Key.None)));
        refresh.Invoke(window, null);
        foreach (var binding in bindings)
        {
            Assert.Equal(binding.Caption, Get<Button>(window, binding.ButtonName).ToolTip);
            Assert.Null(shortcuts.Reset(binding.Action));
        }
        refresh.Invoke(window, null);
        foreach (var binding in bindings)
            Assert.Equal($"{binding.Caption} ({binding.DefaultKey})", Get<Button>(window, binding.ButtonName).ToolTip);
    });

    [Fact]
    public void ProtocolWindowKeepsAllLinesScrollableAndFailureVisible() => OnUiThread(_ =>
    {
        var vm = new Mp4BoxProgressViewModel(); vm.MarkRunning();
        vm.ApplyProgress(new(CutProgressKind.Output, string.Join("\n", Enumerable.Range(0, 6000).Select(i => $"message {i} " + new string('x', 200)))));
        var settingsPath = System.IO.Path.Combine(System.IO.Path.GetTempPath(), "can-protocol62-" + Guid.NewGuid().ToString("N"), "windows.json");
        var dialog = new Mp4BoxProgressDialog(vm, windowSettingsStore: new WindowSettingsStore(settingsPath));
        try
        {
            dialog.Show(); dialog.UpdateLayout(); Pump();
            var text = (TextBox)dialog.FindName("ProtocolTextBox");
            Assert.Equal(vm.ProtocolText, text.Text);
            Assert.True(text.ExtentHeight > text.ViewportHeight); Assert.True(text.ViewportHeight > 0);
            Assert.True(text.ExtentWidth > text.ViewportWidth);
            text.ScrollToHome(); Pump(); Assert.Equal(0, text.VerticalOffset);
            text.ScrollToEnd(); Pump(); Assert.True(text.VerticalOffset > 0);
            ((Expander)dialog.FindName("ProtocolExpander")).IsExpanded = false;
            vm.MarkFailedException(new IOException("Write Error at 24%", new IOException("Full native technical detail")));
            dialog.MarkOperationCompleted(false); Pump();
            var status = (TextBlock)dialog.FindName("OperationStatus");
            Assert.True(status.IsVisible); Assert.Equal(FontWeights.Bold, status.FontWeight);
            Assert.Equal(Color.FromRgb(0xB9, 0x1C, 0x1C), ((SolidColorBrush)status.Foreground).Color);
            Assert.Contains("Write Error", status.Text); Assert.Contains("Full native technical detail", text.Text);
            Assert.Contains("message 0 ", text.Text); Assert.Equal(vm.ProtocolText, text.Text);
            Assert.False(vm.ShouldAutoClose);
        }
        finally
        {
            dialog.MarkOperationCompleted(false); dialog.Close();
            var folder = System.IO.Path.GetDirectoryName(settingsPath)!;
            if (System.IO.Directory.Exists(folder)) System.IO.Directory.Delete(folder, true);
        }
    });

    [Fact]
    public void Build62AllTransitionsKeepStandardAndPower2MarkerOrder() => OnUiThread(window =>
    {
        var names = new[] { "VideoStartButton", "CutStartButton", "CutEndButton", "VideoEndButton" };
        var controls = names.Select(name => Get<Button>(window, name)).ToArray();
        foreach (var layout in new[] { InterfaceLayout.Standard, InterfaceLayout.PowerUser, InterfaceLayout.PowerUser2,
            InterfaceLayout.PowerUser, InterfaceLayout.Standard, InterfaceLayout.PowerUser2, InterfaceLayout.Standard })
        {
            window.ApplyCutToolLayout(layout); Pump();
            Assert.Equal(controls, names.Select(name => Get<Button>(window, name)));
            if (layout == InterfaceLayout.Standard)
                Assert.Equal(controls, Get<WrapPanel>(window, "CutMarkersPanel").Children.OfType<Button>());
            else if (layout == InterfaceLayout.PowerUser2)
                for (var i = 0; i < names.Length; i++) AssertCell(window, names[i], "Power2MarkersGrid", 0, i * 2);
            else
            {
                AssertCell(window, "VideoStartButton", "PowerCutMarkersGrid", 0, 0);
                AssertCell(window, "VideoEndButton", "PowerCutMarkersGrid", 0, 2);
                AssertCell(window, "CutStartButton", "PowerCutMarkersGrid", 2, 0);
                AssertCell(window, "CutEndButton", "PowerCutMarkersGrid", 2, 2);
            }
        }
    });

    [Fact]
    public void KeepModeLabelsAndSharedTableBindingsSurviveLayoutChanges() => OnUiThread(window =>
    {
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        plan.Initialize(TimeSpan.FromSeconds(100), CutEditingMode.Keep);
        plan.SetStart(TimeSpan.FromSeconds(10)); plan.SetEnd(TimeSpan.FromSeconds(20));
        foreach (var power in new[] { false, true, false })
        {
            window.ApplyCutToolLayout(power); Pump();
            Assert.Equal("Behalteanfang setzen", Get<Button>(window, "CutStartButton").Content);
            Assert.Equal("Behalteende setzen", Get<Button>(window, "CutEndButton").Content);
            Assert.Same(plan.MarkedSegments, Get<DataGrid>(window, "RemoveSegmentsGrid").ItemsSource);
            Assert.Same(plan.MarkedSegments, Get<CutTimelineTrack>(window, "CutTimelineTrack").RemoveSegments);
            Assert.Equal(CutEditingMode.Keep, Get<CutTimelineTrack>(window, "CutTimelineTrack").EditingMode);
            Assert.True(BindingOperations.IsDataBound(Get<Button>(window, "CutStartButton"), ContentControl.ContentProperty));
        }
    });

    [Fact]
    public void PowerUserToolsUseTheRequestedOrderAndKeepTheSameButtons() => OnUiThread(window =>
    {
        var start = Get<Button>(window, "VideoStartButton");
        var table = Get<DataGrid>(window, "RemoveSegmentsGrid");
        var tableParent = table.Parent;
        window.ApplyCutToolLayout(true);
        Assert.Same(start, Get<Button>(window, "VideoStartButton"));
        Assert.Same(tableParent, table.Parent);
        AssertCell(window, "VideoStartButton", "PowerCutMarkersGrid", 0, 0);
        AssertCell(window, "CutStartButton", "PowerCutMarkersGrid", 2, 0);
        AssertCell(window, "CutEndButton", "PowerCutMarkersGrid", 2, 2);
        AssertCell(window, "VideoEndButton", "PowerCutMarkersGrid", 0, 2);
        AssertCell(window, "RemoveCutSegmentButton", "PowerCutActionsGrid", 0, 0);
        Assert.Equal(HorizontalAlignment.Right, Get<Button>(window, "RemoveCutSegmentButton").HorizontalAlignment);
        AssertCell(window, "CutMp4BoxButton", "PowerCutEnginesGrid", 0, 0);
        AssertCell(window, "CutOtrCanLightButton", "PowerCutEnginesGrid", 1, 0);
        AssertCell(window, "CutOtrCanButton", "PowerCutEnginesGrid", 2, 0);
        AssertCell(window, "ReopenCutReviewButton", "PowerCutEnginesGrid", 3, 0);
        AssertCell(window, "LoadCutlistButton", "PowerCutlistsGrid", 0, 0);
        AssertCell(window, "LoadServerCutlistButton", "PowerCutlistsGrid", 0, 2);
        AssertCell(window, "GenerateCutlistButton", "PowerCutlistsGrid", 2, 0);
        AssertCell(window, "UploadCutlistButton", "PowerCutlistsGrid", 2, 2);
        AssertCell(window, "NamingBatchButtons", "PowerNamingGrid", 0, 0);
        Assert.True(Grid.GetRow(Get<Grid>(window, "PowerCutEnginesGrid")) <
            Grid.GetRow(Get<Grid>(window, "PowerCutlistsGrid")));
    });

    [Fact]
    public void ReopenReviewRemainsVisuallySeparateFromTheMotors() => OnUiThread(window =>
    {
        var reopen = Get<Button>(window, "ReopenCutReviewButton");
        var lastMotor = Get<Button>(window, "CutOtrCanButton");
        Assert.Equal(Visibility.Collapsed, reopen.Visibility);
        reopen.Visibility = Visibility.Visible;

        foreach (var layout in new[] { InterfaceLayout.PowerUser, InterfaceLayout.PowerUser2, InterfaceLayout.Standard })
        {
            window.ApplyCutToolLayout(layout);
            Assert.Equal(Visibility.Visible, reopen.Visibility);
            if (layout == InterfaceLayout.Standard)
            {
                Assert.Same(Get<WrapPanel>(window, "CutActionsPanel"), reopen.Parent);
                Assert.Equal(new Thickness(8, 0, 8, 6), reopen.Margin);
            }
            else
            {
                AssertCell(window, "ReopenCutReviewButton", "PowerCutEnginesGrid", 3, 0);
                Assert.Equal(6, lastMotor.Margin.Top);
                Assert.Equal(16, reopen.Margin.Top);
            }
        }
    });

    [Fact]
    public void RoundTripsRestoreStandardOrderLabelsAndGeometry() => OnUiThread(window =>
    {
        var markers = Get<WrapPanel>(window, "CutMarkersPanel");
        var pending = Get<WrapPanel>(window, "PendingStartPanel");
        var actions = Get<WrapPanel>(window, "CutActionsPanel");
        var markerChildren = markers.Children.Cast<UIElement>().ToArray();
        var pendingChildren = pending.Children.Cast<UIElement>().ToArray();
        var actionChildren = actions.Children.Cast<UIElement>().ToArray();
        var buttons = markerChildren.Concat(pendingChildren).Concat(actionChildren).OfType<Button>()
            .Select(button => new
            {
                Button = button,
                button.Content,
                button.MinWidth,
                button.Height,
                button.Margin,
                button.Padding,
                button.HorizontalAlignment,
                button.ContentTemplate
            }).ToArray();
        for (var repeat = 0; repeat < 3; repeat++)
        {
            window.ApplyCutToolLayout(true);
            window.ApplyCutToolLayout(false);
            Assert.Equal(markerChildren, markers.Children.Cast<UIElement>());
            Assert.Equal(pendingChildren, pending.Children.Cast<UIElement>());
            Assert.Equal(actionChildren, actions.Children.Cast<UIElement>());
            foreach (var original in buttons)
            {
                Assert.Equal(original.Content, original.Button.Content);
                Assert.Equal(original.MinWidth, original.Button.MinWidth);
                Assert.Equal(original.Height, original.Button.Height);
                Assert.Equal(original.Margin, original.Button.Margin);
                Assert.Equal(original.Padding, original.Button.Padding);
                Assert.Equal(original.HorizontalAlignment, original.Button.HorizontalAlignment);
                Assert.Same(original.ContentTemplate, original.Button.ContentTemplate);
            }
            Assert.Equal(Visibility.Visible, Get<TextBlock>(window, "StandardCutHeader").Visibility);
            Assert.Equal(Visibility.Collapsed, Get<Grid>(window, "PowerCutActionsGrid").Visibility);
        }
    });

    [Fact]
    public void CutBindingsAndClickHandlersSurviveMovingTools() => OnUiThread(window =>
    {
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        plan.Initialize(TimeSpan.FromMinutes(20));
        var start = Get<Button>(window, "VideoStartButton");
        var delete = Get<Button>(window, "RemoveCutSegmentButton");
        var loupe = Get<Button>(window, "FrameLoupeButton");
        foreach (var power in new[] { true, false, true })
        {
            window.ApplyCutToolLayout(power);
            Pump();
            Assert.True(BindingOperations.IsDataBound(start, UIElement.IsEnabledProperty));
            Assert.True(BindingOperations.IsDataBound(delete, UIElement.IsEnabledProperty));
            Assert.True(BindingOperations.IsDataBound(loupe, FrameworkElement.ToolTipProperty));
            Assert.False(delete.IsEnabled);
            start.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Equal(TimeSpan.Zero, plan.PendingStart);
            plan.SetEnd(TimeSpan.FromSeconds(2));
            plan.SelectedRemoveSegment = plan.RemoveSegments.Single();
            Pump();
            Assert.True(delete.IsEnabled);
            delete.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            Assert.Empty(plan.RemoveSegments);
            Pump();
            Assert.False(delete.IsEnabled);
        }
    });

    [Fact]
    public void PendingTimeKeepsFullHoursAndMotorDetailsRemainAccessible() => OnUiThread(window =>
    {
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        plan.Initialize(TimeSpan.MaxValue);
        window.ApplyCutToolLayout(true);
        plan.SetStart(TimeSpan.FromHours(12345) + TimeSpan.FromMilliseconds(678));
        Pump();
        var time = Get<TextBlock>(window, "PendingStartTime");
        Assert.Equal("12345:00:00.678", time.Text);
        Assert.Equal(150, Get<Grid>(window, "PowerPendingGrid").ColumnDefinitions[1].Width.Value);
        AssertCell(window, "FrameLoupeButton", "PowerPendingGrid", 0, 2);
        Assert.Equal("MP4Box – schnell, keyframeorientiert", Get<Button>(window, "CutMp4BoxButton").Content);
        Assert.Equal("otr-can – framegenau, Ton neu kodieren", Get<Button>(window, "CutOtrCanButton").Content);
        Assert.Equal("otr-can Light – framegenau, Ton kopieren", Get<Button>(window, "CutOtrCanLightButton").Content);
        Assert.Contains("kurze hörbare Übergänge", (string)Get<Button>(window, "CutOtrCanLightButton").ToolTip);
    });

    [Theory]
    [InlineData(false, 0)]
    [InlineData(false, 1)]
    [InlineData(false, 2)]
    [InlineData(true, 0)]
    [InlineData(true, 1)]
    [InlineData(true, 2)]
    public void RenderedCutCellsKeepTimesAndMarkOnlyMatchingBoundaries(bool keep, int layout) => OnUiThread(window =>
    {
        var mode = keep ? CutEditingMode.Keep : CutEditingMode.Remove;
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        var duration = TimeSpan.FromSeconds(12);
        var keyframeTimes = new[] { 0, 1200, 3000, 7280 };
        var timeline = new VideoFrameWindow(0, new VideoTimeBase(1, 1000), 0, 0,
            keyframeTimes.Select(pts => new VideoFrameInfo(0, pts, null, null, null, true, "I")).ToArray());
        var keyframes = VideoKeyframeIndex.Create(timeline, 0, duration, 0);
        var navigation = Field<KeyframeNavigationViewModel>(window, "_keyframeNavigation");
        typeof(KeyframeNavigationViewModel).GetField("_index", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(navigation, keyframes);

        // Exercise the production XAML and the actual layout without showing a window to the user.
        window.ApplyCutToolLayout((InterfaceLayout)layout);
        window.ShowActivated = false;
        window.ShowInTaskbar = false;
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Left = -10000;
        window.Top = -10000;
        window.Width = 1340;
        window.Height = 950;
        window.Show();
        Pump();

        var grid = Get<DataGrid>(window, "RemoveSegmentsGrid");
        plan.Initialize(duration, mode);
        plan.SetStart(TimeSpan.FromMilliseconds(1200));
        plan.SetEnd(TimeSpan.FromMilliseconds(2440));
        plan.SetStart(TimeSpan.FromMilliseconds(4360));
        plan.SetEnd(TimeSpan.FromMilliseconds(7280));
        VerifyRows(2);

        var previous = plan.MarkedSegments[0];
        plan.Replace(previous, TimeSpan.FromMilliseconds(1240), TimeSpan.FromMilliseconds(3000));
        VerifyRows(2);

        var saved = CutlistParser.Parse("""
            [General]
            NoOfCuts=2
            FramesPerSecond=25
            [Cut0]
            Start=1.2
            Duration=1.24
            [Cut1]
            Start=3
            Duration=4.28
            [Info]
            RatingByAuthor=0
            """);
        plan.LoadCutPlan(CutlistCutPlanBuilder.Build(saved, duration));
        VerifyRows(keep ? 2 : 3);

        void VerifyRows(int expected)
        {
            Pump();
            Assert.Equal(expected, grid.Items.Count);
            foreach (var row in plan.MarkedSegments)
            {
                grid.ScrollIntoView(row);
                grid.UpdateLayout();
                Pump();
                for (int col = 0; col < grid.Columns.Count; col++)
                {
                    var cell = grid.Columns[col].GetCellContent(row);
                    Assert.NotNull(cell);
                    var present = cell is ContentPresenter presenter ? VisualTreeHelper.GetChild(presenter, 0) : cell;
                    var (value, isBoundary) = col switch
                    {
                        0 => (row.Start, true),
                        1 => (row.End, true),
                        _ => (row.Duration, false)
                    };
                    if (isBoundary)
                    {
                        var panel = Assert.IsType<StackPanel>(present);
                        var time = Assert.IsType<TextBlock>(panel.Children[0]);
                        var marker = Assert.IsType<TextBlock>(panel.Children[1]);
                        VerifyTime(time, value);
                        Assert.Equal("K", marker.Text);
                        Assert.Equal(keyframes.Contains(value) ? Visibility.Visible : Visibility.Collapsed, marker.Visibility);
                        if (marker.Visibility == Visibility.Visible)
                        {
                            Assert.True(marker.ActualWidth > 0);
                            Assert.True(marker.TranslatePoint(new Point(), panel).X >= time.ActualWidth);
                            Assert.Equal(Color.FromRgb(0x1D, 0x4E, 0xD8), Assert.IsType<SolidColorBrush>(marker.Foreground).Color);
                        }
                    }
                    else
                    {
                        VerifyTime(Assert.IsType<TextBlock>(present), value);
                    }

                    var bitmap = new RenderTargetBitmap((int)Math.Ceiling(cell.ActualWidth),
                        (int)Math.Ceiling(cell.ActualHeight), 96, 96, PixelFormats.Pbgra32);
                    bitmap.Render(cell);
                }
            }
        }

        static void VerifyTime(TextBlock time, TimeSpan value)
        {
            Assert.Equal(value.ToString(@"hh\:mm\:ss\.fff", CultureInfo.InvariantCulture), time.Text);
            Assert.True(time.IsVisible && time.ActualWidth > 0);
        }
    });

    private static void AssertCell(MainWindow window, string element, string parent, int row, int column)
    {
        var control = Get<FrameworkElement>(window, element);
        Assert.Same(Get<Panel>(window, parent), control.Parent);
        Assert.Equal(row, Grid.GetRow(control));
        Assert.Equal(column, Grid.GetColumn(control));
    }

    [Theory]
    [InlineData(0, "standard")]
    [InlineData(1, "power-user-1")]
    [InlineData(2, "power-user-2")]
    public void ClusterDControlsFitAndRender(int layout, string snapshot) => OnUiThread(window =>
    {
        window.WindowStartupLocation = WindowStartupLocation.Manual;
        window.Left = -10000;
        window.Top = -10000;
        window.ShowActivated = false;
        window.ShowInTaskbar = false;
        window.Width = 1340;
        window.Height = 950;
        window.Show();
        window.ApplyCutToolLayout((InterfaceLayout)layout);
        Pump();

        AssertCell(window, "NamingSettingsButton", "NamingBatchButtons", 0, 0);
        AssertCell(window, "OpenBatchCanButton", "NamingBatchButtons", 0, 2);
        var naming = Get<Button>(window, "NamingSettingsButton");
        var batch = Get<Button>(window, "OpenBatchCanButton");
        Assert.Equal(naming.ActualWidth, batch.ActualWidth, 3);
        Assert.Equal(naming.ActualHeight, batch.ActualHeight);
        Assert.True(batch.ActualWidth > 35);
        if (layout == 0) Assert.True(batch.ActualWidth >= 100);
        Assert.True(batch.IsEnabled);

        var build = Get<TextBlock>(window, "HeaderBuildNumber");
        Assert.Equal($"Build {Version.Parse(ApplicationVersion.TechnicalVersion).Revision}", build.Text);
        Assert.True(build.ActualWidth > 0);
        var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
        plan.Initialize(TimeSpan.FromSeconds(60));
        var slider = Get<Slider>(window, "TimelineSlider");
        slider.Maximum = 60;
        slider.Value = 20;
        var projected = Get<TextBlock>(window, "ProjectedCutPositionText");
        Assert.Equal("00:00:20.000", projected.Text);
        plan.SetStart(TimeSpan.FromSeconds(10));
        plan.SetEnd(TimeSpan.FromSeconds(15));
        Assert.Equal("00:00:15.000", projected.Text);

        window.UpdateLayout();
        CaptureClusterDVisual((FrameworkElement)window.Content, snapshot);
        var namingBatchButtons = Get<Grid>(window, "NamingBatchButtons");
        namingBatchButtons.BringIntoView();
        Pump();
        CaptureClusterDVisual(namingBatchButtons, snapshot + "-schaltflaechen");
        if (layout == 0)
        {
            CaptureClusterDVisual((FrameworkElement)build.Parent, "buildnummer");
            var credits = new CreditsDialog(_ => { })
            {
                WindowStartupLocation = WindowStartupLocation.Manual, Left = -10000, Top = -10000,
                ShowActivated = false, ShowInTaskbar = false, Width = 540, Height = 400
            };
            try
            {
                credits.Show();
                Pump();
                var content = (Grid)credits.Content;
                var viewer = Assert.IsType<FlowDocumentScrollViewer>(
                    Assert.IsType<Border>(content.Children[1]).Child);
                var document = new System.Windows.Documents.TextRange(
                    viewer.Document.ContentStart, viewer.Document.ContentEnd).Text;
                Assert.Contains("otr 0.12.0", document);
                Assert.Contains("Martin", document);
                Assert.Contains("wird für die Idee der visuellen Werbesuche", document);
                Assert.Contains("otr-can Light", document);
                CaptureClusterDVisual(content, "credits");
                var audioCredits = viewer.Document.Blocks.Cast<System.Windows.Documents.Paragraph>()
                    .First(block => new System.Windows.Documents.TextRange(block.ContentStart, block.ContentEnd)
                        .Text.StartsWith("otr und otr-can", StringComparison.Ordinal));
                audioCredits.BringIntoView();
                Pump();
                CaptureClusterDVisual(content, "credits-komponenten");
                var spotlightCredits = viewer.Document.Blocks.Cast<System.Windows.Documents.Paragraph>()
                    .First(block => new System.Windows.Documents.TextRange(block.ContentStart, block.ContentEnd)
                        .Text.StartsWith("Martin wird für", StringComparison.Ordinal));
                spotlightCredits.BringIntoView();
                Pump();
                CaptureClusterDVisual(content, "credits-spotlight");
            }
            finally { credits.Close(); }
        }
    });

    [Theory]
    [InlineData(0, 760, 640)]
    [InlineData(0, 1280, 720)]
    [InlineData(0, 1600, 1000)]
    [InlineData(1, 1200, 760)]
    [InlineData(1, 1340, 950)]
    [InlineData(2, 1340, 950)]
    [InlineData(2, 1680, 1050)]
    public void MotorButtonsFitWithUniformGeometryAtDifferentViewportSizes(int layoutValue, double width, double height) =>
        OnUiThread(window =>
        {
            var layout = (InterfaceLayout)layoutValue;
            window.WindowStartupLocation = WindowStartupLocation.Manual;
            window.Left = -10000;
            window.Top = -10000;
            window.ShowActivated = false;
            window.ShowInTaskbar = false;
            window.Show();
            window.Width = width;
            window.Height = height;
            typeof(MainWindow).GetField("_preferredLayout", BindingFlags.Instance | BindingFlags.NonPublic)!
                .SetValue(window, layout);
            window.UpdateLayout();
            window.ApplyInterfaceLayout();
            Pump();

            var buttons = new[] { Get<Button>(window, "CutMp4BoxButton"), Get<Button>(window, "CutOtrCanLightButton"),
                Get<Button>(window, "CutOtrCanButton") };
            var standard = layout == InterfaceLayout.Standard;
            var panel = Get<Panel>(window, standard ? "StandardCutEnginesPanel" : "PowerCutEnginesGrid");
            Assert.Equal(new[] { "MP4Box – schnell, keyframeorientiert", "otr-can Light – framegenau, Ton kopieren",
                "otr-can – framegenau, Ton neu kodieren" }, buttons.Select(button => Assert.IsType<string>(button.Content)));
            var prior = new Point(-1, -1);
            foreach (var button in buttons)
            {
                Assert.Same(panel, button.Parent);
                Assert.True(button.IsVisible);
                Assert.Equal(buttons[0].ActualWidth, button.ActualWidth, 2);
                Assert.Equal(buttons[0].ActualHeight, button.ActualHeight, 2);
                var position = button.TranslatePoint(new Point(), panel);
                Assert.True(standard ? position.X > prior.X : position.Y > prior.Y);
                if (!standard && prior.Y >= 0)
                    Assert.Equal(6, position.Y - prior.Y - button.ActualHeight, 2);
                prior = position;
                var text = new FormattedText((string)button.Content, CultureInfo.CurrentUICulture,
                    FlowDirection.LeftToRight, new Typeface(button.FontFamily, button.FontStyle, button.FontWeight,
                        button.FontStretch), button.FontSize, Brushes.Black, VisualTreeHelper.GetDpi(button).PixelsPerDip);
                var contentWidth = button.ActualWidth - button.Padding.Left - button.Padding.Right;
                if (standard)
                {
                    var presenter = Assert.IsType<ContentPresenter>(button.Template.FindName("contentPresenter", button));
                    var viewbox = Assert.IsType<Viewbox>(VisualTreeHelper.GetChild(presenter, 0));
                    var label = Assert.IsType<TextBlock>(viewbox.Child);
                    Assert.Equal(button.Content, label.Text);
                    var renderedText = label.TransformToAncestor(button).TransformBounds(new Rect(label.RenderSize));
                    Assert.True(renderedText.Width > 0);
                    Assert.InRange(renderedText.Right, 0, button.ActualWidth + 0.1);
                    Assert.InRange(renderedText.Left, -0.1, button.ActualWidth);
                }
                else
                {
                    Assert.True(text.Width <= contentWidth, $"Label {button.Content} does not fit in {contentWidth:F1} DIPs.");
                }
                var viewport = Get<ScrollViewer>(window, "CutContentScrollViewer");
                var right = button.TranslatePoint(new Point(button.ActualWidth, 0), viewport).X;
                Assert.InRange(right, 0, viewport.ViewportWidth + 0.1);
            }

            if (standard) return;
            var plan = Field<CutPlanViewModel>(window, "_cutPlanViewModel");
            plan.Initialize(TimeSpan.FromMinutes(2));
            for (var index = 0; index < 32; index++)
            {
                plan.SetStart(TimeSpan.FromSeconds(index * 3 + 1));
                plan.SetEnd(TimeSpan.FromSeconds(index * 3 + 2));
            }
            Pump();
            var table = Get<DataGrid>(window, "RemoveSegmentsGrid");
            var listViewport = Assert.IsType<ScrollViewer>(table.Template.FindName("DG_ScrollViewer", table));
            Assert.Equal(32, table.Items.Count);
            Assert.True(listViewport.ViewportHeight >= 7, $"Only {listViewport.ViewportHeight:F2} rows fit.");
            Assert.Equal(Visibility.Visible, listViewport.ComputedVerticalScrollBarVisibility);
            Assert.True(Get<Grid>(window, "NamingBatchButtons").IsVisible);
        });

    private static void CaptureClusterDVisual(FrameworkElement element, string name)
    {
        var directory = Environment.GetEnvironmentVariable("CAN_CLUSTER_D_SCREENSHOTS");
        if (string.IsNullOrWhiteSpace(directory))
            return;

        Directory.CreateDirectory(directory);
        var width = (int)Math.Ceiling(element.ActualWidth);
        var height = (int)Math.Ceiling(element.ActualHeight);
        var drawing = new DrawingVisual();
        using (var context = drawing.RenderOpen())
        {
            context.DrawRectangle(Brushes.White, null, new Rect(0, 0, width, height));
            var bounds = new Rect(0, 0, width, height);
            context.DrawRectangle(new VisualBrush(element)
            {
                Stretch = Stretch.Uniform,
                AlignmentX = AlignmentX.Left,
                AlignmentY = AlignmentY.Top
            }, null, bounds);
        }
        var bitmap = new RenderTargetBitmap(width, height, 96, 96, PixelFormats.Pbgra32);
        bitmap.Render(drawing);
        var encoder = new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bitmap));
        using var file = File.Create(Path.Combine(directory, name + ".png"));
        encoder.Save(file);
    }

    private static T Get<T>(Window window, string name) => (T)window.FindName(name);
    private static T Field<T>(object target, string name) => (T)target.GetType()
        .GetField(name, BindingFlags.Instance | BindingFlags.NonPublic)!.GetValue(target)!;

    private static void Pump()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,
            new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }

    private static void OnUiThread(Action<MainWindow> assertion)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            MainWindow? window = null;
            try
            {
                window = new MainWindow();
                window.WindowState = WindowState.Normal;
                // These are layout tests; real libmpv lifetime is covered by the native harness.
                typeof(MainWindow).GetField("_mediaPlayerInitializationTask", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .SetValue(window, Task.CompletedTask);
                assertion(window);
            }
            catch (Exception error) { failure = error; }
            finally
            {
                if (window is not null)
                {
                    // Avoid writing the user's window settings, including for off-screen render tests.
                    var closing = window.GetType().GetMethod("MainWindow_Closing", BindingFlags.Instance | BindingFlags.NonPublic)!;
                    window.Closing -= (System.ComponentModel.CancelEventHandler)closing.CreateDelegate(
                        typeof(System.ComponentModel.CancelEventHandler), window);
                    Field<PlayerFrameSearchViewModel>(window, "_playerFrameSearch").Dispose();
                    Field<KeyframeNavigationViewModel>(window, "_keyframeNavigation").Dispose();
                    Field<PlaybackViewModel>(window, "_playbackViewModel").Dispose();
                    Field<IMediaPlayerService>(window, "_mediaPlayerService").DisposeAsync().AsTask().GetAwaiter().GetResult();
                    Field<CancellationTokenSource>(window, "_mediaInputCancellation").Dispose();
                    window.Close();
                }
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        })
        { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(15)), "WPF layout test timed out.");
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
