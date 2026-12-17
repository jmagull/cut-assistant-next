using System.Globalization;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using CutAssistantNext.App.Naming;
using CutAssistantNext.App.Settings;
using CutAssistantNext.Core.Naming;

namespace CutAssistantNext.App.Dialogs;

public partial class NamingScriptEditorDialog : GeometryWindow
{
    private sealed record SampleData(string Label, NamingScriptContext Context);

    private static readonly SampleData[] Examples =
    [
        new("Film – Wetterfee sucht Weihnachtswunder",
            new("Wetterfee_sucht_Weihnachtswunder_26.11.17_20-15_swiss1_105_TVOON_DE.HD.mp4",
                "Wetterfee sucht Weihnachtswunder", null, null, null, null, "2024", new(2026, 11, 17), "20:15", "Swiss1", null)),
        new("Film mit Edition – Blade Runner",
            new("Blade_Runner_26.11.17_22-00_swiss1_125_TVOON_DE.HD.mp4",
                "Blade Runner", null, null, null, null, "1982", new(2026, 11, 17), "22:00", "Swiss1", "Final Cut")),
        new("Serie – NCIS Sydney",
            new("NCIS__Sydney__Breathless_S02E07_26.11.03_22-15_sat1_55_TVOON_DE.HQ.mp4",
                "NCIS Sydney", "NCIS Sydney", "2", "7", "Breathless", null, new(2026, 11, 3), "22:15", "Sat.1", null))
    ];

    private readonly NamingScriptCatalog _catalog;
    private readonly NamingScriptTarget _target;
    private readonly string _id;

    internal NamingScriptEditorDialog(NamingScriptCatalog catalog, NamingScriptContext? context,
        NamingScriptTarget target, NamingScript? script, bool duplicate = false, WindowSettingsStore? windowSettings = null)
    {
        _catalog = catalog;
        _target = target;
        var copy = duplicate || script is { IsBuiltIn: true };
        _id = copy || script is null ? Guid.NewGuid().ToString("N") : script.Id;
        InitializeComponent();
        CustomGeometryStore = windowSettings;
        var fraction = GeometryStore.Load()?.ScriptExpressionFraction;
        if (fraction is > 0 and < 1)
        {
            ExpressionRow.Height = new GridLength(fraction.Value, GridUnitType.Star);
            HelpRow.Height = new GridLength(1 - fraction.Value, GridUnitType.Star);
        }
        ScriptName.Text = copy && script is not null ? script.Name + " (Kopie)" : script?.Name ?? "";
        Description.Text = script?.Description ?? "";
        Expression.Text = script?.Expression ?? "";
        ScriptTemplate.ItemsSource = NamingScriptCatalog.Examples;

        SampleData[] testData = context is null ? Examples : [new("Aktuelle Aufnahme", context), .. Examples];
        Sample.ItemsSource = testData;
        Sample.SelectedItem = context is null ? ExampleFor(script) : testData[0];
        if (script is not null) TestScriptExpression();
    }

    private protected override WindowSettings SupplementGeometry(WindowSettings geometry) =>
        geometry with { ScriptExpressionFraction = ExpressionRow.Height.Value / (ExpressionRow.Height.Value + HelpRow.Height.Value) };

    internal string? SavedId { get; private set; }

    internal static NamingScriptContext GetExampleData(NamingScript? script) => ExampleFor(script).Context;

    private static SampleData ExampleFor(NamingScript? script) => script?.Id switch
    {
        "builtin-movie-year" or "builtin-movie-date" => Examples[0],
        "builtin-movie-edition" => Examples[1],
        _ => Examples[2]
    };

    private NamingScript GetScript() =>
        new(_id, ScriptName.Text.Trim(), Description.Text.Trim(), NamingScriptInterpreter.LanguageVersion, Expression.Text);

    private void ScriptTemplate_SelectionChanged(object sender, SelectionChangedEventArgs e) =>
        LoadTemplate.IsEnabled = ScriptTemplate.SelectedItem is NamingScript;

    private void LoadTemplate_Click(object sender, RoutedEventArgs e)
    {
        if (ScriptTemplate.SelectedItem is not NamingScript script) return;
        Expression.Text = script.Expression;
        Sample.SelectedItem = ExampleFor(script);
        TestScriptExpression();
        Expression.Focus();
    }

    private void Sample_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (Sample.SelectedItem is not SampleData data) return;
        var context = data.Context;
        SampleValues.Text = string.Join(Environment.NewLine,
        [
            DisplayValue("OriginalName", context.OriginalName), DisplayValue("Name", context.Name),
            DisplayValue("Series", context.Series), DisplayValue("Season", context.Season),
            DisplayValue("Episode", context.Episode), DisplayValue("EpisodeTitle", context.EpisodeTitle),
            DisplayValue("ReleaseYear", context.ReleaseYear), DisplayValue("Edition", context.Edition),
            DisplayValue("AirDate", context.AirDate?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)),
            DisplayValue("AirTime", context.AirTime), DisplayValue("Sender", context.Sender)
        ]);
        ClearTestResult();
    }

    private static string DisplayValue(string field, string? value) =>
        $"{field} = {(string.IsNullOrWhiteSpace(value) ? "—" : value)}";

    private void Expression_TextChanged(object sender, TextChangedEventArgs e)
    {
        if (Result is not null) ClearTestResult();
    }

    private void ClearTestResult()
    {
        ErrorText.Text = "";
        Result.Text = "";
    }

    private void Test_Click(object sender, RoutedEventArgs e) => TestScriptExpression();

    private void TestScriptExpression()
    {
        if (Sample.SelectedItem is not SampleData data) return;
        ClearTestResult();
        try
        {
            Result.Text = NamingScriptPreview.Render(GetScript(), data.Context, _target);
        }
        catch (Exception error) when (error is NamingScriptException or ArgumentException)
        {
            ErrorText.Text = NamingScriptPreview.Describe(error, Expression.Text);
        }
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        if (TrySave()) DialogResult = true;
    }

    internal bool TrySave()
    {
        ErrorText.Text = "";
        try
        {
            _catalog.Save(GetScript());
            SavedId = _id;
            return true;
        }
        catch (Exception error) when (error is NamingScriptException or ArgumentException or IOException or UnauthorizedAccessException or JsonException)
        {
            ErrorText.Text = NamingScriptPreview.Describe(error, Expression.Text);
            return false;
        }
    }
}
