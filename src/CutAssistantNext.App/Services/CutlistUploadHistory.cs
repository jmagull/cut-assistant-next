using System.Collections.Concurrent;
using System.IO;
using System.Security.Cryptography;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services;

internal sealed record BatchCutlistUpload(string FileName, string OriginalFileName, string Fingerprint, byte[] Payload);

internal sealed class CutlistUploadHistory
{
    private readonly string _directory;
    private readonly ConcurrentDictionary<string, byte> _owned = new();
    private readonly ConcurrentDictionary<string, byte> _uploaded = new();

    internal CutlistUploadHistory(string? directory = null) =>
        _directory = directory ?? Path.Combine(Path.GetDirectoryName(WindowSettingsStore.GetDefaultSettingsFilePath())!,
            "cutlist-upload-history");

    internal void RememberOwn(CutlistDocument document) => Remember(Fingerprint(document), ".own", _owned);

    internal void RememberUploaded(string fingerprint) => Remember(fingerprint, ".uploaded", _uploaded);

    internal bool WasUploaded(string fingerprint) => Contains(fingerprint, ".uploaded", _uploaded);

    internal BatchCutlistUpload? CaptureOwn(string path, CutlistDocument document)
    {
        var fingerprint = Fingerprint(document);
        return Contains(fingerprint, ".own", _owned)
            ? new(Path.GetFileName(path), document.General.ApplyToFile, fingerprint,
                CutlistServerUploadPayloadFactory.CreateBytes(document))
            : null;
    }

    internal FileStream AcquireUploadLock(string fingerprint)
    {
        Directory.CreateDirectory(_directory);
        return new FileStream(Marker(fingerprint, ".lock"), FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
    }

    internal static string Fingerprint(CutlistDocument document) =>
        Convert.ToHexString(SHA256.HashData(CutlistFileWriter.CreateBytes(document)));

    private string Marker(string fingerprint, string extension) => Path.Combine(_directory, fingerprint + extension);

    private bool Contains(string fingerprint, string extension, ConcurrentDictionary<string, byte> cache) =>
        cache.ContainsKey(fingerprint) || File.Exists(Marker(fingerprint, extension));

    private void Remember(string fingerprint, string extension, ConcurrentDictionary<string, byte> cache)
    {
        cache.TryAdd(fingerprint, 0);
        try
        {
            Directory.CreateDirectory(_directory);
            using var marker = new FileStream(Marker(fingerprint, extension), FileMode.OpenOrCreate,
                FileAccess.Write, FileShare.ReadWrite);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException)
        {
            System.Diagnostics.Trace.TraceWarning("Cutlist-Uploadstatus konnte nur für diese Sitzung gespeichert werden: {0}",
                exception.Message);
        }
    }
}
