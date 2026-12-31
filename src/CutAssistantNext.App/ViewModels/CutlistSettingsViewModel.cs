using System.Collections.ObjectModel;
using System.ComponentModel;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.Services.Cutting;

namespace CutAssistantNext.App.ViewModels;

internal sealed record BatchPublishedStorageOption(BatchPublishedStoragePreference Value, string Label);
internal sealed record CutlistLoadOption<T>(T Value, string Label) where T : Enum;

internal sealed class EditableCutlistText(string text = "") : INotifyPropertyChanged
{
    private string _text = text;
    public string Text
    {
        get => _text;
        set
        {
            if (_text == value) return;
            _text = value;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Text)));
        }
    }

    public event PropertyChangedEventHandler? PropertyChanged;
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
        CutlistServerSettings serverSettings, CutEngineKind autoBatchEngine = CutEngineKind.OtrCanLight)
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
        // Show editable examples only for an uninitialized, empty profile.
        // They are not active favorites until the user saves the settings.
        if (FavoriteAuthors.Count == 0 && !settings.FavoriteAuthorsInitialized)
            foreach (var example in new[] { "Yoda", "LukeSkywalker", "ObiWan" })
                FavoriteAuthors.Add(new(example));

        AutoBatchEngine = autoBatchEngine;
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
    public CutEngineKind AutoBatchEngine { get; set; }
    public IReadOnlyList<CutlistLoadOption<CutEngineKind>> AutoBatchEngineOptions { get; } =
    [
        new(CutEngineKind.OtrCanLight, "otr-can Light"),
        new(CutEngineKind.Mp4Box, "MP4Box"),
        new(CutEngineKind.OtrCan, "otr-can")
    ];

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
            FavoriteAuthorsInitialized = true,
            FavoriteAuthors = FavoriteAuthors.Select(row => row.Text)
                .Where(text => !string.IsNullOrWhiteSpace(text))
                .Select(text => text.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            PublishedBatchStorage = PublishedBatchStorage,
            FileSizeLoad = FileSizeLoad,
            FrameRateLoad = FrameRateLoad
        };
    }

    // Slot is a position between rows (0 through Count); moving uses the
    // identity of the row, not its text, so duplicate snippets remain distinct.
    internal bool TryMoveRow(ObservableCollection<EditableCutlistText> source,
        ObservableCollection<EditableCutlistText> target, EditableCutlistText row, int slot)
    {
        if (!ReferenceEquals(source, target) ||
            (!ReferenceEquals(source, QuickTexts) && !ReferenceEquals(source, FavoriteAuthors)) ||
            slot < 0 || slot > source.Count)
            return false;
        int from = source.IndexOf(row);
        if (from < 0) return false;
        int to = slot > from ? slot - 1 : slot;
        if (from == to) return false;
        source.Move(from, to);
        return true;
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
