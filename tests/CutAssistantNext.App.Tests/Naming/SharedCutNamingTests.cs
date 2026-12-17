using CutAssistantNext.App.Settings;
using CutAssistantNext.App.State;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Naming;

namespace CutAssistantNext.App.Tests.Naming;

public sealed class SharedCutNamingTests
{
    [Theory]
    [InlineData("MP4Box", "Cutlist", "otr-can")]
    [InlineData("Cutlist", "otr-can", "MP4Box")]
    [InlineData("otr-can", "MP4Box", "Cutlist")]
    public void ConfirmedNameAndMetadataFollowTheRecording(string first, string second, string third)
    {
        var state = new CutNamingState("%Name%", new NameTemplateContext(Name: "Ursprung", OriginalName: "source.mp4"));
        foreach (var (dialog, index) in new[] { first, second, third }.Select((name, index) => (name, index)))
        {
            var name = $"Eigener Titel {index} - otr-can";
            if (dialog == "Cutlist")
            {
                var viewModel = OpenCutlist(state);
                if (index > 0) Assert.Equal($"Eigener Titel {index - 1} - otr-can", viewModel.SuggestedMovieName);
                viewModel.Name = "Serienname";
                viewModel.Season = "02";
                viewModel.Episode = "07";
                viewModel.EpisodeTitle = "Breathless";
                viewModel.SuggestedMovieName = name;
                state = viewModel.CreateNamingState();
            }
            else
            {
                var viewModel = new CutOutputViewModel(state);
                if (index > 0)
                {
                    Assert.Equal($"Eigener Titel {index - 1} - otr-can", viewModel.OutputMovieName);
                    Assert.Equal("Serienname", viewModel.Name);
                    Assert.Equal("02", viewModel.Season);
                    Assert.Equal("07", viewModel.Episode);
                    Assert.Equal("Breathless", viewModel.EpisodeTitle);
                }
                viewModel.Name = "Serienname";
                viewModel.Season = "02";
                viewModel.Episode = "07";
                viewModel.EpisodeTitle = "Breathless";
                viewModel.OutputMovieName = name;
                state = viewModel.CreateNamingState();
            }
            Assert.Equal(name, state.SuggestedMovieName);
            Assert.Equal("source.mp4", state.NameContext.OriginalName);
            Assert.Equal("Serienname", state.NameContext.Name);
            Assert.True(state.PreserveSuggestedMovieName);
        }
    }

    [Fact]
    public void AbandonedEditsLeaveTheAcceptedStateAndExplicitRegenerationReplacesTheProposal()
    {
        var context = new NameTemplateContext(Name: "Serienname", OriginalName: "source.mp4");
        var accepted = new CutNamingState("%Name%", context).UseConfirmedMovieName("Meine Fassung.mp4", preserve: true);
        var cancelledOutput = new CutOutputViewModel(accepted) { OutputMovieName = "Verworfen.mp4", Name = "Verworfen" };
        var cancelledCutlist = OpenCutlist(accepted);
        cancelledCutlist.SuggestedMovieName = "Ebenfalls verworfen";
        Assert.Equal("Meine Fassung", OpenCutlist(accepted).SuggestedMovieName);
        Assert.Equal("Meine Fassung.mp4", new CutOutputViewModel(accepted).OutputMovieName);
        Assert.Equal("Serienname", accepted.NameContext.Name);

        cancelledOutput.Name = "Regeneriert";
        cancelledOutput.GenerateSuggestedMovieName();
        var regenerated = cancelledOutput.CreateNamingState();
        Assert.Equal("Regeneriert", OpenCutlist(regenerated).SuggestedMovieName);
        Assert.False(regenerated.PreserveSuggestedMovieName);
        Assert.Equal("source.mp4", regenerated.NameContext.OriginalName);

        var next = new CutOutputViewModel("%Name%", new NameTemplateContext(Name: "Nächste Aufnahme", OriginalName: "next.mp4"));
        Assert.Equal("Nächste Aufnahme", next.OutputMovieName);
    }

    [Fact]
    public void LoadedCutlistProposalAndScriptSelectionShareTheSameOutput()
    {
        var context = new NameTemplateContext(Name: "Serienname", OriginalName: "source.mp4");
        var fromCutlist = new CutNamingState("%Name%", context)
            .UseConfirmedMovieName("Aus geladener Cutlist", preserve: true);
        var output = new CutOutputViewModel(fromCutlist);
        Assert.Equal("Aus geladener Cutlist", output.OutputMovieName);
        var cutlist = OpenCutlist(fromCutlist);
        cutlist.ApplyNamingScriptName("Vorschlag aus Script-CAN");
        var stored = cutlist.CreateNamingState();
        Assert.Equal("Vorschlag aus Script-CAN", new CutOutputViewModel(stored).OutputMovieName);
        Assert.Equal("Serienname", stored.NameContext.Name);
        Assert.Equal("Aus geladener Cutlist", fromCutlist.SuggestedMovieName);
    }

    private static CutlistGenerationViewModel OpenCutlist(CutNamingState state) =>
        new(CutlistSettings.CreateDefault(), state);
}
