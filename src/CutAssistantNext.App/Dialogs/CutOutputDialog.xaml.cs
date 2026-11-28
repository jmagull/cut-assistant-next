using System.Windows;
using CutAssistantNext.App.Naming;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Naming;

namespace CutAssistantNext.App.Dialogs;

public partial class CutOutputDialog : GeometryWindow
{
    private readonly Func<Window, NamingScriptContext, NamingScriptTarget, string?> _chooseNamingScript;

    internal CutOutputDialog(
        CutOutputViewModel viewModel, WindowSettingsStore? windowSettingsStore = null,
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

    internal event EventHandler? CutRequested;
    internal event EventHandler? EnqueueRequested;

    private void EnqueueCutButton_Click(object sender, RoutedEventArgs e) =>
        EnqueueRequested?.Invoke(this, EventArgs.Empty);

    private void CutButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        CutRequested?.Invoke(
            this,
            EventArgs.Empty);
    }

    private void GenerateFromTemplateButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (DataContext is CutOutputViewModel viewModel)
        {
            viewModel.GenerateSuggestedMovieName();
        }
    }

    private void ChooseNamingScript_Click(object sender, RoutedEventArgs e)
    {
        if (DataContext is CutOutputViewModel viewModel &&
            _chooseNamingScript(this, viewModel.GetNamingScriptContext(), NamingScriptTarget.MovieFileName) is { } name)
            viewModel.OutputMovieName = name;
    }

    private void CancelButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        Close();
    }
}
