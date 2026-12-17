using System.IO;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.State;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Naming;

namespace CutAssistantNext.App.Tests.Services.Cutting;

public sealed class BatchCutEditorSnapshotTests
{
    [Theory]
    [InlineData(CutEditingMode.Remove)]
    [InlineData(CutEditingMode.Keep)]
    public void RestoresExactSessionRangesAndKeepsOriginalForeignReference(CutEditingMode mode)
    {
        using var folder = new TemporarySource();
        var duration = TimeSpan.FromSeconds(12);
        var original = new CutPlan(duration);
        var state = new CutlistWorkState();
        state.Import(original, true, false, null, null, protectLocalSource: false);
        var snapshot = new BatchCutEditorSnapshot(BatchSourceIdentity.Read(folder.FilePath), duration, state.Capture(),
            new("{Title}", NameTemplateContextFactory.Create("source.mp4")), "Autor", null, false, false);
        var requested = new CutRequest(folder.FilePath, Path.Combine(folder.Root, "output.mp4"),
            [new(TimeSpan.FromTicks(10_000_001), TimeSpan.FromTicks(20_000_005)),
             new(TimeSpan.FromSeconds(5), TimeSpan.FromSeconds(2))]);

        var plan = snapshot.CreatePlan(requested);
        var editor = new CutPlanViewModel();
        editor.Initialize(duration, mode);
        editor.LoadCutPlan(plan);
        state.Restore(snapshot.Work, plan, protectedStand: false);
        var restored = CutRequestFactory.Create(folder.FilePath, requested.OutputFilePath, editor.CreateCutPlanSnapshot());
        Assert.Equal(requested.KeepSegments.Select(keep => (keep.Start, keep.Duration)),
            restored.KeepSegments.Select(keep => (keep.Start, keep.Duration)));
        Assert.True(state.NeedsProtection(editor));
        Assert.True(state.CanClaimOwn(plan));
        editor.LoadCutPlan(original);
        Assert.False(state.NeedsProtection(editor));
        Assert.False(state.CanClaimOwn(original));
        Assert.True(state.CanUseServerSnapshot(original));
    }

    [Fact]
    public void SourceIdentityRejectsMissingAndChangedFile()
    {
        using var folder = new TemporarySource();
        var identity = BatchSourceIdentity.Read(folder.FilePath);
        identity.Verify(folder.FilePath);
        File.AppendAllText(folder.FilePath, "changed");
        Assert.Throws<IOException>(() => identity.Verify(folder.FilePath));
        File.Delete(folder.FilePath);
        Assert.Throws<FileNotFoundException>(() => identity.Verify(folder.FilePath));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(4)]
    [InlineData(7)]
    public void FingerprintDetectsChangedSampledBytesWithUnchangedMetadata(int block)
    {
        using var folder = new TemporarySource();
        File.WriteAllBytes(folder.FilePath, new byte[8 * BatchSourceIdentity.SampleBytes]);
        var identity = BatchSourceIdentity.Read(folder.FilePath);
        using (var stream = File.OpenWrite(folder.FilePath))
        {
            stream.Position = block * BatchSourceIdentity.SampleBytes;
            stream.WriteByte(17);
        }
        File.SetLastWriteTimeUtc(folder.FilePath, identity.LastWriteUtc);
        identity.VerifyMetadata(folder.FilePath);
        Assert.Throws<IOException>(() => identity.Verify(folder.FilePath));
    }

    [Fact]
    public void FingerprintReadsAllBytesOfSmallFilesAndLeavesUnsampledAreasOfLongFilesOutsideItsScope()
    {
        using var folder = new TemporarySource();
        var small = BatchSourceIdentity.Read(folder.FilePath);
        Assert.Equal(Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(File.ReadAllBytes(folder.FilePath))),
            small.Fingerprint);
        File.WriteAllBytes(folder.FilePath, new byte[8 * BatchSourceIdentity.SampleBytes]);
        var large = BatchSourceIdentity.Read(folder.FilePath);
        using (var stream = File.OpenWrite(folder.FilePath))
        {
            stream.Position = 2 * BatchSourceIdentity.SampleBytes;
            stream.WriteByte(17);
        }
        File.SetLastWriteTimeUtc(folder.FilePath, large.LastWriteUtc);
        large.Verify(folder.FilePath);
    }

    private sealed class TemporarySource : IDisposable
    {
        internal string Root { get; } = Directory.CreateTempSubdirectory("can-editor-snapshot-").FullName;
        internal string FilePath => Path.Combine(Root, "source.mp4");
        internal TemporarySource() => File.WriteAllText(FilePath, "source");
        public void Dispose() => Directory.Delete(Root, recursive: true);
    }
}
