using System.IO;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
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
    [InlineData(CutEditingMode.Remove, (int)BatchPublishedStoragePreference.Ask)]
    [InlineData(CutEditingMode.Remove, (int)BatchPublishedStoragePreference.SaveLocally)]
    [InlineData(CutEditingMode.Remove, (int)BatchPublishedStoragePreference.EnqueueDirectly)]
    [InlineData(CutEditingMode.Keep, (int)BatchPublishedStoragePreference.Ask)]
    [InlineData(CutEditingMode.Keep, (int)BatchPublishedStoragePreference.SaveLocally)]
    [InlineData(CutEditingMode.Keep, (int)BatchPublishedStoragePreference.EnqueueDirectly)]
    public async Task FirstEnqueueRequiresSavingCurrentRangesAndReusesTheSavedCutlist(CutEditingMode mode, int preference)
    {
        var editor = new CutPlanViewModel();
        editor.Initialize(TimeSpan.FromSeconds(10), mode);
        editor.SetStart(TimeSpan.FromMilliseconds(43));
        editor.SetEnd(TimeSpan.FromTicks(40_000_003));
        var plan = CutlistSaveGuard.CreateSnapshot(editor);
        var canonical = Path.Combine(_folder, CutlistFileName.FromOriginal(Source));
        var publishedDefault = (BatchPublishedStoragePreference)preference;
        Assert.Null(await Prepare(plan, null, BatchCutlistStorage.Required, UnexpectedPrompt, () => null,
            publishedDefault: publishedDefault));
        Assert.False(File.Exists(canonical));
        var saved = await Prepare(plan, null, BatchCutlistStorage.Required, UnexpectedPrompt, () => Write(canonical, plan),
            publishedDefault: publishedDefault);

        Assert.Equal(canonical, saved!.LocalPath);
        Assert.Equal(CutlistKeepSegmentBuilder.Build(plan).Select(segment => (segment.Start, segment.Duration)),
            CutlistFileReader.Read(canonical).Cuts.Select(segment => (segment.Start, segment.Duration)));
        Assert.Equal(canonical, (await Prepare(plan, null, BatchCutlistStorage.Required, UnexpectedPrompt, UnexpectedSave,
            publishedDefault: publishedDefault))!.LocalPath);
    }

    [Theory]
    [InlineData((int)BatchPublishedStoragePreference.Ask)]
    [InlineData((int)BatchPublishedStoragePreference.SaveLocally)]
    [InlineData((int)BatchPublishedStoragePreference.EnqueueDirectly)]
    public async Task ModifiedCutlistAllowsExplicitDirectEnqueueButNeverFallsBackAfterCancel(int preference)
    {
        var plan = Plan(2);
        var foreign = Write(Path.Combine(_folder, "foreign.cutlist"), plan);
        var original = File.ReadAllBytes(foreign);
        var edited = Plan(3);
        var calls = 0;

        var publishedDefault = (BatchPublishedStoragePreference)preference;
        Assert.Equal(foreign, (await Prepare(plan, foreign, BatchCutlistStorage.Modified, UnexpectedPrompt, UnexpectedSave,
            publishedDefault: publishedDefault))!.LocalPath);
        var direct = await Prepare(edited, foreign, BatchCutlistStorage.Modified, mode =>
        {
            Assert.Equal(BatchCutlistStorage.Modified, mode);
            return BatchCutlistChoice.Direct;
        }, UnexpectedSave, publishedDefault: publishedDefault);
        Assert.Equal(new BatchCutlistSelection(null, BatchCutlistStorage.Modified), direct);
        Assert.Null(await Prepare(edited, foreign, BatchCutlistStorage.Modified, _ => BatchCutlistChoice.Cancel, UnexpectedSave,
            publishedDefault: publishedDefault));
        Assert.Null(await Prepare(edited, foreign, BatchCutlistStorage.Modified, _ => BatchCutlistChoice.Save,
            () => { calls++; return null; }, publishedDefault: publishedDefault));
        Assert.Equal(1, calls);
        Assert.Equal(original, File.ReadAllBytes(foreign));

        var separate = Path.Combine(_folder, "edited.cutlist");
        Assert.Equal(separate, (await Prepare(edited, foreign, BatchCutlistStorage.Modified, _ => BatchCutlistChoice.Save,
            () => Write(separate, edited), publishedDefault: publishedDefault))!.LocalPath);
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

    [Theory]
    [InlineData((int)BatchPublishedStoragePreference.Ask, 1, 0)]
    [InlineData((int)BatchPublishedStoragePreference.SaveLocally, 0, 1)]
    [InlineData((int)BatchPublishedStoragePreference.EnqueueDirectly, 0, 0)]
    [InlineData(99, 1, 0)]
    public async Task PublishedWithoutLocalCopyObeysPreferenceAndInvalidPreferenceAsks(int preference, int expectedPrompts, int expectedSaves)
    {
        var plan = Plan(2);
        var path = Path.Combine(_folder, "copy.cutlist");
        var prompts = 0;
        var saves = 0;
        var selection = await Prepare(plan, null, BatchCutlistStorage.Published, mode =>
        {
            Assert.Equal(BatchCutlistStorage.Published, mode);
            prompts++;
            return BatchCutlistChoice.Direct;
        }, () => { saves++; return Write(path, plan); }, publishedDefault: (BatchPublishedStoragePreference)preference);

        Assert.Equal(expectedPrompts, prompts);
        Assert.Equal(expectedSaves, saves);
        Assert.Equal(expectedSaves == 1
            ? new BatchCutlistSelection(path)
            : new BatchCutlistSelection(null, BatchCutlistStorage.Published), selection);
        Assert.Equal(expectedSaves == 1, File.Exists(path));
    }

    [Theory]
    [InlineData((int)BatchPublishedStoragePreference.Ask)]
    [InlineData((int)BatchPublishedStoragePreference.SaveLocally)]
    [InlineData((int)BatchPublishedStoragePreference.EnqueueDirectly)]
    public async Task MatchingLocalCopyAlwaysWinsRegardlessOfStorageModeOrPreference(int preference)
    {
        var plan = Plan(2);
        var publishedDefault = (BatchPublishedStoragePreference)preference;
        var path = Write(Path.Combine(_folder, "matching.cutlist"), plan);
        var bytes = File.ReadAllBytes(path);
        foreach (var mode in Enum.GetValues<BatchCutlistStorage>())
        {
            Assert.Equal(new BatchCutlistSelection(path),
                await Prepare(plan, path, mode, UnexpectedPrompt, UnexpectedSave, publishedDefault: publishedDefault));
            Assert.Equal(new BatchCutlistSelection(path),
                await Prepare(plan, null, mode, UnexpectedPrompt, UnexpectedSave, importedPath: path, publishedDefault: publishedDefault));
        }
        var canonical = Write(Path.Combine(_folder, CutlistFileName.FromOriginal(Source)), plan);
        foreach (var mode in Enum.GetValues<BatchCutlistStorage>())
            Assert.Equal(new BatchCutlistSelection(canonical),
                await Prepare(plan, null, mode, UnexpectedPrompt, UnexpectedSave, publishedDefault: publishedDefault));
        Assert.Equal(bytes, File.ReadAllBytes(path));
    }

    [Fact]
    public async Task PublishedAutomaticSaveCannotEnqueueAfterCancellationFailureWrongRangesOrStaleContext()
    {
        var plan = Plan(2);
        var preference = BatchPublishedStoragePreference.SaveLocally;
        Assert.Null(await Prepare(plan, null, BatchCutlistStorage.Published, UnexpectedPrompt, () => null,
            publishedDefault: preference));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() => Prepare(plan, null, BatchCutlistStorage.Published,
            UnexpectedPrompt, () => throw new UnauthorizedAccessException(), publishedDefault: preference));
        await Assert.ThrowsAsync<IOException>(() => Prepare(plan, null, BatchCutlistStorage.Published, UnexpectedPrompt,
            () => Write(Path.Combine(_folder, "wrong-ranges.cutlist"), Plan(3)), publishedDefault: preference));

        var current = true;
        Assert.Null(await Prepare(plan, null, BatchCutlistStorage.Published, UnexpectedPrompt, () =>
        {
            current = false;
            return Write(Path.Combine(_folder, "saved-but-stale.cutlist"), plan);
        }, isCurrent: () => current, publishedDefault: preference));
    }

    [Theory]
    [InlineData((int)BatchPublishedStoragePreference.Ask)]
    [InlineData((int)BatchPublishedStoragePreference.SaveLocally)]
    [InlineData((int)BatchPublishedStoragePreference.EnqueueDirectly)]
    public async Task NoPreferenceBypassesTheCurrentEditorCheck(int preference)
    {
        var publishedDefault = (BatchPublishedStoragePreference)preference;
        Assert.Null(await Prepare(Plan(2), null, BatchCutlistStorage.Published, UnexpectedPrompt, UnexpectedSave,
            isCurrent: () => false, publishedDefault: publishedDefault));

        var checks = 0;
        Assert.Null(await Prepare(Plan(2), null, BatchCutlistStorage.Published, _ => BatchCutlistChoice.Direct, UnexpectedSave,
            isCurrent: () => ++checks == 1, publishedDefault: publishedDefault));
    }

    [Theory]
    [InlineData(false, false, (int)BatchCutlistStorage.Required)]
    [InlineData(true, false, (int)BatchCutlistStorage.Published)]
    [InlineData(false, true, (int)BatchCutlistStorage.Modified)]
    [InlineData(true, true, (int)BatchCutlistStorage.Modified)]
    public void UnsavedChangeTakesPrecedenceOverPublishedEvidence(bool published, bool changed, int expected) =>
        Assert.Equal((BatchCutlistStorage)expected, BatchCutlistRequirement.DetermineStorage(published, changed));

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
        string? importedPath = null, Func<bool>? isCurrent = null,
        BatchPublishedStoragePreference publishedDefault = BatchPublishedStoragePreference.Ask) =>
        BatchCutlistRequirement.PrepareAsync(Source, 123, plan, currentPath, _folder, importedPath, mode, choose, save,
            isCurrent ?? (() => true), publishedDefault);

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
