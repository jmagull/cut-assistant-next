using System.IO;
using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Threading;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Naming;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Naming;
using CutAssistantNext.App.Settings;
using SpotlightWindow = SpotlightCan.App.MainWindow;

namespace CutAssistantNext.App.Tests.Settings;

[Collection("WpfUi")]
public sealed class WindowGeometryPersistenceTests
{
    [Fact]
    public void ActualSpotlightCloseAndReopenKeepsResizedAndMovedBounds() => OnSta(path =>
    {
        var first = Open(path);
        first.Width = 1150; first.Height = 820; first.Left = 90; first.Top = 70;
        Pump();
        var expected = NativeWindowGeometry.GetBounds(new WindowInteropHelper(first).Handle)!.Value;
        Close(first);
        var saved = new WindowSettingsStore(path).Load()!;
        AssertRect(expected, new(saved.Left!.Value, saved.Top!.Value, saved.Width, saved.Height));
        var second = Open(path);
        var available = NativeWindowGeometry.GetMonitors();
        var restored = WindowGeometrySettings.Restore(saved, available, available[0].Bounds, 1320, 920, 1000, 800);
        AssertRect(restored.Bounds, NativeWindowGeometry.GetBounds(new WindowInteropHelper(second).Handle)!.Value);
        Close(second);
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void MaximizedAndThenMinimizedKeepNormalReturnGeometry(bool minimize) => OnSta(path =>
    {
        var first = Open(path);
        first.Width = 1100; first.Height = 820; first.Left = 100; first.Top = 80;
        Pump();
        var normal = NativeWindowGeometry.GetBounds(new WindowInteropHelper(first).Handle)!.Value;
        first.WindowState = WindowState.Maximized; Pump();
        if (minimize) { first.WindowState = WindowState.Minimized; Pump(); }
        Close(first);
        var saved = new WindowSettingsStore(path).Load()!;
        Assert.True(saved.IsMaximized);
        AssertRect(normal, new(saved.Left!.Value, saved.Top!.Value, saved.Width, saved.Height));
        var second = Open(path);
        Assert.Equal(WindowState.Maximized, second.WindowState);
        second.WindowState = WindowState.Normal; Pump();
        AssertRect(normal, NativeWindowGeometry.GetBounds(new WindowInteropHelper(second).Handle)!.Value);
        Close(second);
    });

    [Fact]
    public void MinimizedNormalWindowReopensNormally() => OnSta(path =>
    {
        var first = Open(path);
        first.WindowState = WindowState.Minimized; Pump(); Close(first);
        Assert.False(new WindowSettingsStore(path).Load()!.IsMaximized);
        var second = Open(path);
        Assert.Equal(WindowState.Normal, second.WindowState);
        Close(second);
    });

    [Fact]
    public void RegularSpotlightCloseWaitsForCleanupAndSavesOnlyOnClosed() => OnSta(path =>
    {
        var window = Open(path);
        var closed = false;
        window.Closing += (_, _) => Assert.False(File.Exists(path));
        window.Closed += (_, _) => closed = true;
        window.Close();
        var deadline = DateTime.UtcNow.AddSeconds(10);
        while (!closed && DateTime.UtcNow < deadline) Pump();
        Assert.True(closed);
        Assert.NotNull(new WindowSettingsStore(path).Load());
    });

    [Fact]
    public void BatchClosePersistsLatestBoundsWhenWindowIsHiddenAndNextInstanceRestoresThem() => OnSta(path =>
    {
        BatchCutWindow OpenBatch()
        {
            var window = new BatchCutWindow(() => true, geometryStore: new(path))
                { ShowActivated = false, ShowInTaskbar = false };
            window.Show();
            Pump();
            return window;
        }

        var first = OpenBatch();
        first.Width = 1080; first.Height = 690; first.Left = 97; first.Top = 67;
        Pump();
        var expected = NativeWindowGeometry.GetBounds(new WindowInteropHelper(first).Handle)!.Value;
        first.Close();
        Pump();
        Assert.False(first.IsVisible);
        var saved = new WindowSettingsStore(path).Load()!;
        AssertRect(expected, new(saved.Left!.Value, saved.Top!.Value, saved.Width, saved.Height));
        Assert.True(first.CloseFromOwnerAsync().IsCompletedSuccessfully);

        var second = OpenBatch();
        var monitors = NativeWindowGeometry.GetMonitors();
        var restored = WindowGeometrySettings.Restore(saved, monitors, monitors[0].Bounds, 1080, 690, second.MinWidth, second.MinHeight);
        AssertRect(restored.Bounds, NativeWindowGeometry.GetBounds(new WindowInteropHelper(second).Handle)!.Value);
        Assert.True(second.CloseFromOwnerAsync().IsCompletedSuccessfully);
    });

    [Fact]
    public void EveryAvailableMonitorPreservesNativePosition() => OnSta(path =>
    {
        foreach (var monitor in NativeWindowGeometry.GetMonitors())
        {
            var saved = new WindowSettings
            {
                Left = monitor.Bounds.Left + 30,
                Top = monitor.Bounds.Top + 30,
                Width = 1100 * monitor.DpiScale,
                Height = 820 * monitor.DpiScale,
                DpiScale = monitor.DpiScale
            };
            Assert.True(new WindowSettingsStore(path).Save(saved));
            var window = Open(path);
            var expected = WindowGeometrySettings.Restore(saved, [monitor], monitor.Bounds, 1320, 920, 1000, 800);
            AssertRect(expected.Bounds, NativeWindowGeometry.GetBounds(new WindowInteropHelper(window).Handle)!.Value);
            Close(window);
            var actual = new WindowSettingsStore(path).Load()!;
            AssertRect(expected.Bounds, new(actual.Left!.Value, actual.Top!.Value, actual.Width, actual.Height));
        }
    });

    [Fact]
    public void CancelledCloseDoesNotSaveAndFinalCloseCapturesLatestBounds() => OnSta(path =>
    {
        var window = new Window { Width = 1100, Height = 820 };
        WindowGeometryPersistence.Attach(window, () => new(path));
        System.ComponentModel.CancelEventHandler cancel = (_, e) => e.Cancel = true;
        window.Closing += cancel;
        window.Show(); Pump(); window.Close();
        Assert.False(File.Exists(path));
        window.Closing -= cancel;
        window.Left = 120; window.Top = 90; Pump();
        var expected = NativeWindowGeometry.GetBounds(new WindowInteropHelper(window).Handle)!.Value;
        window.Close();
        var saved = new WindowSettingsStore(path).Load()!;
        AssertRect(expected, new(saved.Left!.Value, saved.Top!.Value, saved.Width, saved.Height));
    });

    [Theory]
    [InlineData("Speichern", true)]
    [InlineData("Abbrechen", false)]
    [InlineData(null, null)]
    public void CutApplicationWindowPersistsGeometryThroughEveryModalClosePath(string? button, bool? result) => OnSta(_ =>
    {
        var path = WindowGeometryCatalog.GetSettingsFilePath(typeof(CutApplicationSettingsDialog));
        File.Delete(path);
        var first = new CutApplicationSettingsDialog(new(CutApplicationSettings.CreateDefault()));
        Rect measured = Rect.Empty;
        first.Loaded += (_, _) =>
        {
            first.Width = 855;
            first.Height = 650;
            first.Left = 143;
            first.Top = 111;
            first.Dispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() =>
            {
                measured = GetBounds(first);
                if (button is null)
                    first.Close();
                else
                    FindButton(first, button)!.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }));
        };
        var answer = first.ShowDialog();
        Assert.Equal(result ?? false, answer);
        var saved = Assert.IsType<WindowSettings>(new WindowSettingsStore(path).Load());
        AssertRect(measured, new(saved.Left!.Value, saved.Top!.Value, saved.Width, saved.Height));

        var reopened = new CutApplicationSettingsDialog(new(CutApplicationSettings.CreateDefault()))
            { ShowActivated = false };
        reopened.Show(); Pump();
        AssertRect(measured, GetBounds(reopened));
        reopened.Close();
    });

