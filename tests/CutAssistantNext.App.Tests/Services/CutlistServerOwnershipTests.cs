using System.Text;
using CutAssistantNext.App.Services;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;

namespace CutAssistantNext.App.Tests.Services;

public sealed class CutlistServerOwnershipTests : IDisposable
{
    private readonly string _folder = Path.Combine(Path.GetTempPath(), "can-server-own-" + Guid.NewGuid().ToString("N"));
    private const string Original = """
        [General]
        Application=Cut Assistant Next
        Version=2.0.0.79
        ApplyToFile=film.mp4
        OriginalFileSizeBytes=12345
        FramesPerSecond=25
        IntendedCutApplicationOptions=--copy-audio-packets
        NoOfCuts=1
        [Cut0]
        Start=0.04
        Duration=2
        [Info]
        Author=Community
        UserComment=Vorlage von puuhna
        SuggestedMovieName=Film
        RatingByAuthor=5
        """;
    private static readonly string Remote = Original.Replace("IntendedCutApplicationOptions=--copy-audio-packets", "") +
        "\n[Meta]\nCutlistId=12345\nGeneratedBy=cutlist v1.0.54\n";
    private string Media => Path.Combine(_folder, "film.mp4");
    private string Local => Path.Combine(_folder, "local", "film.mp4 (2).cutlist");
    private CutlistUploadHistory History => new(Path.Combine(_folder, "history"));
    private static CutlistDocument Read(string value) => CutlistFileReader.ReadBytes(Encoding.UTF8.GetBytes(value));
    private static CutlistRatingSource Source => CutlistRatingTests.Source();
    private static string Scope => CutlistUploadHistory.ServerScope(Source.PersonalServerUrl);
    private static string Origin => new('A', 64);

    public CutlistServerOwnershipTests()
    {
        Directory.CreateDirectory(Path.GetDirectoryName(Local)!);
        File.WriteAllText(Local, Original);
    }

    private Task<CutlistServerOwnership.Proof?> Resolve(CutlistDocument? document = null,
        CutlistRatingSource? source = null, long size = 12345, string? media = null) =>
        CutlistServerOwnership.ResolveAsync(document ?? Read(Remote), source ?? Source,
            media ?? Media, size, Path.GetDirectoryName(Local), History, CancellationToken.None);

    [Fact]
    public async Task ServerNormalizationMatchesConfirmedOwnRevisionAndRetainsForeignOrigin()
    {
        var original = Read(Original);
        var remote = Read(Remote);
        Assert.NotEqual(CutlistUploadHistory.Fingerprint(original), CutlistUploadHistory.Fingerprint(remote));
        Assert.Equal(CutlistUploadHistory.PublishedVersion(original, Scope), CutlistUploadHistory.PublishedVersion(remote, Scope));
        var history = History;
        history.RememberOwn(original);
        Assert.True(history.RememberForeignOrigin(original, Origin));
        history.RememberUploaded(history.CreateUpload(Local, original, Scope));
        var proof = Assert.IsType<CutlistServerOwnership.Proof>(await Resolve());
        Assert.Equal(Origin, proof.ForeignOrigin);
        Assert.False(History.IsOwn(remote)); // discovery itself writes nothing
        Assert.Equal(Original, File.ReadAllText(Local));

        Assert.Null(await Resolve(size: 12346));
        Assert.Null(await Resolve(media: Path.Combine(_folder, "other.mp4")));
        Assert.Null(await Resolve(Read(Remote.Replace("FramesPerSecond=25", "FramesPerSecond=50"))));
        Assert.Null(await Resolve(Read(Remote.Replace("Duration=2", "Duration=3"))));
        Assert.Null(await Resolve(Read(Remote.Replace("Vorlage von puuhna", "Anderer Kommentar"))));
        Assert.Null(await Resolve(source: CutlistRatingTests.Source(author: "Andere")));
        Assert.Null(await Resolve(source: CutlistRatingTests.Source(url: "https://sniplist.mepaso.net/" + new string('b', 64) + "/")));
    }

    [Theory]
    [InlineData("author-only")]
    [InlineData("upload-only")]
    [InlineData("own-only")]
    [InlineData("range-only")]
    [InlineData("foreign-origin")]
    public async Task NoOwnershipWithoutConcreteProof(string scenario)
    {
        var original = Read(Original);
        var history = History;
        if (scenario is "own-only" or "range-only" or "foreign-origin") history.RememberOwn(original);
        if (scenario is "upload-only" or "foreign-origin")
            history.RememberUploaded(history.CreateUpload(Local, original, Scope));
        if (scenario == "range-only") history.RememberUploaded(CutlistUploadHistory.PublishedStand(original, Scope));
        if (scenario == "foreign-origin")
            history.RememberForeignOrigin(original, CutlistRangeSnapshot.Fingerprint(original.Cuts));
        Assert.Null(await Resolve());
        Assert.False(History.IsOwn(Read(Remote)));
    }

    [Fact]
    public async Task ConfirmedServerIdProofSurvivesRestartAndMissingLocalCopy()
    {
        var original = Read(Original);
        var history = History;
        history.RememberOwn(original);
        history.RememberForeignOrigin(original, Origin);
        var upload = history.CreateUpload(Local, original, Scope);
        history.RememberUploaded(upload);
        history.RememberOwnServerPublication(upload, Source.PersonalServerUrl, "12345");
        File.Delete(Local);
        Assert.Equal(Origin, Assert.IsType<CutlistServerOwnership.Proof>(await Resolve()).ForeignOrigin);
        Assert.Null(await Resolve(source: CutlistRatingTests.Source(id: "12346")));
        Assert.Null(await Resolve(source: CutlistRatingTests.Source(url: "https://sniplist.mepaso.net/" + new string('b', 64) + "/")));
        Assert.Null(await Resolve(Read(Remote.Replace("RatingByAuthor=5", "RatingByAuthor=4"))));
        Assert.Null(await Resolve(Read(Remote.Replace("Author=Community", "Author=Andere")), CutlistRatingTests.Source(author: "Andere")));
        var foreign = Read(Original.Replace("UserComment=Vorlage von puuhna", "Andere Vorlage"));
        history.RememberOwnServerPublication(history.CreateUpload(Local, foreign, Scope), Source.PersonalServerUrl, "12345");
        Assert.Null(await Resolve(Read(Remote.Replace("UserComment=Vorlage von puuhna", "Andere Vorlage"))));
    }

    [Fact]
    public void EquivalentOwnLocalCopyPreservesToolOptionsAndIndependentChangesAreProtected()
    {
        var history = History;
        var original = Read(Original);
        var remote = Read(Remote);
        history.RememberOwn(original);
        history.RememberOwn(remote);
        history.RememberForeignOrigin(original, Origin);
        history.RememberForeignOrigin(remote, Origin);
        var bytes = Encoding.UTF8.GetBytes(Remote);
        var session = CutlistEditorialSession.OpenServerCopy(Local, Media, 12345, bytes, history);
        Assert.False(session.CreatesNewFile);
        Assert.Equal("--copy-audio-packets", session.Document.General.IntendedCutApplicationOptions);
        var saved = session.Save(remote.Info, [new(TimeSpan.FromSeconds(0.08), TimeSpan.FromSeconds(1.96))]);
        Assert.Contains("IntendedCutApplicationOptions=--copy-audio-packets", File.ReadAllText(Local));
        Assert.Equal(Origin, history.ReadForeignOrigin(saved));
        Assert.True(history.IsOwn(saved));
        Assert.Throws<IOException>(() => CutlistEditorialSession.OpenServerCopy(Local, Media, 12345, bytes, history));
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);
}
