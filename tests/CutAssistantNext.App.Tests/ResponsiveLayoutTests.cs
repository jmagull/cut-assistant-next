using System.ComponentModel;
using System.IO;
using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Editing;

namespace CutAssistantNext.App.Tests;

[Collection("WpfUi")]
public sealed class ResponsiveLayoutTests
{
    [Theory]
    [InlineData(0, false)]
    [InlineData(1, false)]
    [InlineData(2, false)]
    [InlineData(1, true)]
    [InlineData(2, true)]
    public void SavedLayoutActivatesOnWindowStartup(int choice, bool maximized)
        => WithWindow(choice, 1850, 1010, maximized, (window, viewport) =>
        {
            Assert.Equal(maximized ? WindowState.Maximized : WindowState.Normal, window.WindowState);
            Assert.True(viewport.ViewportWidth >= 1100, $"Startup viewport: {viewport.ViewportWidth}");
            AssertLayout(window, choice);
            if (!maximized)
                Assert.InRange(window.ActualWidth, 1849, 1851);
        });

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void MaximizingActivatesPreferenceAndRestoringNarrowWindowRestoresFallback(int choice)
        => WithWindow(choice, 1125, 780, false, (window, viewport) =>
        {
            Assert.True(viewport.ViewportWidth < 1100);
            AssertLayout(window, 0, fallback: true);
            window.WindowState = WindowState.Maximized;
            Pump();
            AssertLayout(window, choice);
            window.WindowState = WindowState.Normal;
            Pump();
            Assert.InRange(window.ActualWidth, 1124, 1126);
            AssertLayout(window, 0, fallback: true);
            window.Width = 1500;
            Pump();
            AssertLayout(window, choice);
        });

    [Theory]
    [InlineData(1)]
    [InlineData(2)]
    public void LiveViewportAppliesThresholdAndReactsToScrollbarWithoutResizing(int choice)
        => WithWindow(choice, 1500, 970, false, (window, viewport) =>
        {
            viewport.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
            Pump();
            window.Width -= viewport.ViewportWidth - 1101;
            Pump();
            Assert.InRange(viewport.ViewportWidth, 1100.9, 1101.1);
            AssertLayout(window, choice);

            window.Width--;
            Pump();
            Assert.InRange(viewport.ViewportWidth, 1099.99, 1100.01);
            AssertLayout(window, choice);
            var outerWidth = window.ActualWidth;
            viewport.VerticalScrollBarVisibility = ScrollBarVisibility.Visible;
            Pump();
            Assert.Equal(outerWidth, window.ActualWidth);
            Assert.True(viewport.ViewportWidth < 1100);
            AssertLayout(window, 0, fallback: true);

            viewport.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
            Pump();
            Assert.Equal(outerWidth, window.ActualWidth);
            AssertLayout(window, choice);
            window.Width--;
            Pump();
            Assert.InRange(viewport.ViewportWidth, 1098.9, 1099.1);
            AssertLayout(window, 0, fallback: true);
        });

    [Fact]
    public void AutomaticScrollbarFeedbackSettlesAndAHeightChangeReevaluates()
        => WithWindow(1, 1500, 835, false, (window, viewport) =>
        {
            // Leave a short Standard body so only Power-User 1 requires a vertical scrollbar.
            // The real 840-DIP minimum of Power-User 1, template and WPF measure remain in use.
            Get<FrameworkElement>(window, "CutPlanSection").Visibility = Visibility.Collapsed;
            Get<FrameworkElement>(window, "PlayerSection").Height = 350;
            viewport.VerticalScrollBarVisibility = ScrollBarVisibility.Hidden;
            Pump();
            window.Width -= viewport.ViewportWidth - 1102;
            Pump();
            AssertLayout(window, 1);

            viewport.VerticalScrollBarVisibility = ScrollBarVisibility.Auto;
            Pump();
            AssertLayout(window, 0, fallback: true);
            Assert.Equal(Visibility.Collapsed, viewport.ComputedVerticalScrollBarVisibility);
            Assert.True(viewport.ViewportWidth >= 1100);
            window.Height = 1010;
            Pump();
            AssertLayout(window, 1);
        });

