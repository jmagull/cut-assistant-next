using System.IO;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Metadata;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Tests.Services.Cutting;

public sealed class AutoBatchPreparationTests : IDisposable
{
    private readonly string _root = Directory.CreateTempSubdirectory("can-auto-preparation-").FullName;
    private const string Stem = "The_Christmas_Chalet_26.12.27_20-15_srtl_95_TVOON_EN";
    private const string SourceName = Stem + "_user1230331.HQk.mp4";
    private static MediaAnalysisResult Media(int fps = 25) => new("mp4", null, 123, TimeSpan.FromSeconds(10),
        [new(0, "h264", null, null, null, null, null, fps, null)], []);
    private static CutPlan Plan()
    {
        var plan = new CutPlan(TimeSpan.FromSeconds(10));
        plan.Add(new(TimeSpan.FromSeconds(2), TimeSpan.FromSeconds(4)));
        return plan;
    }
    private static CutlistDocument Document(string source = SourceName, double fps = 25, long size = 123)
    {
        var cuts = CutlistKeepSegmentBuilder.Build(Plan());
        return new(new CutlistGeneralMetadata { ApplyToFile = source, OriginalFileSizeBytes = size,
            FramesPerSecond = fps, NoOfCuts = cuts.Count }, cuts, new CutlistInfoMetadata { Author = "Ralf" });
    }

    [Fact]
    public void MotorChoiceIsPersistentWithSafeDefaultForMissingOrInvalidSettings()
    {
        var path = Path.Combine(_root, "auto.json");
        var store = new AutoBatchSettingsStore(path);
        Assert.Equal(CutEngineKind.OtrCanLight, store.Load());
        foreach (var engine in Enum.GetValues<CutEngineKind>())
        {
            store.Save(engine);
            Assert.Equal(engine, new AutoBatchSettingsStore(path).Load());
        }
        foreach (var value in new[] { "{}", "0", "\"Unknown\"", "\"0\"", "invalid" })
        {
            File.WriteAllText(path, value);
            Assert.Equal(CutEngineKind.OtrCanLight, new AutoBatchSettingsStore(path).Load());
        }
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(true, true)]
    public void BothLoadChoicesAreIndependentAndBothAreRequiredForAnAlternativeRate(bool size, bool convert)
    {
        var settings = new CutlistSettings
        {
            FileSizeLoad = size ? CutlistFileSizeLoadPreference.LoadDirectly : CutlistFileSizeLoadPreference.Ask,
            FrameRateLoad = convert ? CutlistFrameRateLoadPreference.ConvertAndLoad : CutlistFrameRateLoadPreference.Ask
        };
        var alternate = Document(Stem + "_user45.HD.mp4", 50, 900);
        if (!size || !convert)
            Assert.Throws<AutoBatchDecisionRequiredException>(() => AutoBatchPreparation.CheckCompatibility(SourceName, Media(), alternate, settings));
        else
            Assert.Equal(3, AutoBatchPreparation.CheckCompatibility(SourceName, Media(), alternate, settings).Count);
        Assert.Empty(AutoBatchPreparation.CheckCompatibility(SourceName, Media(), Document(), settings));
    }

    [Fact]
    public void IncompatibleRecordingOrUnsupportedFrameRateCannotBeAuthorizedByAutomation()
    {
        var settings = new CutlistSettings
        {
            FileSizeLoad = CutlistFileSizeLoadPreference.LoadDirectly,
            FrameRateLoad = CutlistFrameRateLoadPreference.ConvertAndLoad
        };
        Assert.Throws<InvalidDataException>(() => AutoBatchPreparation.CheckCompatibility(SourceName, Media(),
            Document("other.mp4"), settings));
        Assert.Throws<InvalidDataException>(() => AutoBatchPreparation.CheckCompatibility(SourceName, Media(),
            Document(Stem + "_user45.HD.mp4", 30), settings));
        Assert.Throws<InvalidDataException>(() => AutoBatchPreparation.CheckCompatibility(SourceName, Media(),
            Document(SourceName, 50), settings));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(1)]
    [InlineData(2)]
    public async Task MatchingLocalCopyTakesPriorityAndIsNotRewritten(int preference)
    {
        var path = Path.Combine(_root, SourceName + ".cutlist");
        var document = Document();
        CutlistFileWriter.WriteSafely(path, document);
        var bytes = File.ReadAllBytes(path);
        var settings = new CutlistSettings { PublishedBatchStorage = (BatchPublishedStoragePreference)preference };
        var source = Path.Combine(_root, SourceName);
        var result = await AutoBatchPreparation.ResolveStorageAsync(source, Media(), Plan(), new(document, path),
            false, settings, new() { OwnCutlistsDirectory = _root }, new(Path.Combine(_root, "history")), default);
        Assert.Equal(path, result.LocalPath);
        Assert.Equal(bytes, File.ReadAllBytes(path));
    }

