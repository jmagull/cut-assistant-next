using System.Text;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Naming;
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

    public void Dispose() => Directory.Delete(_folder, recursive: true);
}