    [Fact]
    public void MarkerReflowPreservesTableSortingSelectionAndVideoHandle()
        => WithWindow(2, 1200, 980, false, (window, _) =>
        {
            AssertLayout(window, 2);
            var player = Get<MpvVideoHost>(window, "VideoHost");
            var handle = player.VideoWindowHandle;
            var table = Get<DataGrid>(window, "RemoveSegmentsGrid");
            var plan = Assert.IsType<CutPlanViewModel>(Get<Border>(window, "CutPlanSection").DataContext);
            plan.Initialize(TimeSpan.FromSeconds(100), CutEditingMode.Keep);
            for (var second = 1; second < 85; second += 4)
            {
                plan.SetStart(TimeSpan.FromSeconds(second));
                plan.SetEnd(TimeSpan.FromSeconds(second + 2));
            }
            var selected = plan.MarkedSegments[0];
            plan.SelectEdge(selected, CutEdgeSide.Start);
            table.Items.SortDescriptions.Add(new SortDescription(nameof(RemoveSegment.Start), ListSortDirection.Descending));
            Pump();
            var items = table.Items.Cast<object>().ToArray();
            var marker = Get<Button>(window, "CutStartButton");
            marker.FontSize = 45;
            Pump();
            AssertLayout(window, 0, fallback: true);
            window.Width = 1850;
            Pump();
            AssertLayout(window, 2);
            Assert.Equal(handle, player.VideoWindowHandle);
            Assert.Same(table, Get<DataGrid>(window, "RemoveSegmentsGrid"));
            Assert.Equal(items, table.Items.Cast<object>());
            Assert.Same(selected, table.SelectedItem);
            Assert.Equal(ListSortDirection.Descending, Assert.Single(table.Items.SortDescriptions).Direction);
            Assert.Equal(CutEdgeSide.Start, plan.SelectedEdgeSide);
            plan.ApplyFrameEdge(selected, CutEdgeSide.Start, TimeSpan.FromMilliseconds(500));
            Pump();
            Assert.Equal(TimeSpan.FromMilliseconds(500), plan.SelectedRemoveSegment!.Start);
        });

    private static void AssertLayout(MainWindow window, int choice, bool fallback = false)
    {
        var layout = Get<Grid>(window, "MainLayoutGrid");
        var video = Get<MpvVideoHost>(window, "VideoHost");
        Assert.True(video.IsVideoWindowReady);
        Assert.Equal(choice == 0 ? 0 : 2, Grid.GetColumn(Get<Border>(window, "CutPlanSection")));
        Assert.Equal(choice == 2 ? Visibility.Visible : Visibility.Collapsed,
            Get<FrameworkElement>(window, "Power2EditingDock").Visibility);
        Assert.Equal(fallback, (layout.Tag as string)?.Contains("Fenster verbreitern") == true);
    }

    private static T Get<T>(MainWindow window, string name) where T : class
        => Assert.IsAssignableFrom<T>(window.FindName(name));

    private static void WithWindow(int choice, double width, double height, bool maximized,
        Action<MainWindow, ScrollViewer> assertion)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var profile = WindowSettingsStore.TestDirectory!;
                var geometry = new WindowSettingsStore();
                var monitor = NativeWindowGeometry.GetMonitors().First(m => m.IsPrimary);
                Assert.True(geometry.Save(new WindowSettings
                {
                    GeometryVersion = 1,
                    DpiScale = monitor.DpiScale,
                    MonitorName = monitor.Name,
                    Left = monitor.Bounds.Left + 20,
                    Top = monitor.Bounds.Top + 20,
                    Width = width,
                    Height = height,
                    IsMaximized = maximized
                }));
                var path = Path.Combine(profile, "appearance-settings.json");
                var appearance = new AppearanceSettingsStore();
                Assert.True(appearance.Save(new AppearanceSettings((InterfaceLayout)choice)));
                var savedAppearance = File.ReadAllBytes(path);
                var window = new MainWindow
                {
                    ShowActivated = false,
                    ShowInTaskbar = false
                };
                var closed = false;
                window.Closed += (_, _) => closed = true;
                try
                {
                    window.Show();
                    Pump();
                    assertion(window, Get<ScrollViewer>(window, "MainContentScrollViewer"));
                    Assert.Equal(savedAppearance, File.ReadAllBytes(path));
                }
                finally
                {
                    File.Delete(path);
                    window.MediaReplacementPrompt = () => true;
                    window.Close();
                    var timeout = DateTime.UtcNow.AddSeconds(10);
                    while (!closed && DateTime.UtcNow < timeout)
                        Pump();
                    Assert.True(closed);
                }
            }
            catch (Exception exception) { failure = exception; }
            finally { Dispatcher.CurrentDispatcher.InvokeShutdown(); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)), "The WPF layout did not reach dispatcher idle.");
        if (failure is not null)
            ExceptionDispatchInfo.Capture(failure).Throw();
    }

    private static void Pump()
    {
        var frame = new DispatcherFrame();
        Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.ApplicationIdle,
            new Action(() => frame.Continue = false));
        Dispatcher.PushFrame(frame);
    }
}
