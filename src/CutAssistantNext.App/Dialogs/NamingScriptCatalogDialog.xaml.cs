using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using CutAssistantNext.App.Naming;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Core.Naming;

namespace CutAssistantNext.App.Dialogs;

public partial class NamingScriptCatalogDialog : GeometryWindow
{
    private readonly NamingScriptContext? _context;
    private readonly NamingScriptTarget _target;
    private readonly NamingScriptCatalog _catalog;
    private readonly Func<NamingScriptEditorDialog, bool?> _showEditor;
    private NamingScript? Selected => Scripts.SelectedItem as NamingScript;
    private string? _validPreview;

    internal NamingScriptCatalogDialog(NamingScriptContext? context, NamingScriptTarget target,
        NamingScriptCatalog? catalog = null, Func<NamingScriptEditorDialog, bool?>? showEditor = null)
    {
        GeometryRole = context is null ? WindowGeometryCatalog.ScriptManager : WindowGeometryCatalog.ScriptPicker;
        _context = context;
        _target = target;
        _catalog = catalog ?? new();
        _showEditor = showEditor ?? ShowModalEditor;
        InitializeComponent();
        if (_context is null)
        {
            OriginalLabel.Text = "Beispielaufnahme";
            Apply.Visibility = Visibility.Collapsed;
            Apply.IsDefault = false;
            Dismiss.Content = "Schließen";
            ManagementActions.IsExpanded = true;
        }
        Reload();
    }

    internal string? ChosenName { get; private set; }

    internal static string? Choose(Window owner, NamingScriptContext context, NamingScriptTarget target)
    {
        var dialog = new NamingScriptCatalogDialog(context, target) { Owner = owner };
        return dialog.ShowDialog() == true ? dialog.ChosenName : null;
    }

    internal static void Manage(Window owner)
    {
        var dialog = new NamingScriptCatalogDialog(null, NamingScriptTarget.MovieFileName) { Owner = owner };
        dialog.ShowDialog();
    }

    private void Reload(string? selectId = null)
    {
        var scripts = _catalog.Load();
        CatalogWarning.Text = scripts.Warning ?? "";
        Scripts.ItemsSource = scripts.Items;
        Scripts.SelectedItem = scripts.Items.FirstOrDefault(script => script.Id == selectId) ?? scripts.Items.First();
        RefreshPreview();
    }

    private void SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Apply is not null) RefreshPreview();
    }

    private void RefreshPreview()
    {
        var script = Selected;
        _validPreview = null;
        Apply.IsEnabled = false;
        Preview.Text = "";
        PreviewError.Text = "";
        Edit.IsEnabled = Delete.IsEnabled = script is { IsBuiltIn: false };
        Duplicate.IsEnabled = script is { IsBuiltIn: false };
        ShowSource.IsEnabled = script is not null;
        CopyExample.Visibility = script is { IsBuiltIn: true } ? Visibility.Visible : Visibility.Collapsed;
        Source.Text = script?.Expression ?? "";
        Description.Text = script is null ? "" :
            (script.IsBuiltIn ? "Mitgeliefertes Beispiel" : "Eigenes Skript") + "\n" + script.Description;

        var previewContext = _context ?? NamingScriptEditorDialog.GetExampleData(script);
        Original.Text = previewContext.OriginalName;
        if (script is null) return;
        try
        {
            Preview.Text = NamingScriptPreview.Render(script, previewContext, _target);
            if (_context is not null)
            {
                _validPreview = Preview.Text;
                Apply.IsEnabled = true;
            }
        }
        catch (Exception error) when (error is NamingScriptException or ArgumentException)
        {
            PreviewError.Text = NamingScriptPreview.Describe(error, script.Expression);
        }
    }

    private void ShowSource_Click(object sender, RoutedEventArgs e)
    {
        var show = Source.Visibility != Visibility.Visible;
        Source.Visibility = show ? Visibility.Visible : Visibility.Collapsed;
        ShowSource.Content = show ? "Skript ausblenden" : "Skript anzeigen";
    }

    private void New_Click(object sender, RoutedEventArgs e) => EditScript(null, duplicate: false);

    private void Edit_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is { IsBuiltIn: false } script) EditScript(script, duplicate: false);
    }

    private void Duplicate_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is { } script) EditScript(script, duplicate: true);
    }

    private void EditScript(NamingScript? script, bool duplicate)
    {
        var editor = new NamingScriptEditorDialog(_catalog, _context, _target, script, duplicate);
        if (_showEditor(editor) == true) Reload(editor.SavedId);
    }

    private bool? ShowModalEditor(NamingScriptEditorDialog editor)
    {
        editor.Owner = this;
        return editor.ShowDialog();
    }

    private void Delete_Click(object sender, RoutedEventArgs e)
    {
        if (Selected is not { IsBuiltIn: false } script ||
            MessageBox.Show(this, $"„{script.Name}“ löschen?", Title, MessageBoxButton.YesNo,
                MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes) return;

        try
        {
            _catalog.Delete(script.Id);
            Reload();
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException or JsonException or ArgumentException)
        {
            CatalogWarning.Text = "Das Skript konnte nicht gelöscht werden. " + error.Message;
        }
    }

    private void Apply_Click(object sender, RoutedEventArgs e)
    {
        if (_validPreview is null) return;
        ChosenName = _validPreview;
        DialogResult = true;
    }
}
