using CutAssistantNext.App.Services;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Metadata;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Tests.Services;

public sealed class CutlistWorkStateTests
{
    [Theory]
    [InlineData(CutEditingMode.Remove)]
    [InlineData(CutEditingMode.Keep)]
    public void OwnLocalCutlistWithoutHistoryCanBeOverwrittenAfterSnappingToKeyframe(CutEditingMode mode)
    {
        const string recording = "Folge_26.12.17_20-15_sat1_55_TVOON_DE.HQ.mp4";
        const string author = "Eigener Autor";
        using var directory = new TemporaryHistory();
        var path = Path.Combine(directory.Path, CutlistFileName.FromOriginal(recording));
        var original = Plan(20_400_000);
        var cuts = CutlistKeepSegmentBuilder.Build(original);
        var stored = new CutlistDocument(new CutlistGeneralMetadata
        {
            ApplyToFile = recording, FramesPerSecond = 25, OriginalFileSizeBytes = 123, NoOfCuts = cuts.Count
        }, cuts, new CutlistInfoMetadata { Author = author });
        CutlistFileWriter.WriteSafely(path, stored, overwriteExisting: false);

        var loaded = CutlistFileReader.Read(path);
        var history = new CutlistUploadHistory(Path.Combine(directory.Path, "history"));
        var localHistory = (Own: history.IsOwn(loaded), ForeignOrigin: history.ReadForeignOrigin(loaded));
        Assert.False(localHistory.Own);
        var match = CutlistRecordingIdentity.Compare(recording, loaded.General.ApplyToFile);
        Assert.Equal(CutlistRecordingMatch.Exact, match);
        var canOverwrite = LocalCutlistImport.CanOverwriteSource(path, match, false, localHistory, loaded.Info.Author,
            author, directory.Path);
        var state = new CutlistWorkState();
        state.Import(original, false, localHistory.Own, localHistory.ForeignOrigin, path, !canOverwrite, loaded);
        Assert.False(state.CanClaimOwn(original));
        Assert.Null(history.CaptureOwn(path, loaded));

        var editor = new CutPlanViewModel();
        editor.Initialize(original.MediaDuration, mode);
        editor.LoadCutPlan(original);
        var firstSegment = editor.MarkedSegments[0];
        var edge = mode == CutEditingMode.Remove ? CutEdgeSide.Start : CutEdgeSide.End;
        editor.SelectEdge(firstSegment, edge);
        editor.ApplyFrameEdge(firstSegment, edge, TimeSpan.FromSeconds(2));
        var edited = editor.CreateCutPlanSnapshot();
        Assert.True(state.IsEditedExisting(CutlistRangeSnapshot.FromPlan(edited)));
        Assert.True(state.CanClaimOwn(edited));
        var target = CutlistOutputTargetResolver.Resolve(directory.Path, recording);
        Assert.True(target.Exists);
        Assert.Equal(path, target.FilePath);
        Assert.Null(state.ProtectedLocalPath);

        var editedCuts = CutlistKeepSegmentBuilder.Build(edited);
        CutlistFileWriter.WriteSafely(target.FilePath, new(loaded.General, editedCuts, loaded.Info), overwriteExisting: true);
        var savedCuts = CutlistFileReader.Read(path).Cuts;
        Assert.Equal(TimeSpan.FromSeconds(2), savedCuts[0].End);
        Assert.Equal(editedCuts.Select(cut => (cut.Start, cut.End)), savedCuts.Select(cut => (cut.Start, cut.End)));
    }

    [Theory]
    [InlineData(true, false, false, "Anderer Autor", null, true)]
    [InlineData(true, true, true, "Eigener Autor", "Eigener Autor", true)]
    [InlineData(false, false, true, " eigener Autor ", "Eigener Autor", true)]
    [InlineData(false, true, true, "Eigener Autor", "Eigener Autor", false)]
    [InlineData(false, false, false, "Eigener Autor", "Eigener Autor", false)]
    [InlineData(false, false, true, "Anderer Autor", "Eigener Autor", false)]
    [InlineData(false, false, true, null, "Eigener Autor", false)]
    [InlineData(false, false, true, "Eigener Autor", " ", false)]
    public void ExactLocalRecordingUsesOwnHistoryOrMatchingAuthorInOwnDirectory(
        bool ownMarker, bool foreignOrigin, bool ownFolder, string? author, string? defaultAuthor, bool expected)
    {
        using var directory = new TemporaryHistory();
        var configured = Directory.CreateDirectory(Path.Combine(directory.Path, "Eigene")).FullName;
        var other = Directory.CreateDirectory(Path.Combine(directory.Path, "Eigene-alt")).FullName;
        var path = Path.Combine(ownFolder ? configured : other, "Folge.mp4.cutlist");
        var history = (ownMarker, foreignOrigin ? "fremde Herkunft" : null);

        Assert.Equal(expected, LocalCutlistImport.CanOverwriteSource(path, CutlistRecordingMatch.Exact, false,
            history, author, defaultAuthor, configured + Path.DirectorySeparatorChar));
    }

