using System.IO;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;

namespace CutAssistantNext.App.Tests;

[Collection("WpfUi")]
public sealed class CutlistBatchStorageSettingsUiTests
{
    [Theory]
    [InlineData(0, true, 0, 0)]
    [InlineData(1, true, 1, 0)]
    [InlineData(2, true, 0, 1)]
    [InlineData(2, true, 1, 1)]
    [InlineData(2, false, 1, 1)]
    public async Task SelectionBindingAndDialogResultControlPersistence(int selection, bool save, int size, int rate)
    {
        var completed = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var thread = new Thread(() =>
        {
            var root = Path.Combine(Path.GetTempPath(), $"can-batch-storage-ui-{Guid.NewGuid():N}");
            var path = Path.Combine(root, "cutlist-settings.json");
            try
            {
                var store = new CutlistSettingsStore(path);
                var initial = new CutlistSettings
                {
                    DefaultAuthor = "Jörg",
                    PublishedBatchStorage = BatchPublishedStoragePreference.SaveLocally
                };
                store.Save(initial);
                var model = new CutlistSettingsViewModel(store.Load()!);
                var dialog = new CutlistSettingsDialog(model)
                {
                    Width = 760,
                    Height = 680,
                    ShowActivated = false,
                    ShowInTaskbar = false
                };
                typeof(GeometryWindow).GetProperty("CustomGeometryStore", BindingFlags.Instance | BindingFlags.NonPublic)!
                    .SetValue(dialog, new WindowSettingsStore(Path.Combine(root, "geometry.json")));
                Exception? failure = null;
                dialog.Loaded += (_, _) => dialog.Dispatcher.BeginInvoke(DispatcherPriority.Background, new Action(() =>
                {
                    try
                    {
                        Assert.DoesNotContain(LogicalDescendants(dialog).OfType<CheckBox>(), box =>
                            box.Content is string label && label.Contains("Aufnahmequalitäten", StringComparison.OrdinalIgnoreCase));
                        Assert.Null(typeof(CutlistSettingsViewModel).GetProperty("IncludeOtherQualities"));
                        var selector = Assert.IsType<ComboBox>(dialog.FindName("PublishedBatchStorageSelector"));
                        Assert.Equal(3, selector.Items.Count);
                        Assert.Equal(1, selector.SelectedIndex);
                        Assert.Equal(BatchPublishedStoragePreference.SaveLocally, selector.SelectedValue);
                        selector.SelectedIndex = selection;
                        Assert.Equal((BatchPublishedStoragePreference)selection, model.PublishedBatchStorage);
                        var sizeSelector = Assert.IsType<ComboBox>(dialog.FindName("FileSizeLoadSelector"));
                        var rateSelector = Assert.IsType<ComboBox>(dialog.FindName("FrameRateLoadSelector"));
                        Assert.Equal(2, sizeSelector.Items.Count);
                        Assert.Equal(2, rateSelector.Items.Count);
                        Assert.Equal(CutlistFileSizeLoadPreference.Ask, sizeSelector.SelectedValue);
                        Assert.Equal(CutlistFrameRateLoadPreference.Ask, rateSelector.SelectedValue);
                        Assert.Equal("Nachfragen", model.FileSizeLoadOptions[0].Label);
                        Assert.Equal("Direkt laden", model.FileSizeLoadOptions[1].Label);
                        Assert.Equal("Nachfragen", model.FrameRateLoadOptions[0].Label);
                        Assert.Equal("Automatisch umrechnen und laden", model.FrameRateLoadOptions[1].Label);
                        sizeSelector.SelectedIndex = size;
                        Assert.Equal((CutlistFileSizeLoadPreference)size, model.FileSizeLoad);
                        Assert.Equal(CutlistFrameRateLoadPreference.Ask, model.FrameRateLoad);
                        rateSelector.SelectedIndex = rate;
                        Assert.Equal((CutlistFrameRateLoadPreference)rate, model.FrameRateLoad);
                        Assert.Equal((CutlistFileSizeLoadPreference)size, model.FileSizeLoad);
                        var button = Assert.IsType<Button>(dialog.FindName(save ? "SaveSettingsButton" : "CancelSettingsButton"));
                        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    }
                    catch (Exception exception)
                    {
                        failure = exception;
                        dialog.Close();
                    }
                }));
                var result = dialog.ShowDialog();
                if (failure is not null)
                    throw failure;
                Assert.Equal(save, result);
                // The caller persists only an accepted settings dialog.
                if (result == true)
                    store.Save(model.CreateSettings());
                var reopened = new CutlistSettingsViewModel(new CutlistSettingsStore(path).Load()!);
                Assert.Equal(save ? (BatchPublishedStoragePreference)selection : initial.PublishedBatchStorage,
                    reopened.PublishedBatchStorage);
                Assert.Equal(save ? (CutlistFileSizeLoadPreference)size : initial.FileSizeLoad, reopened.FileSizeLoad);
                Assert.Equal(save ? (CutlistFrameRateLoadPreference)rate : initial.FrameRateLoad, reopened.FrameRateLoad);
                Assert.Equal("Jörg", reopened.DefaultAuthor);
                completed.TrySetResult();
            }
            catch (Exception exception)
            {
                completed.TrySetException(exception);
            }
            finally
            {
                if (Directory.Exists(root))
                    Directory.Delete(root, recursive: true);
                Dispatcher.CurrentDispatcher.InvokeShutdown();
            }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        await completed.Task.WaitAsync(TimeSpan.FromSeconds(30));
    }

    private static IEnumerable<DependencyObject> LogicalDescendants(DependencyObject root) =>
        LogicalTreeHelper.GetChildren(root).OfType<DependencyObject>()
            .SelectMany(child => new[] { child }.Concat(LogicalDescendants(child)));
}
