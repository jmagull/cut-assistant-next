using System.IO;
using System.Text.Json;
using CutAssistantNext.App.Services.Cutting;

namespace CutAssistantNext.App.Settings;

internal sealed class AutoBatchSettingsStore
{
    private readonly string _path;
    internal AutoBatchSettingsStore() : this(Path.Combine(
        Path.GetDirectoryName(WindowSettingsStore.GetDefaultSettingsFilePath())!, "auto-batch-settings.json")) { }
    internal AutoBatchSettingsStore(string path) => _path = Path.GetFullPath(path);

    internal CutEngineKind Load()
    {
        try
        {
            return JsonSerializer.Deserialize<string>(File.ReadAllText(_path)) switch
            {
                nameof(CutEngineKind.Mp4Box) => CutEngineKind.Mp4Box,
                nameof(CutEngineKind.OtrCan) => CutEngineKind.OtrCan,
                _ => CutEngineKind.OtrCanLight
            };
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException)
        { return CutEngineKind.OtrCanLight; }
    }

    internal void Save(CutEngineKind engine)
    {
        if (!Enum.IsDefined(engine)) throw new ArgumentOutOfRangeException(nameof(engine));
        Directory.CreateDirectory(Path.GetDirectoryName(_path)!);
        var temporary = _path + "." + Guid.NewGuid().ToString("N") + ".tmp";
        try
        {
            File.WriteAllText(temporary, JsonSerializer.Serialize(engine.ToString()));
            File.Move(temporary, _path, overwrite: true);
        }
        finally { if (File.Exists(temporary)) File.Delete(temporary); }
    }
}