    [Theory]
    [InlineData(".HQ.mp4", ".HD.mp4", 25, 25)]
    [InlineData(".HQ.avi", ".HQ.mp4", 25, 25)]
    [InlineData(".HQ.mp4", ".HD.mp4", 25, 50)]
    [InlineData(".HD.mp4", ".HQ.mp4", 50, 25)]
    public void AlternativeSourcesStayProtectedEvenWithOwnHistory(string sourceSuffix, string targetSuffix,
        int sourceFps, int targetFps)
    {
        const string stem = "Folge_26.12.17_20-15_sat1_55_TVOON_DE";
        using var directory = new TemporaryHistory();
        var path = Path.Combine(directory.Path, stem + sourceSuffix + ".cutlist");
        var match = CutlistRecordingIdentity.Compare(stem + targetSuffix, stem + sourceSuffix);
        var frameRateConverted = CutlistFrameRateConversion.IsMismatch(sourceFps, targetFps);
        Assert.True(CutlistRecordingIdentity.IsAlternative(match));
        Assert.False(LocalCutlistImport.CanOverwriteSource(path, match, frameRateConverted, (true, null), "Autor",
            "Autor", directory.Path));
    }

    [Fact]
    public void UncertainAssignmentOrSizeWarningKeepsKnownOwnSourceProtected()
    {
        using var directory = new TemporaryHistory();
        var path = Path.Combine(directory.Path, "Folge.mp4.cutlist");
        foreach (var (match, sizeWarning) in new[]
        {
            (CutlistRecordingMatch.Unclear, false),
            (CutlistRecordingMatch.Different, false),
            (CutlistRecordingMatch.Exact, true)
        })
        {
            Assert.False(LocalCutlistImport.CanOverwriteSource(path, match, sizeWarning,
                (true, null), "Autor", "Autor", directory.Path));
        }
    }

    [Theory]
    [InlineData(CutEditingMode.Remove)]
    [InlineData(CutEditingMode.Keep)]
    public void ConfirmedImportSurvivesEditsAndRestoration(CutEditingMode mode)
    {
        var editor = new CutPlanViewModel();
        editor.Initialize(TimeSpan.FromSeconds(10), mode);
        var original = Plan(20_000_000);
        var changed = Plan(20_000_001);
        var state = new CutlistWorkState();

        state.Start(editor.CreateCutPlanSnapshot());
        Assert.False(state.NeedsProtection(editor));
        Assert.False(state.IsEditedExisting(CutlistRangeSnapshot.FromPlan(changed)));
        editor.SetStart(TimeSpan.FromSeconds(1));
        Assert.True(state.NeedsProtection(editor));

        state.Import(original, true, false, null, null, protectLocalSource: false);
        editor.LoadCutPlan(original);
        Assert.False(state.NeedsProtection(editor));
        Assert.True(state.CanUseServerSnapshot(editor.CreateCutPlanSnapshot()));
        Assert.False(state.CanClaimOwn(original));
        Assert.False(state.IsEditedExisting(CutlistRangeSnapshot.FromPlan(original)));

        editor.LoadCutPlan(changed);
        Assert.True(state.NeedsProtection(editor));
        Assert.False(state.CanUseServerSnapshot(changed));
        Assert.True(state.CanClaimOwn(changed));
        Assert.True(state.IsEditedExisting(CutlistRangeSnapshot.FromPlan(changed)));

        state.Saved(changed);
        Assert.False(state.NeedsProtection(editor));
        Assert.False(state.IsEditedExisting(CutlistRangeSnapshot.FromPlan(changed)));
        editor.LoadCutPlan(original);
        Assert.False(state.NeedsProtection(editor));
        Assert.True(state.CanUseServerSnapshot(original));
        Assert.False(state.CanClaimOwn(original));
        Assert.False(state.IsEditedExisting(CutlistRangeSnapshot.FromPlan(original)));
    }

