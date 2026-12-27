using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;

namespace CutAssistantNext.App.Tests.Settings;

[Collection("WpfUi")]
public sealed class Build62SettingsUiTests
{
    [Fact]
    public Task ShortcutColumnHeaderDragAndSaveRestoreMeasuredWidthsAfterLayout() => Sta(async () =>
    {
        var root = Directory.CreateTempSubdirectory("can-shortcut-drag-layout-");
        try
        {
            var layoutPath = Path.Combine(root.FullName, "shortcut-window-settings.json");
            var shortcutsPath = Path.Combine(root.FullName, "shortcuts.json");
            var store = new WindowSettingsStore(layoutPath);
            var personal = new PlaybackShortcuts();
            Assert.Null(personal.Assign(PlaybackShortcut.CutStart, new(Key.F8)));
            personal.Save(shortcutsPath);
            var dialog = new ShortcutSettingsDialog(personal, store, shortcutsPath) { Width = 780 };
            double[]? measuredWidths = null;
            double[]? measuredBoundaries = null;
            Exception? callbackError = null;
            _ = dialog.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
            {
                try
                {
                    var grid = (DataGrid)dialog.FindName("Rows");
                    grid.UpdateLayout();
                    var original = grid.Columns.Select(column => column.ActualWidth).ToArray();
                    DragColumn(grid, 0, 40);
                    DragColumn(grid, 1, -35);
                    DragColumn(grid, 2, 20);
                    DragColumn(grid, 3, 10);
                    grid.UpdateLayout();
                    measuredWidths = grid.Columns.Select(column => column.ActualWidth).ToArray();
                    measuredBoundaries = ColumnBoundaries(grid);
                    Assert.NotEqual(original, measuredWidths);
                    Assert.All(measuredWidths, width => Assert.True(width > 0));
                    Assert.Null(dialog.Shortcuts.Assign(PlaybackShortcut.CutStart, new(Key.F9)));
                    VisualChildren<Button>(dialog).Single(button => Equals(button.Content, "Speichern"))
                        .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                }
                catch (Exception error) { callbackError = error; }
                finally { if (dialog.IsVisible) dialog.DialogResult = false; }
            }));
            var result = dialog.ShowDialog();
            if (callbackError is not null) System.Runtime.ExceptionServices.ExceptionDispatchInfo.Capture(callbackError).Throw();
            Assert.True(result);
            Assert.NotNull(measuredWidths);
            Assert.NotNull(measuredBoundaries);
            Assert.Equal(new(Key.F9), PlaybackShortcuts.Load(shortcutsPath)[PlaybackShortcut.CutStart]);

            var widths = Assert.IsType<ShortcutColumnWidths>(store.Load()?.ShortcutColumns);
            var converter = new DataGridLengthConverter();
            var persisted = new[] { widths.Group, widths.Function, widths.Standard, widths.Binding }
                .Select(width => (DataGridLength)converter.ConvertFromInvariantString(width!)!).ToArray();
            Assert.All(persisted, width => Assert.True(width.IsAbsolute, $"Gespeicherte Breite: {width}"));
            AssertNear(measuredWidths, persisted.Select(width => width.Value).ToArray());

            // A new dialog and a new store model the next program start; wait for WPF's actual layout.
            var restarted = new ShortcutSettingsDialog(PlaybackShortcuts.Load(shortcutsPath), new(layoutPath), shortcutsPath);
            try
            {
                restarted.Show();
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                var grid = (DataGrid)restarted.FindName("Rows");
                grid.UpdateLayout();
                AssertNear(measuredWidths, grid.Columns.Select(column => column.ActualWidth).ToArray());
                AssertNear(measuredBoundaries, ColumnBoundaries(grid));
                Assert.Equal(new(Key.F9), restarted.Shortcuts[PlaybackShortcut.CutStart]);
                // Subsequent viewport changes must not redistribute the restored widths.
                restarted.Width += 55;
                await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);
                grid.UpdateLayout();
                AssertNear(measuredWidths, grid.Columns.Select(column => column.ActualWidth).ToArray());
                AssertNear(measuredBoundaries, ColumnBoundaries(grid));
            }
            finally { restarted.Close(); }
        }
        finally { root.Delete(true); }
    });

    private static void DragColumn(DataGrid grid, int index, double delta)
    {
        var header = VisualChildren<DataGridColumnHeader>(grid).Single(item => item.Column == grid.Columns[index]);
        header.ApplyTemplate();
        var grip = Assert.IsType<Thumb>(header.Template.FindName("PART_RightHeaderGripper", header));
        grip.RaiseEvent(new DragStartedEventArgs(0, 0) { RoutedEvent = Thumb.DragStartedEvent });
        grip.RaiseEvent(new DragDeltaEventArgs(delta, 0) { RoutedEvent = Thumb.DragDeltaEvent });
        grip.RaiseEvent(new DragCompletedEventArgs(delta, 0, false) { RoutedEvent = Thumb.DragCompletedEvent });
        grid.UpdateLayout();
    }

    private static double[] ColumnBoundaries(DataGrid grid) =>
        grid.Columns.Select(column =>
        {
            var header = VisualChildren<DataGridColumnHeader>(grid).Single(item => item.Column == column);
            return header.TranslatePoint(new Point(header.ActualWidth, 0), grid).X;
        }).ToArray();

    private static void AssertNear(double[] expected, double[] actual)
    {
        Assert.Equal(expected.Length, actual.Length);
        for (var i = 0; i < expected.Length; i++)
            Assert.InRange(actual[i], expected[i] - 0.5, expected[i] + 0.5);
    }

    private static IEnumerable<T> VisualChildren<T>(DependencyObject parent) where T : DependencyObject
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is T match) yield return match;
            foreach (var descendant in VisualChildren<T>(child)) yield return descendant;
        }
    }

    [Fact]
    public Task ShortcutColumnLayoutSurvivesCancelReopenAndRestartIndependently() => Sta(() =>
    {
        var root = Directory.CreateTempSubdirectory("can-shortcut-layout-");
        try
        {
            var layoutPath = Path.Combine(root.FullName, "shortcut-window-settings.json");
            var shortcutsPath = Path.Combine(root.FullName, "shortcuts.json");
            var personal = new PlaybackShortcuts();
            Assert.Null(personal.Assign(PlaybackShortcut.CutStart, new(Key.F8)));
            personal.Save(shortcutsPath);
            var originalShortcuts = File.ReadAllText(shortcutsPath);
            var dialog = new ShortcutSettingsDialog(personal, new(layoutPath));
            var rows = (DataGrid)dialog.FindName("Rows");
            Assert.True(rows.Columns[1].Width.IsStar);
            var widths = new[] { 160d, 220d, 120d, 130d };
            dialog.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
            {
                for (var i = 0; i < widths.Length; i++)
                    rows.Columns[i].Width = new DataGridLength(widths[i]);
                dialog.Shortcuts.Assign(PlaybackShortcut.CutStart, new(Key.F9));
                dialog.DialogResult = false;
            }));
            Assert.False(dialog.ShowDialog());
            Assert.Equal(new(Key.F9), dialog.Shortcuts[PlaybackShortcut.CutStart]);
            Assert.Equal(new(Key.F8), personal[PlaybackShortcut.CutStart]);
            Assert.Equal(originalShortcuts, File.ReadAllText(shortcutsPath));
            Assert.NotNull(new WindowSettingsStore(layoutPath).Load()?.ShortcutColumns);

            var reopened = new ShortcutSettingsDialog(personal, new(layoutPath));
            var restarted = new ShortcutSettingsDialog(PlaybackShortcuts.Load(shortcutsPath), new(layoutPath));
            try
            {
                foreach (var restored in new[] { reopened, restarted })
                {
                    var columns = ((DataGrid)restored.FindName("Rows")).Columns;
                    Assert.Equal(widths, columns.Select(column => column.Width.Value));
                    Assert.All(columns, column => Assert.True(column.Width.IsAbsolute));
                    Assert.Equal(new(Key.F8), restored.Shortcuts[PlaybackShortcut.CutStart]);
                }
            }
            finally { reopened.Close(); restarted.Close(); }
        }
        finally { root.Delete(true); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task ShortcutColumnLayoutUsesDefaultsForMissingOrInvalidValuesAndPreservesStarSizing() => Sta(() =>
    {
        var root = Directory.CreateTempSubdirectory("can-shortcut-default-layout-");
        try
        {
            var store = new WindowSettingsStore(Path.Combine(root.FullName, "shortcut-window-settings.json"));
            Assert.True(store.Save(new() { Width = 690, Height = 470 }));
            var legacy = new ShortcutSettingsDialog(new(), store);
            try
            {
                var columns = ((DataGrid)legacy.FindName("Rows")).Columns;
                Assert.Equal(140, columns[0].Width.Value);
                Assert.True(columns[1].Width.IsStar);
                Assert.Equal(110, columns[2].Width.Value);
                Assert.Equal(110, columns[3].Width.Value);
            }
            finally { legacy.Close(); }
            Assert.True(store.Save(new()
            {
                Width = 690, Height = 470,
                ShortcutColumns = new("ungültig", "2.5*", "-10", "165")
            }));
            var dialog = new ShortcutSettingsDialog(new(), store);
            try
            {
                var columns = ((DataGrid)dialog.FindName("Rows")).Columns;
                Assert.Equal(140, columns[0].Width.Value);
                Assert.True(columns[1].Width.IsStar);
                Assert.Equal(2.5, columns[1].Width.Value);
                Assert.Equal(110, columns[2].Width.Value);
                Assert.Equal(165, columns[3].Width.Value);
            }
            finally { dialog.Close(); }
        }
        finally { root.Delete(true); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task StandardColumnSingleResetAndResetAllShowFactoryGestures() => Sta(() =>
    {
        var personal = new PlaybackShortcuts();
        Assert.Null(personal.Assign(PlaybackShortcut.CutStart, new(Key.F8)));
        var dialog = new ShortcutSettingsDialog(personal);
        try
        {
            var rows = (DataGrid)dialog.FindName("Rows");
            foreach (var (name, text) in new[] { ("CutStart", "A"), ("CutEnd", "E"), ("VideoStart", "Umschalt + A"), ("VideoEnd", "Umschalt + E") })
            {
                var row = rows.Items.Cast<object>().Single(r => r.GetType().GetProperty("Action")!.GetValue(r)!.ToString() == name);
                Assert.Equal(text, row.GetType().GetProperty("Standard")!.GetValue(row));
            }
            rows.SelectedIndex = PlaybackShortcuts.Definitions.ToList().FindIndex(d => d.Action == PlaybackShortcut.CutStart);
            typeof(ShortcutSettingsDialog).GetMethod("Reset_Click", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(dialog, [dialog, new RoutedEventArgs()]);
            Assert.Equal(new(Key.A), dialog.Shortcuts[PlaybackShortcut.CutStart]);
            Assert.Null(dialog.Shortcuts.Assign(PlaybackShortcut.VideoEnd, new(Key.F9)));
            typeof(ShortcutSettingsDialog).GetMethod("ResetAll_Click", BindingFlags.Instance | BindingFlags.NonPublic)!.Invoke(dialog, [dialog, new RoutedEventArgs()]);
            foreach (var definition in PlaybackShortcuts.Definitions) Assert.Equal(definition.Standard, dialog.Shortcuts[definition.Action]);
        }
        finally { dialog.Close(); }
        return Task.CompletedTask;
    });

    [Fact]
    public Task SettingsWindowRefreshesDisplayOnModePathAndButtonChanges() => Sta(async () =>
    {
        var root = Directory.CreateTempSubdirectory("can-info-ui-");
        var reader = new Reader();
        var vm = new VideoFolderSettingsViewModel(new() { CutVideosDirectory = root.FullName, CustomWorkingDirectory = root.FullName }, reader);
        var dialog = new VideoFolderSettingsDialog(vm, new VideoFolderSettingsStore(Path.Combine(root.FullName, "settings.json"))) { ShowActivated = false, ShowInTaskbar = false };
        try
        {
            dialog.Show(); await WaitReady(vm);
            Assert.Equal(root.FullName, ((TextBlock)dialog.FindName("ResolvedWorkingPath")).Text);
            Assert.Contains("GiB", ((TextBlock)dialog.FindName("WorkDriveCapacity")).Text);
            vm.WorkingDirectoryModeIndex = 1; await WaitReady(vm);
            Assert.Equal(Path.TrimEndingDirectorySeparator(Path.GetTempPath()), ((TextBlock)dialog.FindName("ResolvedWorkingPath")).Text);
            vm.WorkingDirectoryModeIndex = 2; vm.CustomWorkingDirectory = Path.Combine(root.FullName, "custom"); await WaitReady(vm);
            Assert.Equal(vm.CustomWorkingDirectory, ((TextBlock)dialog.FindName("ResolvedWorkingPath")).Text);
            var before = reader.Calls;
            ((Button)dialog.FindName("RefreshWorkStorageButton")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            await WaitReady(vm); Assert.Equal(before + 1, reader.Calls);
            dialog.Close();
            before = reader.Calls; vm.CustomWorkingDirectory = root.FullName;
            await Task.Delay(300); Assert.Equal(before, reader.Calls);
        }
        finally { dialog.Close(); root.Delete(true); }
    });

    private static async Task WaitReady(VideoFolderSettingsViewModel vm)
    {
        await Dispatcher.Yield(DispatcherPriority.ContextIdle);
        for (var attempt = 0; vm.StorageInfo.IsBusy && attempt < 300; attempt++) await Task.Delay(10);
        Assert.False(vm.StorageInfo.IsBusy);
        await Dispatcher.Yield(DispatcherPriority.DataBind);
    }

    private sealed class Reader : IWorkingDirectoryInfoReader
    {
        public int Calls;
        public Task<WorkingDriveInfo> ReadDriveAsync(string path, CancellationToken token)
        { Calls++; return Task.FromResult(new WorkingDriveInfo(100L * 1073741824, 25L * 1073741824)); }
        public Task<WorkingFolderSize> ReadFolderAsync(string path, CancellationToken token) => Task.FromResult(new WorkingFolderSize(2L * 1073741824));
    }

    private static Task Sta(Func<Task> action)
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            var dispatcher = Dispatcher.CurrentDispatcher;
            SynchronizationContext.SetSynchronizationContext(new DispatcherSynchronizationContext(dispatcher));
            dispatcher.InvokeAsync(async () =>
            {
                try { await action(); completion.SetResult(); }
                catch (Exception error) { completion.SetException(error); }
                finally { dispatcher.InvokeShutdown(); }
            });
            Dispatcher.Run();
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); return completion.Task;
    }
}
