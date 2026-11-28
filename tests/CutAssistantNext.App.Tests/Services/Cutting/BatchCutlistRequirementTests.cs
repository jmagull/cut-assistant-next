using System.IO;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Metadata;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Tests.Services.Cutting;

public sealed class BatchCutlistRequirementTests : IDisposable
{
    private const string Source = "film.mp4";
    private readonly string _folder = Directory.CreateTempSubdirectory("can-batch-cutlist-").FullName;

    [Theory]
    [InlineData(CutEditingMode.Remove)]
    [InlineData(CutEditingMode.Keep)]
    public async Task FirstEnqueueRequiresSavingCurrentRangesAndReusesTheSavedCutlist(CutEditingMode mode)
    {
        var editor = new CutPlanViewModel();
        editor.Initialize(TimeSpan.FromSeconds(10), mode);
        editor.SetStart(TimeSpan.FromMilliseconds(43));
        editor.SetEnd(TimeSpan.FromTicks(40_000_003));
        var plan = CutlistSaveGuard.CreateSnapshot(editor);
        var canonical = Path.Combine(_folder, CutlistFileName.FromOriginal(Source));
        var saved = await BatchCutlistRequirement.EnsureSavedAsync(Source, 123, plan, null, _folder,
            () => Write(canonical, plan));

        Assert.Equal(canonical, saved);
        Assert.Equal(CutlistKeepSegmentBuilder.Build(plan).Select(segment => (segment.Start, segment.Duration)),
            CutlistFileReader.Read(canonical).Cuts.Select(segment => (segment.Start, segment.Duration)));
        Assert.Equal(canonical, await BatchCutlistRequirement.EnsureSavedAsync(Source, 123, plan, null, _folder,
            () => throw new InvalidOperationException("An unchanged cutlist should be reused.")));
    }

    [Fact]
    public async Task ChangedRangesRequireAnExplicitSaveAndCancellationLeavesTheForeignCutlistIntact()
    {
        var plan = Plan(2);
        var foreign = Write(Path.Combine(_folder, "foreign.cutlist"), plan);
        var original = File.ReadAllBytes(foreign);
        var edited = Plan(3);
        var calls = 0;

        Assert.Equal(foreign, await BatchCutlistRequirement.EnsureSavedAsync(Source, 123, plan, foreign, _folder,
            () => throw new InvalidOperationException("An unchanged cutlist should be reused.")));
        Assert.Null(await BatchCutlistRequirement.EnsureSavedAsync(Source, 123, edited, foreign, _folder,
            () => { calls++; return null; }));
        Assert.Equal(1, calls);
        Assert.Equal(original, File.ReadAllBytes(foreign));

        var separate = Path.Combine(_folder, "edited.cutlist");
        Assert.Equal(separate, await BatchCutlistRequirement.EnsureSavedAsync(Source, 123, edited, foreign, _folder,
            () => Write(separate, edited)));
        Assert.Equal(original, File.ReadAllBytes(foreign));
    }

    [Fact]
    public async Task FailedOrUnverifiableSaveCannotSatisfyTheRequirement()
    {
        var plan = Plan(2);
        var path = Write(Path.Combine(_folder, "wrong-source.cutlist"), plan, "other.mp4");
        Assert.False(BatchCutlistRequirement.Matches(path, Source, 123, plan));
        var otherSize = Write(Path.Combine(_folder, "wrong-size.cutlist"), plan, sourceSize: 321);
        Assert.False(BatchCutlistRequirement.Matches(otherSize, Source, 123, plan));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => BatchCutlistRequirement.EnsureSavedAsync(
            Source, 123, plan, path, _folder, () => throw new UnauthorizedAccessException()));
        await Assert.ThrowsAsync<IOException>(() => BatchCutlistRequirement.EnsureSavedAsync(
            Source, 123, plan, path, _folder, () => Path.Combine(_folder, "not-written.cutlist")));
    }

    [Fact]
    public void UnfinishedSchnittmarkeCannotBeSavedForBatch()
    {
        var editor = new CutPlanViewModel();
        editor.Initialize(TimeSpan.FromSeconds(10));
        editor.SetStart(TimeSpan.FromSeconds(2));
        Assert.Equal(CutlistSaveGuard.Message, Assert.Throws<InvalidOperationException>(
            () => CutlistSaveGuard.CreateSnapshot(editor)).Message);
    }

    private static CutPlan Plan(int cutStart)
    {
        var plan = new CutPlan(TimeSpan.FromSeconds(10));
        plan.Add(new(TimeSpan.FromSeconds(cutStart), TimeSpan.FromSeconds(4)));
        return plan;
    }

    private static string Write(string path, CutPlan plan, string source = Source, long sourceSize = 123)
    {
        var cuts = CutlistKeepSegmentBuilder.Build(plan);
        var general = new CutlistGeneralMetadata { ApplyToFile = source, OriginalFileSizeBytes = sourceSize, NoOfCuts = cuts.Count };
        CutlistFileWriter.WriteSafely(path, new CutlistDocument(general, cuts, new CutlistInfoMetadata()));
        return path;
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);
}
