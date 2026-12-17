using System.IO;
using System.Security.Cryptography;
using CutAssistantNext.App.State;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Services.Cutting;

internal sealed record BatchSourceIdentity(long Length, DateTime CreationUtc, DateTime LastWriteUtc, string Fingerprint)
{
    internal const int SampleBytes = 64 * 1024;

    internal static BatchSourceIdentity Read(string path)
    {
        var metadata = ReadMetadata(path);
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read, 1, FileOptions.RandomAccess);
        if (stream.Length != metadata.Length) throw Changed();
        using var hash = IncrementalHash.CreateHash(HashAlgorithmName.SHA256);
        if (stream.Length <= 3L * SampleBytes)
        {
            var bytes = new byte[(int)stream.Length];
            stream.ReadExactly(bytes);
            hash.AppendData(bytes);
        }
        else
        {
            var bytes = new byte[SampleBytes];
            foreach (var offset in new[] { 0L, (stream.Length - SampleBytes) / 2, stream.Length - SampleBytes })
            {
                stream.Position = offset;
                stream.ReadExactly(bytes);
                hash.AppendData(bytes);
            }
        }
        if (ReadMetadata(path) != metadata) throw Changed();
        return new(metadata.Length, metadata.CreationUtc, metadata.LastWriteUtc, Convert.ToHexString(hash.GetHashAndReset()));
    }

    internal void Verify(string path)
    {
        VerifyMetadata(path);
        if (Read(path) != this) throw Changed();
    }

    internal void VerifyMetadata(string path)
    {
        if (ReadMetadata(path) != (Length, CreationUtc, LastWriteUtc)) throw Changed();
    }

    private static (long Length, DateTime CreationUtc, DateTime LastWriteUtc) ReadMetadata(string path)
    {
        var file = new FileInfo(path);
        if (!file.Exists) throw new FileNotFoundException("Die Videodatei ist nicht erreichbar.", path);
        return (file.Length, file.CreationTimeUtc, file.LastWriteTimeUtc);
    }

    private static IOException Changed() =>
        new("Die Videodatei hat sich seit der Erfassung geändert. Bitte die Datei neu prüfen.");
}

internal sealed record BatchCutEditorSnapshot(BatchSourceIdentity Source, TimeSpan MediaDuration,
    CutlistWorkState.Snapshot Work, CutNamingState Naming, string? Author, string? IntendedApplication,
    bool Published, bool RequiresMp4BoxTailCheck)
{
    internal CutPlan CreatePlan(CutRequest request)
    {
        var keeps = request.KeepSegments.Select(keep => new CutlistKeepSegment(keep.Start, keep.Duration)).ToArray();
        if (keeps.Any(keep => keep.End > MediaDuration))
            throw new InvalidDataException("Der Schnittstand passt nicht zur ursprünglichen Videodauer.");
        var plan = new CutPlan(MediaDuration);
        foreach (var removal in CutlistRemoveSegmentBuilder.Build(MediaDuration, keeps))
            plan.Add(removal);
        return plan;
    }
}