    [Fact]
    public void ScriptPickerAndManagerRememberDifferentGeometry() => OnSta(path =>
    {
        var catalog = new NamingScriptCatalog(path);
        var pickerPath = WindowGeometryCatalog.GetSettingsFilePath(typeof(NamingScriptCatalogDialog), WindowGeometryCatalog.ScriptPicker);
        var managerPath = WindowGeometryCatalog.GetSettingsFilePath(typeof(NamingScriptCatalogDialog), WindowGeometryCatalog.ScriptManager);
        File.Delete(pickerPath);
        File.Delete(managerPath);
        var context = NamingScriptEditorDialog.GetExampleData(null);

        NamingScriptCatalogDialog OpenCatalog(NamingScriptContext? data)
        {
            var window = new NamingScriptCatalogDialog(data, NamingScriptTarget.MovieFileName, catalog) { ShowActivated = false };
            window.Show(); Pump();
            return window;
        }

        var picker = OpenCatalog(context);
        var pickerBounds = Resize(picker, 100, 100, 800, 520);
        picker.Close();
        var manager = OpenCatalog(null);
        var managerBounds = Resize(manager, 180, 130, 920, 610);
        manager.Close();

        picker = OpenCatalog(context);
        manager = OpenCatalog(null);
        AssertRect(pickerBounds, GetBounds(picker));
        AssertRect(managerBounds, GetBounds(manager));
        picker.Close();
        manager.Close();
    });

