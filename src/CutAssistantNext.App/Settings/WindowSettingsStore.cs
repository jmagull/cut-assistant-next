using System.IO;
using System.Text;
using System.Text.Json;
using CutAssistantNext.Core;

namespace CutAssistantNext.App.Settings;

internal sealed record WindowSettings
{
    public double Width { get; init; }

    public double Height { get; init; }

    public double? Left { get; init; }

    public double? Top { get; init; }

    public double? DpiScale { get; init; }
    public int? GeometryVersion { get; init; }
    public string? MonitorName { get; init; }
    public double? WorkAreaLeft { get; init; }
    public double? WorkAreaTop { get; init; }

    public bool IsMaximized { get; init; }
    public double? ScriptExpressionFraction { get; init; }

    public ShortcutColumnWidths? ShortcutColumns { get; init; }

    public double? Volume { get; init; }

    public string? SeekStepSeconds { get; init; }
}

internal sealed record ShortcutColumnWidths(string? Group, string? Function, string? Standard, string? Binding);

internal sealed class WindowSettingsStore
{
    private const string SettingsDirectoryName =
        "Settings";

    private const string SettingsFileName =
        "window-settings.json";

    private static readonly UTF8Encoding Utf8WithoutBom =
        new(encoderShouldEmitUTF8Identifier: false);

    private readonly string _settingsFilePath;
    internal static string? TestDirectory { get; set; }

    public WindowSettingsStore()
        : this(GetDefaultSettingsFilePath())
    {
    }

    internal WindowSettingsStore(
        string settingsFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            settingsFilePath);

        _settingsFilePath =
            Path.GetFullPath(settingsFilePath);
    }

    public WindowSettings? Load()
    {
        try
        {
            using var stream = new FileStream(_settingsFilePath, FileMode.Open, FileAccess.Read,
                FileShare.Read | FileShare.Delete);
            using var reader = new StreamReader(stream, Utf8WithoutBom);
            return JsonSerializer.Deserialize<WindowSettings>(reader.ReadToEnd());
        }
        catch
        {
            // Fehlerhafte oder nicht lesbare Einstellungen
            // dürfen den Anwendungsstart nicht verhindern.
            return null;
        }
    }

    public bool Save(
        WindowSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

        var temporaryPath = _settingsFilePath + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            var directoryPath =
                Path.GetDirectoryName(_settingsFilePath);

            if (!string.IsNullOrWhiteSpace(directoryPath))
            {
                Directory.CreateDirectory(directoryPath);
            }

            var json = JsonSerializer.Serialize(
                settings,
                new JsonSerializerOptions
                {
                    WriteIndented = true
                });

            File.WriteAllText(
                temporaryPath,
                json,
                Utf8WithoutBom);
            File.Move(temporaryPath, _settingsFilePath, overwrite: true);

            return true;
        }
        catch
        {
            // Einstellungsfehler dürfen die Anwendung
            // nicht beeinträchtigen.
            return false;
        }
        finally
        {
            try { File.Delete(temporaryPath); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        }
    }

    internal static string GetDefaultSettingsFilePath()
    {
        return TestDirectory is { } directory ? Path.Combine(directory, SettingsFileName) : Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            ApplicationInfo.ProductName,
            SettingsDirectoryName,
            SettingsFileName);
    }
}
