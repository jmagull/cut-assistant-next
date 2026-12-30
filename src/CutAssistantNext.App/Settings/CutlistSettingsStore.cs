using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using CutAssistantNext.Core;

namespace CutAssistantNext.App.Settings;

[JsonConverter(typeof(CutlistLoadPreferenceJsonConverter<CutlistFileSizeLoadPreference>))]
internal enum CutlistFileSizeLoadPreference { Ask, LoadDirectly }

[JsonConverter(typeof(CutlistLoadPreferenceJsonConverter<CutlistFrameRateLoadPreference>))]
internal enum CutlistFrameRateLoadPreference { Ask, ConvertAndLoad }

// Store stable named choices. Invalid optional values must neither authorize an
// automatic load nor discard other valid preferences in the same settings file.
internal sealed class CutlistLoadPreferenceJsonConverter<T> : JsonConverter<T> where T : struct, Enum
{
    public CutlistLoadPreferenceJsonConverter() { }

    public override T Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        if (reader.TokenType == JsonTokenType.String && reader.GetString() is { } name &&
            Enum.TryParse<T>(name, out var value) && Enum.IsDefined(value) && value.ToString() == name)
            return value;
        if (reader.TokenType is JsonTokenType.StartObject or JsonTokenType.StartArray) reader.Skip();
        return default; // Ask for both preferences
    }

    public override void Write(Utf8JsonWriter writer, T value, JsonSerializerOptions options) =>
        writer.WriteStringValue((Enum.IsDefined(value) ? value : default).ToString());
}

internal sealed class CutlistSettings
{
    internal const string OtrCanQuickText = "Mit otr-can framegenau geschnitten.";

    // Legacy profiles omit this field (default suggestion) or explicitly clear it. New saves use QuickTexts only.
    public string? QuickText6 { get; init; } = OtrCanQuickText;

    internal IReadOnlyList<string> GetQuickTexts() =>
        (QuickTexts ?? []).Concat(QuickText6 is null ? [] : [QuickText6])
            .Where(text => !string.IsNullOrWhiteSpace(text)).ToArray();

    public List<string> FavoriteAuthors { get; init; } = [];

    // Older profiles only had placeholder rows. Once saved in the new editor,
    // even an intentionally empty list is authoritative.
    public bool FavoriteAuthorsInitialized { get; init; }

    internal IReadOnlyList<string> GetFavoriteAuthors() =>
        (FavoriteAuthors ?? []).Where(name => !string.IsNullOrWhiteSpace(name))
            .Select(name => name.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToArray();

    public string DefaultAuthor { get; init; } =
        string.Empty;

    public List<string> QuickTexts { get; init; } =
        [];

    private BatchPublishedStoragePreference _publishedBatchStorage = BatchPublishedStoragePreference.Ask;

    public BatchPublishedStoragePreference PublishedBatchStorage
    {
        get => _publishedBatchStorage;
        init => _publishedBatchStorage = Enum.IsDefined(value) ? value : BatchPublishedStoragePreference.Ask;
    }

    private CutlistFileSizeLoadPreference _fileSizeLoad = CutlistFileSizeLoadPreference.Ask;
    private CutlistFrameRateLoadPreference _frameRateLoad = CutlistFrameRateLoadPreference.Ask;

    public CutlistFileSizeLoadPreference FileSizeLoad
    {
        get => _fileSizeLoad;
        init => _fileSizeLoad = Enum.IsDefined(value) ? value : CutlistFileSizeLoadPreference.Ask;
    }

    public CutlistFrameRateLoadPreference FrameRateLoad
    {
        get => _frameRateLoad;
        init => _frameRateLoad = Enum.IsDefined(value) ? value : CutlistFrameRateLoadPreference.Ask;
    }

    public static CutlistSettings CreateDefault()
    {
        return new CutlistSettings
        {

            QuickTexts =
            [
                "Keine Werbung gefunden.",
                "Werbung vollständig entfernt.",
                "Unter Verwendung von MP4Box aus dem GPAC Paket geschnitten.",
                "Teil 1 von 2",
                "Teil 2 von 2"
            ]
        };
    }
}

internal sealed class CutlistSettingsStore
{
    private const string SettingsDirectoryName =
        "Settings";

    private const string SettingsFileName =
        "cutlist-settings.json";

    private static readonly UTF8Encoding Utf8WithoutBom =
        new(encoderShouldEmitUTF8Identifier: false);

    private readonly string _settingsFilePath;

    public CutlistSettingsStore()
        : this(GetDefaultSettingsFilePath())
    {
    }

    internal CutlistSettingsStore(
        string settingsFilePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(
            settingsFilePath);

        _settingsFilePath =
            Path.GetFullPath(settingsFilePath);
    }

    public CutlistSettings? Load()
    {
        try
        {
            if (!File.Exists(_settingsFilePath))
            {
                return null;
            }

            var json = File.ReadAllText(
                _settingsFilePath,
                Utf8WithoutBom);

            return JsonSerializer.Deserialize<CutlistSettings>(
                json);
        }
        catch
        {
            return null;
        }
    }

    public void Save(
        CutlistSettings settings)
    {
        ArgumentNullException.ThrowIfNull(settings);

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
                _settingsFilePath,
                json,
                Utf8WithoutBom);
        }
        catch
        {
            // Einstellungsfehler dürfen die Anwendung
            // nicht beeinträchtigen.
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
