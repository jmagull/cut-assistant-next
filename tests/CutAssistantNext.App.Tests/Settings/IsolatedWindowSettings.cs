using System.IO;
using System.Runtime.CompilerServices;
using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App.Tests.Settings;

internal static class IsolatedWindowSettings
{
    [ModuleInitializer]
    internal static void UseTemporaryProfile()
    {
        var directory = Path.Combine(Path.GetTempPath(), "can-tests-window-settings-" + Guid.NewGuid().ToString("N"));
        Directory.CreateDirectory(directory);
        WindowSettingsStore.TestDirectory = directory;
        AppDomain.CurrentDomain.ProcessExit += (_, _) =>
        {
            try { if (Directory.Exists(directory)) Directory.Delete(directory, recursive: true); }
            catch (IOException) { }
            catch (UnauthorizedAccessException) { }
        };
    }
}

