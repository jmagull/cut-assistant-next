using CutAssistantNext.App.Settings;
using CutAssistantNext.App.Naming;
using System.Windows;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Naming;
using System.Windows.Controls;

namespace CutAssistantNext.App.Dialogs;

public partial class CutlistGenerationDialog : GeometryWindow
{
    private readonly Func<Window, NamingScriptContext, NamingScriptTarget, string?> _chooseNamingScript;

    internal CutlistGenerationDialog(
        CutlistGenerationViewModel viewModel, WindowSettingsStore? windowSettingsStore = null,
        Func<Window, NamingScriptContext, NamingScriptTarget, string?>? chooseNamingScript = null)
    {
        ArgumentNullException.ThrowIfNull(
            viewModel);

        _chooseNamingScript = chooseNamingScript ?? NamingScriptCatalogDialog.Choose;
        InitializeComponent();

        CustomGeometryStore = windowSettingsStore;

        DataContext =
            viewModel;
    }
    internal event EventHandler? SaveRequested;
    internal event EventHandler? SaveAsRequested;

    internal void PrepareForBatch()
    {
        Title = "Cutlist für Batch-CAN speichern";
        SaveContext.Text = "Speichern Sie zuerst den aktuellen Schnittstand. Erst danach wird der Auftrag in Batch-CAN eingereiht.";
        SaveAsButton.Visibility = Visibility.Visible;
    }

    internal void PrepareForEdit(bool rangesChanged = false, bool serverCopy = false)
    {
        Title = DialogHeading.Text = "Cutlist bearbeiten";
        SaveContext.Text = rangesChanged
            ? "Die eigenen Cutlist-Angaben und die korrigierten Schnittgrenzen speichern. Der neue Schnitt muss erneut persönlich geprüft werden."
            : "Nur die Angaben der eigenen Cutlist ändern. Schnittgrenzen und Filmfreigabe bleiben unverändert.";
        if (serverCopy) SaveContext.Text += " Die bearbeitete Fassung wird lokal gespeichert.";
        EngineLabel.Visibility = EnginePicker.Visibility = Visibility.Collapsed;
        SaveAsButton.Visibility = serverCopy ? Visibility.Visible : Visibility.Collapsed;
        if (DataContext is CutlistGenerationViewModel { SelectedRating: int rating })
            ((RadioButton[])[Rating0, Rating1, Rating2, Rating3, Rating4, Rating5])[rating].IsChecked = true;
    }

    private void RatingButton_Checked(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not RadioButton radioButton ||
            radioButton.Tag is not string ratingText ||
            !int.TryParse(
                ratingText,
                out var rating))
        {
            return;
        }

        if (DataContext is not CutlistGenerationViewModel viewModel)
        {
            return;
        }

        viewModel.SelectedRating =
            rating;
    }

    private void QuickTextButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.CommandParameter is not string quickText)
        {
            return;
        }

        if (DataContext is not CutlistGenerationViewModel viewModel)
        {
            return;
        }

        viewModel.ApplyQuickText(
            quickText);
    }

    private void GenerateSuggestedMovieNameButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (DataContext is not CutlistGenerationViewModel viewModel)
        {
            return;
        }

        viewModel.GenerateSuggestedMovieName();
    }

    private void ChooseNamingScript_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is CutlistGenerationViewModel viewModel &&
            _chooseNamingScript(this, viewModel.GetNamingScriptContext(), NamingScriptTarget.CutlistMovieName) is { } name)
            viewModel.ApplyNamingScriptName(name);
    }

    private void SaveButton_Click(
        object sender,
        RoutedEventArgs e) => RequestSave(SaveRequested);

    private void SaveAsButton_Click(object sender, RoutedEventArgs e) => RequestSave(SaveAsRequested);

    private void RequestSave(EventHandler? requested)
    {
        if (DataContext is not CutlistGenerationViewModel viewModel)
        {
            return;
        }

        if (!viewModel.SelectedRating.HasValue)
        {
            MessageBox.Show(
                this,
                "Bitte eine Bewertung von 0 bis 5 auswählen.",
                "Cutlist speichern",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        requested?.Invoke(
            this,
            EventArgs.Empty);
    }

    private void CancelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        Close();
    }

}
