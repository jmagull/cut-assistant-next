using System.Text;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Naming;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Metadata;

namespace CutAssistantNext.App.Tests.Services;

public sealed class CutlistEditorialSessionTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "can-editorial-" + Guid.NewGuid().ToString("N"));
    private const string Source = "film.mp4";
    private const string Original = """
        [General]
        Application=CAN
        Version=2.0.0.79
        ApplyToFile=film.mp4
        OriginalFileSizeBytes=12345
        FramesPerSecond=25
        NoOfCuts=1
        ExtraGeneral=unverändert

        [Cut0]
        Start=0.0400000
        Duration=2.0000000
        StartFrame=1
        DurationFrames=50
        UnknownCut=unverändert

        [Info]
        Author=Jörg
        RatingByAuthor=3
        SuggestedMovieName=Alter Titel
        UserComment=Alter Kommentar
        EPGError=1
        ActualContent=Inhalt
        MissingBeginning=1
        MissingEnding=1
        MissingVideo=1
        MissingAudio=1
        OtherError=1
        OtherErrorDescription=Beschreibung
        AdditionalInfo=unverändert
        [Extra]
        A=B
        """;
    private readonly CutlistSettings _settings = new() { DefaultAuthor = "Jörg", QuickTexts = ["Baustein 1", "Baustein 2"] };
    private string Local => Path.Combine(_folder, "film.cutlist");
    private CutlistUploadHistory History => new(Path.Combine(_folder, "history"));

    public CutlistEditorialSessionTests() => Directory.CreateDirectory(_folder);

    private CutlistEditorialSession Open(bool own = true, string? protectedPath = null)
    {
        var document = CutlistFileReader.Read(Local);
        var history = History;
        if (own) history.RememberOwn(document);
        return CutlistEditorialSession.Open(Local, Source, 12345, CutlistRangeSnapshot.Fingerprint(document.Cuts),
            protectedPath, history, _settings, null);
    }

    [Fact]
    public void PrefillAllFieldsAndCancelDoNotWrite()
    {
        File.WriteAllText(Local, Original);
        var session = Open();
        var model = CutlistGenerationViewModel.ForEditing(_settings, new NamingSettings { DefaultNameTemplate = "%Name%" }, session.Document);
        Assert.Equal("Jörg", model.Author);
        Assert.Equal("Alter Titel", model.SuggestedMovieName);
        Assert.Equal(3, model.SelectedRating);
        Assert.Equal("Alter Kommentar", model.UserComment);
        Assert.Equal("Inhalt", model.ActualContent);
        Assert.Equal("Beschreibung", model.OtherErrorDescription);
        Assert.True(model.EpgError && model.MissingBeginning && model.MissingEnding && model.MissingVideo && model.MissingAudio && model.OtherError);
        Assert.Contains("Baustein 2", model.QuickTexts);
        model.ApplyQuickText("Baustein 2");
        model.Author = "Geändert";
        Assert.Equal(Original, File.ReadAllText(Local));
    }

    [Theory]
    [InlineData(false, false)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    public void SaveChangesInfoOnlyAndRetainsEncoding(bool bom, bool legacy)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        var encoding = legacy ? Encoding.GetEncoding(1252) : new UTF8Encoding(bom);
        File.WriteAllText(Local, Original, encoding);
        var session = Open();
        var model = CutlistGenerationViewModel.ForEditing(_settings, new NamingSettings { DefaultNameTemplate = "%Name%" }, session.Document);
        model.UserComment = "Neuer Kommentar";
        model.SuggestedMovieName = "Neuer Titel";
        model.SelectedRating = 5;
        model.MissingVideo = false;
        var result = session.Save(model.EditedInfo());
        var expected = Original.Replace("Alter Kommentar", "Neuer Kommentar").Replace("Alter Titel", "Neuer Titel")
            .Replace("RatingByAuthor=3", "RatingByAuthor=5").Replace("MissingVideo=1", "MissingVideo=0");
        Assert.Equal(encoding.GetPreamble().Concat(encoding.GetBytes(expected)).ToArray(), File.ReadAllBytes(Local));
        Assert.Equal(CutlistRangeSnapshot.Fingerprint(session.Document.Cuts), CutlistRangeSnapshot.Fingerprint(result.Cuts));
        Assert.True(History.IsOwn(result));
        Assert.False(result.Info.MissingVideo);
    }

    [Fact]
    public void ForeignProtectedWrongRecordingWrongCutAndConcurrentChangeAreRejected()
    {
        File.WriteAllText(Local, Original);
        Assert.Throws<InvalidDataException>(() => Open(own: false));
        var session = Open();
        Assert.Throws<InvalidDataException>(() => Open(protectedPath: Local));
        var range = CutlistRangeSnapshot.Fingerprint(session.Document.Cuts);
        Assert.Throws<InvalidDataException>(() => CutlistEditorialSession.Open(Local, "other.mp4", 12345, range, null, History, _settings, null));
        Assert.Throws<InvalidDataException>(() => CutlistEditorialSession.Open(Local, Source, 12346, range, null, History, _settings, null));
        Assert.Throws<InvalidDataException>(() => CutlistEditorialSession.Open(Local, Source, 12345, "different", null, History, _settings, null));
        File.AppendAllText(Local, "\nOtherNew=1");
        Assert.Throws<IOException>(() => session.Save(new CutlistInfoMetadata { UserComment = "Nicht schreiben" }));
        Assert.EndsWith("OtherNew=1", File.ReadAllText(Local));
    }

    [Fact]
    public void ExplicitEditReusesVersionedUploadHistoryAndNoOpPreservesBytes()
    {
        File.WriteAllText(Local, Original);
        var session = Open();
        var history = History;
        var scope = CutlistUploadHistory.ServerScope("https://example.invalid/account/");
        history.RememberUploaded(history.CreateUpload(Local, session.Document, scope));
        var model = CutlistGenerationViewModel.ForEditing(_settings, new NamingSettings { DefaultNameTemplate = "%Name%" }, session.Document);
        var bytes = File.ReadAllBytes(Local);
        session.Save(model.EditedInfo());
        Assert.Equal(bytes, File.ReadAllBytes(Local));
        model.UserComment = "Bewusste Korrektur";
        var edited = session.Save(model.EditedInfo());
        Assert.True(history.IsOwn(edited));
        var upload = Assert.IsType<BatchCutlistUpload>(history.CaptureOwn(Local, edited, scope, session.Document));
        Assert.True(upload.IsRevision);
        history.RememberUploaded(upload);
        Assert.Null(history.CaptureOwn(Local, edited, scope));
    }

    [Fact]
    public void CorrectedRangesRetainEditorialAndUnknownMetadataAndRequireNewVersion()
    {
        File.WriteAllText(Local, Original);
        var session = Open();
        var history = History;
        var scope = CutlistUploadHistory.ServerScope("https://example.invalid/account/");
        history.RememberUploaded(history.CreateUpload(Local, session.Document, scope));
        var cuts = new[] { new CutlistKeepSegment(TimeSpan.FromSeconds(0.08), TimeSpan.FromSeconds(1.96)),
            new CutlistKeepSegment(TimeSpan.FromSeconds(3), TimeSpan.FromSeconds(2)) };
        var result = session.Save(session.Document.Info, cuts);
        Assert.Equal(2, result.General.NoOfCuts);
        Assert.Equal(cuts.Select(c => (c.Start, c.End)), result.Cuts.Select(c => (c.Start, c.End)));
        Assert.NotEqual(CutlistRangeSnapshot.Fingerprint(session.Document.Cuts), CutlistRangeSnapshot.Fingerprint(result.Cuts));
        var actual = File.ReadAllText(Local);
        Assert.Contains("ExtraGeneral=unverändert", actual);
        Assert.Contains("UnknownCut=unverändert", actual);
        Assert.Contains(Original[Original.IndexOf("[Info]", StringComparison.Ordinal)..], actual);
        Assert.DoesNotContain("StartFrame=1", actual);
        Assert.DoesNotContain("DurationFrames=50", actual);
        Assert.True(history.IsOwn(result));
        var upload = Assert.IsType<BatchCutlistUpload>(history.CaptureOwn(Local, result, scope, session.Document));
        Assert.True(upload.IsRevision);
        Assert.False(history.WasUploaded(upload));

        var second = Open();
        // The original session must not overwrite the newer file.
        Assert.Throws<IOException>(() => session.Save(session.Document.Info, cuts));
        var reduced = second.Save(second.Document.Info, [cuts[1]]);
        Assert.Single(reduced.Cuts);
        Assert.Equal(cuts[1].Start, reduced.Cuts[0].Start);
        Assert.Contains(Original[Original.IndexOf("[Info]", StringComparison.Ordinal)..], File.ReadAllText(Local));
    }

    [Fact]
    public void OwnServerCopyRetainsAllMetadataAndCannotReplaceExistingLocalFile()
    {
        var bytes = Encoding.UTF8.GetBytes(Original);
        var document = CutlistFileReader.ReadBytes(bytes);
        var history = History;
        Assert.Throws<InvalidDataException>(() => CutlistEditorialSession.OpenServerCopy(Local, Source, 12345, bytes, history));
        history.RememberOwn(document);
        Assert.Throws<InvalidDataException>(() => CutlistEditorialSession.OpenServerCopy(Local, Source, 12346, bytes, history));
        var session = CutlistEditorialSession.OpenServerCopy(Local, Source, 12345, bytes, history);
        Assert.False(File.Exists(Local));
        File.WriteAllText(Local, "fremde Cutlist");
        Assert.Throws<IOException>(() => session.Save(document.Info));
        Assert.Equal("fremde Cutlist", File.ReadAllText(Local));
        Assert.Throws<IOException>(() => CutlistEditorialSession.OpenServerCopy(Local, Source, 12345, bytes, history));
        File.WriteAllBytes(Local, bytes);
        var existing = CutlistEditorialSession.OpenServerCopy(Local, Source, 12345, bytes, history);
        Assert.False(existing.CreatesNewFile);
        existing.Save(document.Info);
        Assert.Equal(bytes, File.ReadAllBytes(Local));
        var free = Path.Combine(_folder, "eigene.cutlist");
        var copy = CutlistEditorialSession.OpenServerCopy(free, Source, 12345, bytes, history);
        var saved = copy.Save(document.Info, [new(TimeSpan.FromSeconds(0.08), TimeSpan.FromSeconds(2))]);
        Assert.True(history.IsOwn(saved));
        Assert.Contains(Original[Original.IndexOf("[Info]", StringComparison.Ordinal)..], File.ReadAllText(free));
        Assert.Equal(Original, Encoding.UTF8.GetString(bytes));
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);
}