    [Fact]
    public async Task ServerOnlyStorageRequiresExplicitDefaultAndNeverClaimsAuthorship()
    {
        var source = Path.Combine(_root, SourceName);
        var staging = Path.Combine(_root, "server-payload");
        var document = Document();
        CutlistFileWriter.WriteSafely(staging, document);
        var bytes = File.ReadAllBytes(staging);
        var imported = new CutlistImportDocument(document, null, ServerBytes: bytes);
        var history = new CutlistUploadHistory(Path.Combine(_root, "history"));
        var folders = new VideoFolderSettings { OwnCutlistsDirectory = _root };
        Task<BatchCutlistSelection> Resolve(BatchPublishedStoragePreference preference) =>
            AutoBatchPreparation.ResolveStorageAsync(source, Media(), Plan(), imported, true,
                new() { PublishedBatchStorage = preference }, folders, history, default);
        await Assert.ThrowsAsync<AutoBatchDecisionRequiredException>(() => Resolve(BatchPublishedStoragePreference.Ask));
        Assert.Equal(new BatchCutlistSelection(null, BatchCutlistStorage.Published), await Resolve(BatchPublishedStoragePreference.EnqueueDirectly));
        Assert.False(File.Exists(source + ".cutlist"));
        var saved = await Resolve(BatchPublishedStoragePreference.SaveLocally);
        Assert.Equal(source + ".cutlist", saved.LocalPath);
        Assert.Equal(bytes, File.ReadAllBytes(saved.LocalPath!));
        Assert.False(history.IsOwn(document));
        Assert.Equal(CutlistRangeSnapshot.FromPlan(Plan()).Key, history.ReadForeignOrigin(document));
    }

    [Fact]
    public async Task ExistingForeignTargetOrAlternativeTemplateIsNeverOverwritten()
    {
        var source = Path.Combine(_root, SourceName);
        var staging = Path.Combine(_root, "server-payload");
        var document = Document();
        CutlistFileWriter.WriteSafely(staging, document);
        var bytes = File.ReadAllBytes(staging);
        var target = source + ".cutlist";
        File.WriteAllText(target, "foreign existing data");
        var settings = new CutlistSettings { PublishedBatchStorage = BatchPublishedStoragePreference.SaveLocally };
        var folders = new VideoFolderSettings { OwnCutlistsDirectory = _root };
        var history = new CutlistUploadHistory(Path.Combine(_root, "history"));
        await Assert.ThrowsAsync<AutoBatchDecisionRequiredException>(() => AutoBatchPreparation.ResolveStorageAsync(
            source, Media(), Plan(), new(document, null, ServerBytes: bytes), true, settings, folders, history, default));
        Assert.Equal("foreign existing data", File.ReadAllText(target));
        await Assert.ThrowsAsync<AutoBatchDecisionRequiredException>(() => AutoBatchPreparation.ResolveStorageAsync(
            source, Media(), Plan(), new(Document(Stem + "_user45.HD.mp4"), null, ServerBytes: bytes),
            true, settings, folders, history, default));
        Assert.Equal("foreign existing data", File.ReadAllText(target));
    }

