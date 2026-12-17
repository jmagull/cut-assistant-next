namespace CutAssistantNext.App.Services.Cutting;

public enum CutEngineKind
{
    Mp4Box,
    OtrCan,
    OtrCanLight
}

internal static class CutEngineNames
{
    public static string DisplayName(this CutEngineKind kind) => kind switch
    {
        CutEngineKind.Mp4Box => "MP4Box",
        CutEngineKind.OtrCan => "otr-can",
        CutEngineKind.OtrCanLight => "otr-can Light",
        _ => throw new ArgumentOutOfRangeException(nameof(kind))
    };
}