    [Theory]
    [InlineData(CutEditingMode.Remove)]
    [InlineData(CutEditingMode.Keep)]
    public void ManualUploadDetectsDifferentOrUnfinishedEditorRanges(CutEditingMode mode)
    {
        var editor = new CutPlanViewModel();
        editor.Initialize(TimeSpan.FromSeconds(10), mode);
        var original = Plan(20_000_000);
        var document = Document(CutlistKeepSegmentBuilder.Build(original), "gespeichert");
        editor.LoadCutPlan(original);
        Assert.True(CutlistRangeSnapshot.MatchesEditor(document, editor));
        editor.SetStart(TimeSpan.FromSeconds(9));
        Assert.False(CutlistRangeSnapshot.MatchesEditor(document, editor));
        editor.LoadCutPlan(Plan(20_000_001));
        Assert.False(CutlistRangeSnapshot.MatchesEditor(document, editor));
        editor.LoadCutPlan(original);
        Assert.True(CutlistRangeSnapshot.MatchesEditor(document, editor));
    }

    [Fact]
    public void PublishedRangesRequireExactLegacyEvidenceOrMatchingAccountRecordingAndRanges()
    {
        var plan = Plan(20_000_000);
        var document = Document(CutlistKeepSegmentBuilder.Build(plan), "alt");
        var metadataChanged = Document(document.Cuts, "neu");
        var range = CutlistRangeSnapshot.FromPlan(plan).Key;
        var otherRange = CutlistRangeSnapshot.FromPlan(Plan(20_000_001)).Key;
        var scope = CutlistUploadHistory.ServerScope("https://example.invalid/account/");
        using var directory = new TemporaryHistory();
        var history = new CutlistUploadHistory(directory.Path);

        history.RememberUploaded(CutlistUploadHistory.Fingerprint(document));
        Assert.True(history.HasPublishedRanges("film.mp4", 123, range, null, document));
        Assert.False(history.HasPublishedRanges("film.mp4", 123, range, null, metadataChanged));
        Assert.False(history.HasPublishedRanges("film.mp4", 123, range, null));
        Assert.False(history.HasPublishedRanges("film.mp4", 123, otherRange, scope, document));
        Assert.False(history.HasPublishedRanges("film.mp4", 456, range, scope, document));

        history.RememberUploaded(CutlistUploadHistory.PublishedStand(document, scope));
        var reopened = new CutlistUploadHistory(directory.Path);
        Assert.True(reopened.HasPublishedRanges("film.mp4", 123, range, scope));
        Assert.False(reopened.HasPublishedRanges("movie.mp4", 123, range, scope));
        Assert.False(reopened.HasPublishedRanges("film.mp4", 456, range, scope));
        Assert.False(reopened.HasPublishedRanges("film.mp4", 123, otherRange, scope));
        Assert.False(reopened.HasPublishedRanges("film.mp4", 123, range,
            CutlistUploadHistory.ServerScope("https://example.invalid/another-account/")));
    }

    [Fact]
    public void TouchingIntervalsAndMetadataKeepPublishedIdentityButAccountAndTicksMatter()
    {
        var original = Plan(20_000_000);
        var cuts = CutlistKeepSegmentBuilder.Build(original);
        var split = new[] { new CutlistKeepSegment(TimeSpan.Zero, TimeSpan.FromSeconds(1)),
            new CutlistKeepSegment(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1)), cuts[1] };
        var a = Document(cuts, "alt");
        var b = Document(split, "neu");
        var c = Document(CutlistKeepSegmentBuilder.Build(Plan(20_000_001)), "neu");
        var scope = CutlistUploadHistory.ServerScope("https://example.invalid/account/");

        Assert.NotEqual(CutlistUploadHistory.Fingerprint(a), CutlistUploadHistory.Fingerprint(b));
        Assert.Equal(CutlistUploadHistory.PublishedStand(a, scope), CutlistUploadHistory.PublishedStand(b, scope));
        Assert.NotEqual(CutlistUploadHistory.PublishedStand(a, scope), CutlistUploadHistory.PublishedStand(c, scope));
        Assert.NotEqual(CutlistUploadHistory.PublishedStand(a, scope), CutlistUploadHistory.PublishedStand(a,
            CutlistUploadHistory.ServerScope("https://example.invalid/another-account/")));

