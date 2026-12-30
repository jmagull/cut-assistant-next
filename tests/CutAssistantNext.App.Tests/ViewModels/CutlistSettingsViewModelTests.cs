using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;

namespace CutAssistantNext.App.Tests.ViewModels;

public sealed class CutlistSettingsViewModelTests
{
    [Fact]
    public void Constructor_UsesAuthorAndMigratesSixthSuggestion()
    {
        var settings =
            new CutlistSettings
            {
                DefaultAuthor = "joerg",

                QuickTexts =
                [
                    "Keine Werbung gefunden.",
                    "Werbung vollständig entfernt."
                ]
            };

        var viewModel =
            new CutlistSettingsViewModel(
                settings);

        Assert.Equal(
            "joerg",
            viewModel.DefaultAuthor);

        Assert.Equal(settings.GetQuickTexts(), viewModel.QuickTexts.Select(row => row.Text));
    }
    [Fact]
    public void CreateSettings_UsesAuthorAndNonEmptyQuickTexts()
    {
        var viewModel =
            new CutlistSettingsViewModel(
                CutlistSettings.CreateDefault());

        viewModel.DefaultAuthor =
            "joerg";

        viewModel.QuickTexts[0].Text =
            "Keine Werbung gefunden.";

        viewModel.QuickTexts[1].Text =
            string.Empty;

        viewModel.QuickTexts[2].Text =
            "Werbung vollständig entfernt.";

        viewModel.QuickTexts[3].Text =
            "   ";

        viewModel.QuickTexts[4].Text =
            "Teil 1 von 2";

        var settings =
            viewModel.CreateSettings();

        Assert.Equal(
            "joerg",
            settings.DefaultAuthor);

        Assert.Equal(
            [
                "Keine Werbung gefunden.",
                "Werbung vollständig entfernt.",
                "Teil 1 von 2",
                CutlistSettings.OtrCanQuickText
            ],
            settings.QuickTexts);
    }
    [Fact]
    public void Constructor_UsesPersonalServerUrl()
    {
        var serverSettings =
            new CutlistServerSettings
            {
                PersonalServerUrl =
                    "http://cutlist.at/0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef/"
            };

        var viewModel =
            new CutlistSettingsViewModel(
                CutlistSettings.CreateDefault(),
                serverSettings);

        Assert.Equal(
            serverSettings.PersonalServerUrl,
            viewModel.PersonalServerUrl);
    }

    [Fact]
    public void TryValidatePersonalServerUrl_AllowsEmptyUrl()
    {
        var viewModel =
            new CutlistSettingsViewModel(
                CutlistSettings.CreateDefault(),
                CutlistServerSettings.CreateDefault());

        viewModel.PersonalServerUrl =
            string.Empty;

        var isValid =
            viewModel.TryValidatePersonalServerUrl(
                out var errorMessage);

        Assert.True(
            isValid);

        Assert.Null(
            errorMessage);
    }

    [Fact]
    public void TryValidatePersonalServerUrl_RejectsInvalidEnteredUrl()
    {
        var viewModel =
            new CutlistSettingsViewModel(
                CutlistSettings.CreateDefault(),
                CutlistServerSettings.CreateDefault());

        viewModel.PersonalServerUrl =
            "https://cutlist.at/not-a-valid-fred/";

        var isValid =
            viewModel.TryValidatePersonalServerUrl(
                out var errorMessage);

        Assert.False(
            isValid);

        Assert.False(
            string.IsNullOrWhiteSpace(
                errorMessage));
    }
    [Fact]
    public void CreateServerSettings_UsesPersonalServerUrl()
    {
        var viewModel =
            new CutlistSettingsViewModel(
                CutlistSettings.CreateDefault(),
                CutlistServerSettings.CreateDefault());

        viewModel.PersonalServerUrl =
            "http://cutlist.at/0123456789abcdef0123456789abcdef0123456789abcdef0123456789abcdef/";

        var settings =
            viewModel.CreateServerSettings();

        Assert.Equal(
            viewModel.PersonalServerUrl,
            settings.PersonalServerUrl);
    }

    [Fact]
    public void PublishedStorageOptionsHaveTheApprovedOrderLabelsAndSafeDefault()
    {
        var vm = new CutlistSettingsViewModel(CutlistSettings.CreateDefault());
        Assert.Equal(BatchPublishedStoragePreference.Ask, vm.PublishedBatchStorage);
        Assert.Equal(["Nachfragen", "Lokal speichern", "Direkt einreihen"],
            vm.PublishedBatchStorageOptions.Select(option => option.Label));
        Assert.Equal(Enum.GetValues<BatchPublishedStoragePreference>(), vm.PublishedBatchStorageOptions.Select(option => option.Value));
        vm.PublishedBatchStorage = BatchPublishedStoragePreference.EnqueueDirectly;
        Assert.Equal(BatchPublishedStoragePreference.EnqueueDirectly, vm.CreateSettings().PublishedBatchStorage);
        vm.PublishedBatchStorage = (BatchPublishedStoragePreference)99;
        Assert.Equal(BatchPublishedStoragePreference.Ask, vm.CreateSettings().PublishedBatchStorage);
    }
}
