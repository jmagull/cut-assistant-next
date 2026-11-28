using System.IO;
using System.Windows;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App.Tests.Settings;

[Collection("WpfUi")]
public sealed class DialogWindowSettingsTests
{
    [Fact]
    public void EachDialogHasItsOwnFileAndCutlistKeepsTheExistingPath()
    {
        var paths = WindowGeometryCatalog.Resizable.Keys.Where(type => type != typeof(MainWindow))
            .Select(type => WindowGeometryCatalog.GetSettingsFilePath(type)).ToArray();
        Assert.Equal(paths.Length, paths.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.All(paths, path =>
        {
            Assert.Equal(Path.GetDirectoryName(WindowSettingsStore.GetDefaultSettingsFilePath()), Path.GetDirectoryName(path));
            Assert.NotEqual(WindowSettingsStore.GetDefaultSettingsFilePath(), path);
        });
        Assert.Equal("cutlist-window-settings.json", Path.GetFileName(WindowGeometryCatalog.GetSettingsFilePath(typeof(CutlistGenerationDialog))));
        Assert.Equal("naming-window-settings.json", Path.GetFileName(WindowGeometryCatalog.GetSettingsFilePath(typeof(NamingSettingsDialog))));
        Assert.Equal("naming-script-window-settings.json", Path.GetFileName(WindowGeometryCatalog.GetSettingsFilePath(typeof(NamingScriptEditorDialog))));
    }

    [Fact]
    public void MissingSettingsPreserveDefaultSize()
    {
        var size = Restore(null);
        Assert.Equal(900, size.Bounds.Width);
        Assert.Equal(620, size.Bounds.Height);
        Assert.False(size.IsMaximized);
    }

    [Fact]
    public void SavedSizeAndMaximizationAreRestored()
    {
        var size = Restore(new() { Width = 1250, Height = 900, IsMaximized = true });
        Assert.Equal(1250, size.Bounds.Width);
        Assert.Equal(900, size.Bounds.Height);
        Assert.True(size.IsMaximized);
    }

    [Theory]
    [InlineData(double.NaN, double.PositiveInfinity)]
    [InlineData(double.NegativeInfinity, -10)]
    [InlineData(0, 0)]
    public void InvalidSavedDimensionsUseDefaults(double width, double height)
    {
        var size = Restore(new() { Width = width, Height = height });
        Assert.Equal(900, size.Bounds.Width);
        Assert.Equal(620, size.Bounds.Height);
    }

    [Fact]
    public void SizeIsBoundedByMinimumAndAvailableArea()
    {
        var size = Restore(new() { Width = 50000, Height = 10 });
        Assert.Equal(1920, size.Bounds.Width);
        Assert.Equal(450, size.Bounds.Height);
    }

    [Fact]
    public void SmallerWorkAreaAlsoReducesTheEffectiveMinimum()
    {
        var size = WindowGeometrySettings.Restore(new() { Width = 1400, Height = 1000 },
            [new(new(0, 0, 640, 400), 1)], new(0, 0, 640, 400), 900, 620, 700, 450);
        Assert.Equal(640, size.Bounds.Width);
        Assert.Equal(400, size.Bounds.Height);
        Assert.Equal(640, size.MinWidth);
        Assert.Equal(400, size.MinHeight);
    }

    [Theory]
    [InlineData(double.NaN, 700)]
    [InlineData(900, double.PositiveInfinity)]
    [InlineData(0, 700)]
    public void InvalidCapturedBoundsAreNotSaved(double width, double height)
    {
        Assert.False(WindowGeometrySettings.HasSize(new() { Width = width, Height = height }));
    }

    [Fact]
    public void SeparateStoreInstancesPreservePreferencesAcrossRuns()
    {
        var directory = Path.Combine(Path.GetTempPath(), "can-dialog-size-" + Guid.NewGuid().ToString("N"));
        try
        {
            var progress = Path.Combine(directory, "progress.json");
            var completion = Path.Combine(directory, "completion.json");
            Assert.True(new WindowSettingsStore(progress).Save(new() { Width = 1250, Height = 900, IsMaximized = true }));
            Assert.True(new WindowSettingsStore(completion).Save(new() { Width = 800, Height = 700 }));
            var restored = Restore(new WindowSettingsStore(progress).Load());
            Assert.Equal(1250, restored.Bounds.Width);
            Assert.Equal(900, restored.Bounds.Height);
            Assert.True(restored.IsMaximized);
            Assert.Equal(800, new WindowSettingsStore(completion).Load()!.Width);
        }
        finally
        {
            File.Delete(Path.Combine(directory, "progress.json"));
            File.Delete(Path.Combine(directory, "completion.json"));
            if (Directory.Exists(directory)) Directory.Delete(directory);
        }
    }

    [Fact]
    public void BrokenSettingsFileUsesDefaults()
    {
        var path = Path.GetTempFileName();
        try
        {
            File.WriteAllText(path, "{broken");
            Assert.Equal(900, Restore(new WindowSettingsStore(path).Load()).Bounds.Width);
        }
        finally { File.Delete(path); }
    }

    private static WindowGeometryPlacement Restore(WindowSettings? settings) =>
        WindowGeometrySettings.Restore(settings, [new(new(0, 0, 1920, 1080), 1)],
            new(0, 0, 1920, 1080), 900, 620, 700, 450);
}