    [Fact]
    public async Task PreparationNoticeCanNeverExecuteEvenIfAccidentallyPassedToQueue()
    {
        var source = Path.Combine(_root, SourceName);
        File.WriteAllText(source, "source");
        var notice = BatchCutJob.PreparationNotice(source, CutEngineKind.OtrCanLight);
        var queue = new SerialBatchCutQueue((_, _) => throw new Exception("Engine must not be constructed"));
        var outcome = Assert.Single(await queue.RunAsync([notice]));
        Assert.Equal(BatchCutStatus.Failed, outcome.Status);
        Assert.Contains("keinen ausführbaren Schnittplan", outcome.Error!.Message);
        Assert.False(File.Exists(notice.Request.OutputFilePath));
        Assert.Equal("source", File.ReadAllText(source));
    }

    [Fact]
    public async Task MultiFileSelectionPreparesEachPathOnceAndContinuesAfterErrorsAndDecisions()
    {
        var actual = new List<string>();
        var notices = new List<(string, BatchCutStatus)>();
        await AutoBatchPreparation.ProcessSelectionAsync(["first.mp4", "FIRST.mp4", "bad.mp4", "ask.mp4", "last.mp4"],
            (path, _) =>
            {
                actual.Add(path);
                if (path == "bad.mp4") throw new IOException("broken");
                if (path == "ask.mp4") throw new AutoBatchDecisionRequiredException("ask");
                return Task.CompletedTask;
            }, (path, status, _) => notices.Add((path, status)), default);
        Assert.Equal(new[] { "first.mp4", "bad.mp4", "ask.mp4", "last.mp4" }, actual);
        Assert.Equal(new[] { ("bad.mp4", BatchCutStatus.Failed), ("ask.mp4", BatchCutStatus.DecisionRequired) }, notices);
    }

    [Fact]
    public async Task CancelledMultiFileSelectionDoesNotPrepareAnotherFilm()
    {
        using var cancellation = new CancellationTokenSource();
        var prepared = 0;
        await AutoBatchPreparation.ProcessSelectionAsync(["first.mp4", "second.mp4"], (_, token) =>
        {
            prepared++;
            cancellation.Cancel();
            token.ThrowIfCancellationRequested();
            return Task.CompletedTask;
        }, (_, _, _) => throw new Exception("Abbruch ist kein technischer Fehler."), cancellation.Token);
        Assert.Equal(1, prepared);
    }

    [Theory]
    [InlineData(Stem + "_user1.HQk.mp4", "mp4", true)]
    [InlineData(Stem + "_user123456789.HD.mp4", "mp4", true)]
    [InlineData(Stem + "_user13.HQ.mp4", "mp4", true)]
    [InlineData("Gletschergrab.HD.AVI", "avi", true)]
    [InlineData("film.mp4", "avi", true)]
    [InlineData(Stem + ".HQ.mp4", "mp4", false)]
    [InlineData("Film_user123.mp4", "mp4", false)]
    [InlineData("film.mp4", "mov,mp4", false)]
    public void OnlyRecognizedIndividualizedOrAviSourcesAreExcluded(string path, string format, bool excluded)
    {
        Assert.Equal(excluded, AutoBatchPreparation.ExclusionReason(path, Media() with { FormatName = format }) is not null);
        if (path.EndsWith(".AVI", StringComparison.OrdinalIgnoreCase) || path.Contains("_TVOON_EN_user"))
            Assert.NotNull(AutoBatchPreparation.ExclusionReason(path)); // no probe or server lookup needed
    }

    [Fact]
    public void AviCutlistRemainsAnAllowedTemplateForAClassicalMp4Source()
    {
        const string classic = "Film_26.12.27_20-15_srtl_95_TVOON_DE";
        var source = classic + ".HQ.mp4";
        Assert.Null(AutoBatchPreparation.ExclusionReason(source, Media()));
        var notes = AutoBatchPreparation.CheckCompatibility(source, Media(), Document(classic + ".HQ.avi"),
            new() { FileSizeLoad = CutlistFileSizeLoadPreference.LoadDirectly });
        Assert.NotEmpty(notes);
    }

    public void Dispose() => Directory.Delete(_root, recursive: true);
}