    [Fact]
    public void ClosingOwnerPreservesLatestChildGeometryAfterCancelledChildClose() => OnSta(path =>
    {
        var owner = new Window { Width = 450, Height = 280, ShowActivated = false };
        owner.Show();
        var child = new Window { Owner = owner, Width = 620, Height = 450, ShowActivated = false };
        WindowGeometryPersistence.Attach(child, () => new(path));
        child.Closing += (_, e) => e.Cancel = true;
        child.Show();
        Pump();
        child.Close();
        Assert.False(File.Exists(path));
        var current = Resize(child, 100, 130, 780, 520);
        owner.Close();
        var saved = Assert.IsType<WindowSettings>(new WindowSettingsStore(path).Load());
        AssertRect(current, new(saved.Left!.Value, saved.Top!.Value, saved.Width, saved.Height));
    });

    [Fact]
    public void HiddenWindowUsesAvailableAreaAndKeepsStoredPreferenceUntilUserMovesIt() => OnSta(path =>
    {
        var physical = NativeWindowGeometry.GetMonitors()[0];
        var bounds = physical.Bounds;
        var available = new MonitorWorkArea(new(bounds.Left, bounds.Top, bounds.Width / 2, bounds.Height),
            physical.DpiScale, physical.Name);
        var former = new MonitorWorkArea(new(available.Bounds.Right, bounds.Top, available.Bounds.Width, bounds.Height),
            physical.DpiScale, "simulated-secondary");
        IReadOnlyList<MonitorWorkArea> monitors = [physical];
        var store = new WindowSettingsStore(path);
        var window = new Window { Width = 460, Height = 340, ShowActivated = false };
        WindowGeometryPersistence.Attach(window, () => store, getMonitors: () => monitors);
        window.Show(); Pump();
        var last = Resize(window, former.Bounds.Left / physical.DpiScale + 30,
            former.Bounds.Top / physical.DpiScale + 45, 460, 340);
        window.Hide();
        WindowGeometryPersistence.Commit(window);
        monitors = [available];
        window.Show(); Pump();
        Assert.True(available.Bounds.Contains(GetBounds(window)));
        WindowGeometryPersistence.Commit(window);
        var untouched = Assert.IsType<WindowSettings>(store.Load());
        Assert.Equal(last.Left, untouched.Left);
        Assert.Equal(last.Top, untouched.Top);

        var moved = Resize(window, available.Bounds.Left / physical.DpiScale + 65,
            available.Bounds.Top / physical.DpiScale + 85, 460, 340);
        window.Close();
        var saved = Assert.IsType<WindowSettings>(store.Load());
        AssertRect(moved, new(saved.Left!.Value, saved.Top!.Value, saved.Width, saved.Height));
    });

    private static Button? FindButton(DependencyObject parent, string content)
    {
        for (var i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
        {
            var child = VisualTreeHelper.GetChild(parent, i);
            if (child is Button button && Equals(button.Content, content)) return button;
            if (FindButton(child, content) is { } nested) return nested;
        }
        return null;
    }

    private static Rect Resize(Window window, double left, double top, double width, double height)
    {
        window.Left = left; window.Top = top;
        window.Width = width; window.Height = height;
        Pump();
        return GetBounds(window);
    }

    private static Rect GetBounds(Window window) =>
        NativeWindowGeometry.GetBounds(new WindowInteropHelper(window).Handle)!.Value;

    private static SpotlightWindow Open(string path)
    {
        var window = new SpotlightWindow();
        WindowGeometryPersistence.Attach(window, () => new(path));
        window.Show(); Pump();
        return window;
    }

    private static void Close(SpotlightWindow window)
    {
        var closing = window.CloseFromHostAsync();
        var deadline = DateTime.UtcNow.AddSeconds(10);
        while (!closing.IsCompleted && DateTime.UtcNow < deadline) Pump();
        Assert.True(closing.IsCompleted, "Spotlight cleanup did not finish.");
        closing.GetAwaiter().GetResult(); Pump();
    }

    private static void AssertRect(Rect expected, Rect actual)
    {
        Assert.InRange(Math.Abs(expected.Left - actual.Left), 0, 2);
        Assert.InRange(Math.Abs(expected.Top - actual.Top), 0, 2);
        Assert.InRange(Math.Abs(expected.Width - actual.Width), 0, 2);
        Assert.InRange(Math.Abs(expected.Height - actual.Height), 0, 2);
    }

    private static void Pump()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle, new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }

    private static void OnSta(Action<string> action)
    {
        Exception? failure = null;
        var directory = Path.Combine(Path.GetTempPath(), "can-spotlight-window-" + Guid.NewGuid().ToString("N"));
        var thread = new Thread(() =>
        {
            try { Directory.CreateDirectory(directory); action(Path.Combine(directory, "window.json")); }
            catch (Exception error) { failure = error; }
            finally
            {
                foreach (var window in Dispatcher.CurrentDispatcher.Invoke(() =>
                    PresentationSource.CurrentSources.OfType<HwndSource>().Select(s => s.RootVisual).OfType<Window>().ToArray()))
                {
                    if (window is SpotlightWindow spot) Close(spot); else window.Close();
                }
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        })
        { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(25)), "Spotlight window test timed out.");
        try { if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw(); }
        finally { if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true); }
    }
}
