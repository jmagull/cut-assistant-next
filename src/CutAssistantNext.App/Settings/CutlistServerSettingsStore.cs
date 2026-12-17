using System.IO;
using System.Text;
using System.Text.Json;
using CutAssistantNext.Core;

namespace CutAssistantNext.App.Settings;

internal sealed class CutlistServerSettings
{
    public bool IncludeOtherQualities { get; init; } = true;

    public string PersonalServerUrl { get; init; } =
        string.Empty;

    public static CutlistServerSettings CreateDefault()
    {
        return new CutlistServerSettings();
    }
}

internal sealed class CutlistServerSettingsStore
{
    private const string SettingsDirectoryName =
        "Settings";

    private const string SettingsFileName =
        "cutlist-server-settings.json";

    private static readonly UTF8Encoding Utf8WithoutBom =
        new(encoderShouldEmitUTF8Identifier: false);

    private readonly string _settingsFilePath;

    public CutlistServerSettingsStore()
        : this(GetDefaultSettingsFilePath())
    {
    }

    internal CutlistServerSettingsStore(
        string settingsFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            settingsFilePath);

        _settingsFilePath =
            Path.GetFullPath(
                settingsFilePath);
    }

    public CutlistServerSettings? Load()
    {
        try
        {
            if (!File.Exists(
                    _settingsFilePath))
            {
                return null;
            }

            var json =
                File.ReadAllText(
                    _settingsFilePath,
                    Utf8WithoutBom);

            return JsonSerializer.Deserialize<CutlistServerSettings>(
                json);
        }
        catch
        {
            return null;
        }
    }

    public void Save(
        CutlistServerSettings settings)
    {
        ArgumentNullException.ThrowIfNull(
            settings);

        var temporaryPath = $"{_settingsFilePath}.{Guid.NewGuid():N}.tmp";
        try
        {
            var directoryPath =
                Path.GetDirectoryName(
                    _settingsFilePath);

            if (!string.IsNullOrWhiteSpace(
                    directoryPath))
            {
                Directory.CreateDirectory(
                    directoryPath);
            }

            var json =
                JsonSerializer.Serialize(
                    settings,
                    new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });

            File.WriteAllText(temporaryPath, json, Utf8WithoutBom);
            File.Move(temporaryPath, _settingsFilePath, overwrite: true);
        }
        catch
        {
            // Einstellungsfehler dürfen die Anwendung
            // nicht beeinträchtigen.
        }
        finally
        {
            try { File.Delete(temporaryPath); }
            catch (Exception error) when (error is IOException or UnauthorizedAccessException) { }
        }
    }

    internal static string GetDefaultSettingsFilePath()
    {
        return Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            ApplicationInfo.ProductName,
            SettingsDirectoryName,
            SettingsFileName);
    }
}
