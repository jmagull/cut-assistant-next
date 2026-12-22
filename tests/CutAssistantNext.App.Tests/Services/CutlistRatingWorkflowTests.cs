using CutAssistantNext.App.Services;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Cutlists.Editing;

namespace CutAssistantNext.App.Tests.Services;

public sealed class CutlistRatingWorkflowTests : IDisposable
{
    private readonly string _directory = Path.Combine(Path.GetTempPath(), "can-rating-workflow-" + Guid.NewGuid().ToString("N"));
    private ICutlistRatingStore Store => new CutlistRatingSettingsStore(Path.Combine(_directory, "ratings.json"));
    public void Dispose() { if (Directory.Exists(_directory)) Directory.Delete(_directory, recursive: true); }

    [Fact]
    public async Task SearchAndDownloadDoNotActivateProvenanceUntilActualUse()
    {
        var workflow = new CutlistRatingWorkflow(Store);
        var row = CutlistResultRow.FromServer(new CutlistSearchResult
        { Id = "12345", Author = "Community", CutlistFileName = "Aufnahme.HQ.mp4.cutlist" }, CutlistRatingTests.Url);
        Assert.Null(workflow.Current);
        var downloadCount = 0;
        var imported = await CutlistSelectionReader.ReadAsync(row, "Aufnahme.HQ.mp4", (url, id, token) =>
        {
            downloadCount++;
            Assert.Equal(CutlistRatingTests.Url, url); Assert.Equal("12345", id);
            return Task.FromResult(LocalCutlistDiscoveryTests.Bytes());
        });
        Assert.Equal(1, downloadCount); Assert.NotNull(imported.ServerSource);
        Assert.Null(workflow.Current);
        var plan = new CutPlanViewModel();
        plan.LoadCutPlan(CutlistCutPlanBuilder.Build(imported.Document, TimeSpan.FromSeconds(100)));
        workflow.Use(imported.ServerSource, "Aufnahme.mp4", "Ich", imported.Document.Info.Author);
        Assert.Equal("Aufnahme.mp4", workflow.Current!.MediaPath);
        Assert.Equal(12345, workflow.Current.Source.CutlistId);
        Assert.Same(imported.ServerSource, workflow.Current.Source);
        Assert.True(await workflow.IsAvailableAsync(workflow.Current));
    }

    [Theory]
    [InlineData("Community", "community", "Community")]
    [InlineData("Community", "  COMMUNITY  ", "Community")]
    [InlineData("Anderer Name", "Ich", "Ich")]
    [InlineData("", "Ich", "")]
    public void OwnAuthorsAndUnknownAuthorsAreExcluded(string serverAuthor, string ownAuthor, string documentAuthor)
    {
        var workflow = new CutlistRatingWorkflow(Store);
        workflow.Use(CutlistRatingTests.Source(author: serverAuthor), "Film.mp4", ownAuthor, documentAuthor);
        Assert.Null(workflow.Current);
    }

    [Fact]
    public async Task PurelyLocalImportNeverGainsServerOriginFromFilename()
    {
        Directory.CreateDirectory(_directory);
        var path = Path.Combine(_directory, "Aufnahme.HQ.mp4.cutlist");
        await File.WriteAllBytesAsync(path, LocalCutlistDiscoveryTests.Bytes());
        var row = CutlistResultRow.FromLocal(new LocalCutlistCandidate(path, await File.ReadAllBytesAsync(path)),
            LocalCutlistDiscoveryTests.Context(path[..^8]));
        var imported = await CutlistSelectionReader.ReadAsync(row, path[..^8], (_, _, _) => throw new Exception("No download"));
        Assert.Null(imported.ServerSource);
        var workflow = new CutlistRatingWorkflow(Store);
        workflow.Use(imported.ServerSource, "Film.mp4", "Ich", "Community");
        Assert.Null(workflow.Current);
    }

    [Fact]
    public async Task EligibilityCheckDoesNotReserveAnAttemptOrDiscardContext()
    {
        var workflow = Used();
        var original = workflow.Current;
        Assert.True(await workflow.IsPendingAsync(original!));
        Assert.True(await workflow.IsAvailableAsync(original!));
        Assert.Null(Store.Get(original!.Source.Key));
        Assert.Same(original, workflow.Current);
    }

    [Fact]
    public async Task UnreadableOptionalStatusDoesNotDestroyFilmOrOrigin()
    {
        var workflow = Used();
        var original = workflow.Current;
        Directory.CreateDirectory(_directory);
        await File.WriteAllTextAsync(Path.Combine(_directory, "ratings.json"), "{broken");
        Assert.False(await workflow.IsAvailableAsync(original!));
        Assert.Same(original, workflow.Current);
        Assert.Equal("Original.mp4", workflow.Current!.MediaPath);
    }

    [Fact]
    public async Task SameServerAccountAndIdSharesAttemptButOtherIdIsAvailable()
    {
        var workflow = Used();
        Assert.True(Store.TryBegin(workflow.Current!.Source.Key));
        workflow.Use(CutlistRatingTests.Source(), "Second.mp4", "Ich", "Community");
        Assert.False(await workflow.IsAvailableAsync(workflow.Current!));
        workflow.Use(CutlistRatingTests.Source("999"), "Second.mp4", "Ich", "Community");
        Assert.True(await workflow.IsAvailableAsync(workflow.Current!));
    }

    [Theory]
    [InlineData("Accepted")]
    [InlineData("Attempted")]
    [InlineData("Unknown")]
    [InlineData("Rejected")]
    public async Task PersistedAttemptsNeverAutomaticallyOfferOrResendAfterRestart(string state)
    {
        var source = CutlistRatingTests.Source();
        Assert.True(Store.TryBegin(source.Key));
        Store.Complete(source.Key, Enum.Parse<CutlistRatingState>(state));
        var restarted = Used();
        Assert.False(await restarted.IsAvailableAsync(restarted.Current!));
    }

    [Fact]
    public async Task OriginalAccountIsKeptWhenSettingsChange()
    {
        var workflow = Used();
        var newAccount = CutlistRatingTests.Source(url: CutlistRatingTests.Url.Replace(CutlistRatingTests.Fred, new string('b', 64)));
        Assert.True(await workflow.IsAvailableAsync(workflow.Current!));
        Assert.Equal(CutlistRatingTests.Fred, workflow.Current!.Source.Fred);
        Assert.NotEqual(workflow.Current.Source.Key, newAccount.Key);
    }

    [Fact]
    public void ClearAndLocalReplacementRemoveActiveCandidate()
    {
        var workflow = Used();
        workflow.Clear(); Assert.Null(workflow.Current);
        workflow.Use(CutlistRatingTests.Source(), "Original.mp4", "Ich", "Community");
        workflow.Use(null, "Original.mp4", "Ich", "Community");
        Assert.Null(workflow.Current);
    }

    private CutlistRatingWorkflow Used()
    {
        var workflow = new CutlistRatingWorkflow(Store);
        workflow.Use(CutlistRatingTests.Source(), "Original.mp4", "Ich", "Community");
        return workflow;
    }
}
