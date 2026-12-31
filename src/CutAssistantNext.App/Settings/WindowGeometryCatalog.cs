using System.IO;
using System.Windows;
using CutAssistantNext.App.Dialogs;
using SpotlightWindow = SpotlightCan.App.MainWindow;

namespace CutAssistantNext.App.Settings;

internal static class WindowGeometryCatalog
{
    // These identifiers are part of the on-disk format. Keep them stable across renames.
    internal const string Main = "window";
    internal const string ScriptPicker = "naming-script-catalog-picker-window";
    internal const string ScriptManager = "naming-script-catalog-manage-window";

    internal static IReadOnlyDictionary<Type, string> Resizable { get; } = new Dictionary<Type, string>
    {
        [typeof(MainWindow)] = Main,
        [typeof(AacEmergencyDialog)] = "aac-emergency-window",
        [typeof(AppearanceSettingsDialog)] = "appearance-window",
        [typeof(AudioMp4BoxFallbackDialog)] = "audio-recovery-window",
        [typeof(AudioTrackCopyDialog)] = "audio-track-copy-window",
        [typeof(BatchCutWindow)] = "batch-window",
        [typeof(AutoBatchSelectionWindow)] = "auto-batch-selection-window",
        [typeof(CreditsDialog)] = "credits-window",
        [typeof(CutApplicationSettingsDialog)] = "cut-application-settings-window",
        [typeof(CutCompletionDialog)] = "cut-completion-window",
        [typeof(CutOutputDialog)] = "cut-output-window",
        [typeof(CutReviewWindow)] = "cut-review-window",
        [typeof(CutlistGenerationDialog)] = "cutlist-window",
        [typeof(CutlistRatingDialog)] = "cutlist-rating-window",
        [typeof(CutlistSearchResultsDialog)] = "cutlist-search-results-window",
        [typeof(CutlistSettingsDialog)] = "cutlist-settings-window",
        [typeof(FfmpegSettingsDialog)] = "ffmpeg-window",
        [typeof(FrameLoupeDialog)] = "frame-loupe-window",
        [typeof(JoinDialog)] = "join-window",
        [typeof(Mp4BoxProgressDialog)] = "cut-progress-window",
        [typeof(NamingScriptCatalogDialog)] = ScriptPicker,
        [typeof(NamingScriptEditorDialog)] = "naming-script-window",
        [typeof(NamingSettingsDialog)] = "naming-window",
        [typeof(OtrCanSettingsDialog)] = "otr-can-window",
        [typeof(ShortcutSettingsDialog)] = "shortcut-window",
        [typeof(VideoFolderSettingsDialog)] = "video-folders-window",
        [typeof(VideoInformationDialog)] = "video-information-window",
        [typeof(SpotlightWindow)] = "spotlight-window",
    };

    internal static WindowSettingsStore CreateStore(Type window, string? role = null) =>
        new(GetSettingsFilePath(window, role));

    internal static string GetSettingsFilePath(Type window, string? role = null)
    {
        var id = Resizable[window];
        if (window == typeof(NamingScriptCatalogDialog) && role == ScriptManager)
            id = role;
        else if (role is not null && role != id)
            throw new ArgumentException("Die Fensterrolle ist für diesen Fenstertyp nicht registriert.", nameof(role));

        return Path.Combine(Path.GetDirectoryName(WindowSettingsStore.GetDefaultSettingsFilePath())!, id + "-settings.json");
    }
}

