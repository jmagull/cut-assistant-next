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
        var saved = await Prepare(plan, null, BatchCutlistStorage.Required, UnexpectedPrompt, () => Write(canonical, plan));

        Assert.Equal(canonical, saved!.LocalPath);
        Assert.Equal(CutlistKeepSegmentBuilder.Build(plan).Select(segment => (segment.Start, segment.Duration)),
            CutlistFileReader.Read(canonical).Cuts.Select(segment => (segment.Start, segment.Duration)));
        Assert.Equal(canonical, (await Prepare(plan, null, BatchCutlistStorage.Required, UnexpectedPrompt, UnexpectedSave))!.LocalPath);
    }

    [Fact]
    public async Task ModifiedCutlistAllowsExplicitDirectEnqueueButNeverFallsBackAfterCancel()
    {
        var plan = Plan(2);
        var foreign = Write(Path.Combine(_folder, "foreign.cutlist"), plan);
        var original = File.ReadAllBytes(foreign);
        var edited = Plan(3);
        var calls = 0;

        Assert.Equal(foreign, (await Prepare(plan, foreign, BatchCutlistStorage.Modified, UnexpectedPrompt, UnexpectedSave))!.LocalPath);
        var direct = await Prepare(edited, foreign, BatchCutlistStorage.Modified, mode =>
        {
            Assert.Equal(BatchCutlistStorage.Modified, mode);
            return BatchCutlistChoice.Direct;
        }, UnexpectedSave);
        Assert.Equal(new BatchCutlistSelection(null, BatchCutlistStorage.Modified), direct);
        Assert.Null(await Prepare(edited, foreign, BatchCutlistStorage.Modified, _ => BatchCutlistChoice.Cancel, UnexpectedSave));
        Assert.Null(await Prepare(edited, foreign, BatchCutlistStorage.Modified, _ => BatchCutlistChoice.Save,
            () => { calls++; return null; }));
        Assert.Equal(1, calls);
        Assert.Equal(original, File.ReadAllBytes(foreign));

        var separate = Path.Combine(_folder, "edited.cutlist");
        Assert.Equal(separate, (await Prepare(edited, foreign, BatchCutlistStorage.Modified, _ => BatchCutlistChoice.Save,
            () => Write(separate, edited)))!.LocalPath);
        Assert.Equal(original, File.ReadAllBytes(foreign));
    }

    [Fact]
    public async Task PublishedRangesOfferLocalCopyOrDirectEnqueueAndReuseAnExistingCopy()
    {
        var plan = Plan(2);
        var direct = await Prepare(plan, null, BatchCutlistStorage.Published, mode =>
        {
            Assert.Equal(BatchCutlistStorage.Published, mode);
            return BatchCutlistChoice.Direct;
        }, UnexpectedSave);
        Assert.Equal(new BatchCutlistSelection(null, BatchCutlistStorage.Published), direct);
        Assert.Null(await Prepare(plan, null, BatchCutlistStorage.Published, _ => BatchCutlistChoice.Save, () => null));

        var copy = Path.Combine(_folder, "local-copy.cutlist");
        Assert.Equal(copy, (await Prepare(plan, null, BatchCutlistStorage.Published, _ => BatchCutlistChoice.Save,
            () => Write(copy, plan)))!.LocalPath);
        Assert.Equal(copy, (await Prepare(plan, null, BatchCutlistStorage.Published, UnexpectedPrompt, UnexpectedSave,
            importedPath: copy))!.LocalPath);
    }

    [Fact]
    public async Task MatchingCutlistBesideRecordingSuppressesTheOptionalPrompt()
    {
        var plan = Plan(2);
        var recording = Path.Combine(_folder, Source);
        var copy = Write(recording + ".cutlist", plan);
        var result = await BatchCutlistRequirement.PrepareAsync(recording, 123, plan,
            null, Path.Combine(_folder, "own"), null, BatchCutlistStorage.Published, UnexpectedPrompt, UnexpectedSave,
            () => true);
        Assert.Equal(copy, result!.LocalPath);
    }

    [Fact]
    public async Task DirectDecisionDoesNotEnqueueAStaleEditorStand()
    {
        var current = true;
        Assert.Null(await Prepare(Plan(2), null, BatchCutlistStorage.Modified, _ =>
        {
            current = false;
            return BatchCutlistChoice.Direct;
        }, UnexpectedSave, isCurrent: () => current));
    }

    [Fact]
    public async Task FailedOrUnverifiableSaveCannotSatisfyTheRequirement()
    {
        var plan = Plan(2);
        var path = Write(Path.Combine(_folder, "wrong-source.cutlist"), plan, "other.mp4");
        Assert.False(BatchCutlistRequirement.Matches(path, Source, 123, plan));
        var otherSize = Write(Path.Combine(_folder, "wrong-size.cutlist"), plan, sourceSize: 321);
        Assert.False(BatchCutlistRequirement.Matches(otherSize, Source, 123, plan));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Prepare(plan, path, BatchCutlistStorage.Modified,
            _ => BatchCutlistChoice.Save, () => throw new UnauthorizedAccessException()));
        await Assert.ThrowsAsync<IOException>(() => Prepare(plan, path, BatchCutlistStorage.Published,
            _ => BatchCutlistChoice.Save, () => Path.Combine(_folder, "not-written.cutlist")));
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

    private Task<BatchCutlistSelection?> Prepare(CutPlan plan, string? currentPath, BatchCutlistStorage mode,
        Func<BatchCutlistStorage, BatchCutlistChoice> choose, Func<string?> save,
        string? importedPath = null, Func<bool>? isCurrent = null) =>
        BatchCutlistRequirement.PrepareAsync(Source, 123, plan, currentPath, _folder, importedPath, mode, choose, save,
            isCurrent ?? (() => true));

    private static BatchCutlistChoice UnexpectedPrompt(BatchCutlistStorage _) => throw new InvalidOperationException();
    private static string UnexpectedSave() => throw new InvalidOperationException();

    private static string Write(string path, CutPlan plan, string source = Source, long sourceSize = 123)
    {
        var cuts = CutlistKeepSegmentBuilder.Build(plan);
        var general = new CutlistGeneralMetadata { ApplyToFile = source, OriginalFileSizeBytes = sourceSize, NoOfCuts = cuts.Count };
        CutlistFileWriter.WriteSafely(path, new CutlistDocument(general, cuts, new CutlistInfoMetadata()));
        return path;
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);
}