        using var directory = new TemporaryHistory();
        var originalKey = CutlistRangeSnapshot.FromPlan(original).Key;
        var history = new CutlistUploadHistory(directory.Path);
        history.RememberForeignOrigin(b, originalKey);
        history.RememberUploaded(CutlistUploadHistory.PublishedStand(a, scope));
        var reopened = new CutlistUploadHistory(directory.Path);
        Assert.Equal(originalKey, reopened.ReadForeignOrigin(b));
        Assert.True(reopened.WasUploaded(CutlistUploadHistory.PublishedStand(b, scope)));
        Assert.Null(reopened.CaptureOwn("film.cutlist", b, scope));
        var localCopy = new CutlistWorkState();
        localCopy.Import(original, false, reopened.IsOwn(b), reopened.ReadForeignOrigin(b), "film.cutlist",
            protectLocalSource: true, document: b);
        Assert.False(localCopy.CanClaimOwn(original));
        Assert.False(localCopy.IsEditedExisting(CutlistRangeSnapshot.FromPlan(original)));
    }

    [Fact]
    public void ConfirmedVersionAllowsChangedOwnCutlistButNotRepeatedOrForeignVersions()
    {
        using var directory = new TemporaryHistory();
        var history = new CutlistUploadHistory(directory.Path);
        var scope = CutlistUploadHistory.ServerScope("https://example.invalid/account/");
        var a = Document(CutlistKeepSegmentBuilder.Build(Plan(20_000_000)), "alt");
        var metadata = Document(a.Cuts, "korrigierter Kommentar");
        var corrected = Document(CutlistKeepSegmentBuilder.Build(Plan(20_400_000)), "alt");
        history.RememberOwn(a);
        history.RememberOwn(metadata);
        history.RememberOwn(corrected);
        var first = Assert.IsType<BatchCutlistUpload>(history.CaptureOwn("film.cutlist", a, scope));
        Assert.False(first.IsRevision);
        history.RememberUploaded(first);
        history = new CutlistUploadHistory(directory.Path);
        Assert.True(history.HasPublishedRanges("film.mp4", 123, CutlistRangeSnapshot.Fingerprint(a.Cuts), scope));
        Assert.Null(history.CaptureOwn("umbenannt.cutlist", a, scope));
        Assert.True(history.WasUploaded(first));

        var second = Assert.IsType<BatchCutlistUpload>(history.CaptureOwn("film.cutlist", metadata, scope));
        var third = Assert.IsType<BatchCutlistUpload>(history.CaptureOwn("film.cutlist", corrected, scope));
        Assert.True(second.IsRevision);
        Assert.True(third.IsRevision);
        Assert.NotEqual(first.Fingerprint, second.Fingerprint);
        Assert.NotEqual(first.Fingerprint, third.Fingerprint);
        Assert.Equal(first.RangeFingerprint, second.RangeFingerprint);
        Assert.NotEqual(first.RangeFingerprint, third.RangeFingerprint);
        Assert.False(history.WasUploaded(second));
        history.RememberUploaded(second);
        Assert.Null(history.CaptureOwn("film.cutlist", metadata, scope));
        Assert.Null(history.CaptureOwn("film.cutlist", a, scope));
        Assert.NotNull(history.CaptureOwn("film.cutlist", corrected, scope));
        Assert.NotNull(history.CaptureOwn("film.cutlist", a, CutlistUploadHistory.ServerScope("https://example.invalid/other/")));

        var foreign = Document(a.Cuts, "fremd");
        Assert.Null(history.CaptureOwn("film.cutlist", foreign, scope));
        history.RememberOwn(foreign); // Even a conflicting ownership marker cannot override unchanged foreign origin.
        history.RememberForeignOrigin(foreign, CutlistRangeSnapshot.Fingerprint(foreign.Cuts));
        Assert.Null(history.CaptureOwn("film.cutlist", foreign, scope));
    }

    [Fact]
    public void LegacyRangeHistoryBlocksUnknownMetadataButAllowsExplicitOwnRevisionAndCutCorrection()
    {
        using var directory = new TemporaryHistory();
        var history = new CutlistUploadHistory(directory.Path);
        var scope = CutlistUploadHistory.ServerScope("https://example.invalid/account/");
        var original = Document(CutlistKeepSegmentBuilder.Build(Plan(20_000_000)), "alt");
        var metadataOnly = Document(original.Cuts, "neu");
        var corrected = Document(CutlistKeepSegmentBuilder.Build(Plan(20_400_000)), "neu");
        foreach (var document in new[] { original, metadataOnly, corrected }) history.RememberOwn(document);
        history.RememberUploaded(CutlistUploadHistory.PublishedStand(original, scope));
        Assert.Null(history.CaptureOwn("film.cutlist", original, scope));
        Assert.Null(history.CaptureOwn("film.cutlist", metadataOnly, scope));
        history.RegisterLegacyRevision(metadataOnly, scope, original);
        var metadataRevision = Assert.IsType<BatchCutlistUpload>(new CutlistUploadHistory(directory.Path)
            .CaptureOwn("film.cutlist", metadataOnly, scope));
        Assert.True(metadataRevision.IsLegacyRevision);
        Assert.True(metadataRevision.IsRevision);
        Assert.Null(history.CaptureOwn("film.cutlist", original, scope));
        history.RegisterLegacyRevision(original, scope, metadataOnly); // Reverting cannot publish the old baseline.
        Assert.Null(history.CaptureOwn("film.cutlist", original, scope));
        history.RememberUploaded(metadataRevision);
        Assert.Null(new CutlistUploadHistory(directory.Path).CaptureOwn("film.cutlist", metadataOnly, scope));
        var revision = Assert.IsType<BatchCutlistUpload>(history.CaptureOwn("film.cutlist", corrected, scope, original));
        Assert.True(revision.IsRevision);
        history.RememberPriorPublication(revision);
        Assert.False(history.WasUploaded(revision));
        Assert.True(Assert.IsType<BatchCutlistUpload>(new CutlistUploadHistory(directory.Path)
            .CaptureOwn("film.cutlist", corrected, scope)).IsRevision);
        history.RememberUploaded(revision);
        Assert.Null(new CutlistUploadHistory(directory.Path).CaptureOwn("film.cutlist", corrected, scope));
    }

    [Fact]
    public void EquivalentRangesTechnicalMetadataAndRenameDoNotCreateAnotherVersion()
    {
        var scope = CutlistUploadHistory.ServerScope("https://example.invalid/account/");
        var cuts = CutlistKeepSegmentBuilder.Build(Plan(20_000_000));
        var original = Document(cuts, "Kommentar");
        var partition = new[] { new CutlistKeepSegment(TimeSpan.Zero, TimeSpan.FromSeconds(1)),
            new CutlistKeepSegment(TimeSpan.FromSeconds(1), TimeSpan.FromSeconds(1)), cuts[1] };
        var equivalent = new CutlistDocument(new CutlistGeneralMetadata { ApplyToFile = "FILM.mp4", OriginalFileSizeBytes = 123,
            Application = "andere Version", Version = "2.0.0.99", IntendedCutApplication = "werkzeug", NoOfCuts = partition.Length },
            partition, new CutlistInfoMetadata { UserComment = " Kommentar ", Author = "anderer Name" });
        Assert.Equal(CutlistUploadHistory.PublishedVersion(original, scope), CutlistUploadHistory.PublishedVersion(equivalent, scope));
    }

    private static CutPlan Plan(long start)
    {
        var plan = new CutPlan(TimeSpan.FromSeconds(10));
        plan.Add(new(TimeSpan.FromTicks(start), TimeSpan.FromSeconds(4)));
        return plan;
    }

    private static CutlistDocument Document(IReadOnlyList<CutlistKeepSegment> cuts, string comment) =>
        new(new CutlistGeneralMetadata { ApplyToFile = "film.mp4", OriginalFileSizeBytes = 123, NoOfCuts = cuts.Count },
            cuts, new CutlistInfoMetadata { UserComment = comment });

    private sealed class TemporaryHistory : IDisposable
    {
        internal string Path { get; } = Directory.CreateTempSubdirectory("can-cutlist-history-").FullName;
        public void Dispose() => Directory.Delete(Path, recursive: true);
    }
}
