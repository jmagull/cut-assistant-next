using System.IO;
using System.Windows;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Settings;
using SpotlightWindow = SpotlightCan.App.MainWindow;

namespace CutAssistantNext.App.Tests.Settings;

public sealed class WindowGeometryCatalogTests
{
    [Fact]
    public void EveryCanWindowIsRegisteredOrHasAnExplicitFixedSizeException()
    {
        Type[] fixedSize =
        [
            typeof(BatchAudioDecisionDialog),
            typeof(BatchCutlistStorageDialog),
            typeof(BatchExitDialog),
            typeof(CutlistEndFragmentDialog),
            typeof(CutlistRatingQuestionDialog),
            typeof(FrameLoupeSettingsDialog),
        ];

        var canWindows = typeof(MainWindow).Assembly.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(Window)) && type != typeof(GeometryWindow) && !type.IsAbstract);
        var spotlightWindows = typeof(SpotlightWindow).Assembly.GetTypes()
            .Where(type => type.IsSubclassOf(typeof(Window)) && !type.IsAbstract);

        Assert.Equal(canWindows.Concat(spotlightWindows).OrderBy(type => type.FullName),
            WindowGeometryCatalog.Resizable.Keys.Concat(fixedSize).OrderBy(type => type.FullName));
        Assert.All(WindowGeometryCatalog.Resizable.Keys.Where(type => type != typeof(SpotlightWindow)),
            type => Assert.True(type.IsSubclassOf(typeof(GeometryWindow)), type.FullName));
        Assert.All(fixedSize, type => Assert.False(type.IsSubclassOf(typeof(GeometryWindow)), type.FullName));
    }

    [Fact]
    public void RolesAreIndependentAndEveryExistingFileNameIsPreserved()
    {
        var defaultPaths = WindowGeometryCatalog.Resizable.Keys.Select(type => WindowGeometryCatalog.GetSettingsFilePath(type));
        var allPaths = defaultPaths.Append(WindowGeometryCatalog.GetSettingsFilePath(typeof(NamingScriptCatalogDialog),
            WindowGeometryCatalog.ScriptManager)).ToArray();
        Assert.Equal(allPaths.Length, allPaths.Distinct(StringComparer.OrdinalIgnoreCase).Count());
        Assert.Equal(WindowSettingsStore.GetDefaultSettingsFilePath(), WindowGeometryCatalog.GetSettingsFilePath(typeof(MainWindow)));
        Assert.Equal("cut-output-window-settings.json", FileName<CutOutputDialog>());
        Assert.Equal("cut-progress-window-settings.json", FileName<Mp4BoxProgressDialog>());
        Assert.Equal("cut-completion-window-settings.json", FileName<CutCompletionDialog>());
        Assert.Equal("cutlist-window-settings.json", FileName<CutlistGenerationDialog>());
        Assert.Equal("batch-window-settings.json", FileName<BatchCutWindow>());
        Assert.Equal("spotlight-window-settings.json", FileName<SpotlightWindow>());
        Assert.Equal("naming-window-settings.json", FileName<NamingSettingsDialog>());
        Assert.Equal("naming-script-window-settings.json", FileName<NamingScriptEditorDialog>());
        Assert.Throws<ArgumentException>(() => WindowGeometryCatalog.GetSettingsFilePath(typeof(BatchCutWindow),
            WindowGeometryCatalog.ScriptManager));
    }

    private static string FileName<T>() => Path.GetFileName(WindowGeometryCatalog.GetSettingsFilePath(typeof(T)));
}

