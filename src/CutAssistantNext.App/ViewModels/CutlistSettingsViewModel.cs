using System.Collections.ObjectModel;
using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App.ViewModels;

internal sealed record BatchPublishedStorageOption(BatchPublishedStoragePreference Value, string Label);
internal sealed record CutlistLoadOption<T>(T Value, string Label) where T : Enum;

internal sealed class EditableCutlistText(string text = "", string placeholder = "")
{
    public string Text { get; set; } = text;
    public string Placeholder { get; } = placeholder;
}

internal sealed class CutlistSettingsViewModel
{
    internal CutlistSettingsViewModel(
        CutlistSettings settings)
        : this(
            settings,
            CutlistServerSettings.CreateDefault())
    {
    }

    internal CutlistSettingsViewModel(
        CutlistSettings settings,
        CutlistServerSettings serverSettings)
    {
        ArgumentNullException.ThrowIfNull(
            settings);

        ArgumentNullException.ThrowIfNull(
            serverSettings);

        DefaultAuthor =
            settings.DefaultAuthor;

        foreach (var text in settings.GetQuickTexts())
            QuickTexts.Add(new(text));
        foreach (var author in settings.GetFavoriteAuthors())
            FavoriteAuthors.Add(new(author));
        string[] placeholders = ["Yoda", "LukeSkywalker", "ObiWan"];
        while (FavoriteAuthors.Count < placeholders.Length)
            FavoriteAuthors.Add(new(placeholder: placeholders[FavoriteAuthors.Count]));

        PublishedBatchStorage = settings.PublishedBatchStorage;
        FileSizeLoad = settings.FileSizeLoad;
        FrameRateLoad = settings.FrameRateLoad;
        PersonalServerUrl =
            serverSettings.PersonalServerUrl;
    }

    public string DefaultAuthor { get; set; }

    public ObservableCollection<EditableCutlistText> QuickTexts { get; } = [];
    public ObservableCollection<EditableCutlistText> FavoriteAuthors { get; } = [];

    public BatchPublishedStoragePreference PublishedBatchStorage { get; set; }

    public CutlistFileSizeLoadPreference FileSizeLoad { get; set; }
    public CutlistFrameRateLoadPreference FrameRateLoad { get; set; }

    public IReadOnlyList<CutlistLoadOption<CutlistFileSizeLoadPreference>> FileSizeLoadOptions { get; } =
    [
        new(CutlistFileSizeLoadPreference.Ask, "Nachfragen"),
        new(CutlistFileSizeLoadPreference.LoadDirectly, "Direkt laden")
    ];

    public IReadOnlyList<CutlistLoadOption<CutlistFrameRateLoadPreference>> FrameRateLoadOptions { get; } =
    [
        new(CutlistFrameRateLoadPreference.Ask, "Nachfragen"),
        new(CutlistFrameRateLoadPreference.ConvertAndLoad, "Automatisch umrechnen und laden")
    ];

    public IReadOnlyList<BatchPublishedStorageOption> PublishedBatchStorageOptions { get; } =
    [
        new(BatchPublishedStoragePreference.Ask, "Nachfragen"),
        new(BatchPublishedStoragePreference.SaveLocally, "Lokal speichern"),
        new(BatchPublishedStoragePreference.EnqueueDirectly, "Direkt einreihen")
    ];

    public string PersonalServerUrl { get; set; }

    internal CutlistSettings CreateSettings()
    {
        return new CutlistSettings
        {
            DefaultAuthor =
                DefaultAuthor,

            QuickTexts = QuickTexts.Select(row => row.Text)
                .Where(text => !string.IsNullOrWhiteSpace(text)).ToList(),
            QuickText6 = null, // Explicit null prevents the legacy default from reappearing.
            FavoriteAuthors = FavoriteAuthors.Select(row => row.Text)
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .Select(text => text.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            PublishedBatchStorage = PublishedBatchStorage,
            FileSizeLoad = FileSizeLoad,
            FrameRateLoad = FrameRateLoad
        };
    }

    internal bool TryValidatePersonalServerUrl(
        out string? errorMessage)
    {
        if (string.IsNullOrWhiteSpace(
                PersonalServerUrl))
        {
            errorMessage = null;

            return true;
        }

        return CutlistServerSettingsValidator.TryValidatePersonalServerUrl(
            PersonalServerUrl,
            out errorMessage);
    }

    internal CutlistServerSettings CreateServerSettings()
    {
        return new CutlistServerSettings
        {
            PersonalServerUrl =
                PersonalServerUrl
        };
    }
}
