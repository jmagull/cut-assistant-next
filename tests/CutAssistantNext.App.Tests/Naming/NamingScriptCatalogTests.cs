using System.IO;
using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Controls;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Naming;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Core.Naming;
using CutAssistantNext.Cutlists.IO;

namespace CutAssistantNext.App.Tests.Naming;

public sealed class NamingScriptCatalogTests : IDisposable
{
    [Theory]
    [InlineData(1.0)]
    [InlineData(1.25)]
    [InlineData(1.50)]
    public void ScriptCanEntryLabelsFitAtAvailableWorkArea(double dpi) => OnSta(() =>
    {
        var naming = NamingSettings.CreateDefault();
        var context = new NameTemplateContext(Name: "Testfilm");
        var windows = new (Window Dialog, string Button)[]
        {
            (new NamingSettingsDialog(new NamingSettingsViewModel(naming, context)), "ManageNamingScriptsButton"),
            (new CutOutputDialog(new CutOutputViewModel(naming.DefaultNameTemplate, context)), "NamingScriptButton"),
            (new CutlistGenerationDialog(new CutlistGenerationViewModel(new CutlistSettings(), naming, context)),
                "NamingScriptButton")
        };
        foreach (var (dialog, name) in windows)
        {
            try
            {
                var button = Control<Button>(dialog, name);
                button.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                var naturalWidth = button.DesiredSize.Width;
                var layout = Assert.IsAssignableFrom<FrameworkElement>(dialog.Content);
                var available = new Size(1280 / dpi, 720 / dpi);
                layout.Measure(available);
                layout.Arrange(new Rect(available));
                layout.UpdateLayout();
                Assert.True(button.ActualWidth + button.Margin.Left + button.Margin.Right + 0.5 >= naturalWidth,
                    $"{dialog.Title}, Skalierung {dpi:P0}");
                Assert.True(button.ActualHeight > 0);
            }
            finally { dialog.Close(); }
        }
    });

    [Theory]
    [InlineData(1.0)]
    [InlineData(1.25)]
    [InlineData(1.50)]
    public void EditorLayoutKeepsActionsAndHelpAccessibleAtAvailableWorkArea(double dpi) => OnSta(() =>
    {
        var store = new WindowSettingsStore(PathFor("script-layout.json"));
        var editor = new NamingScriptEditorDialog(new NamingScriptCatalog(PathFor("layout-scripts.json")),
            null, NamingScriptTarget.MovieFileName, null, windowSettings: store);
        try
        {
            var layout = Assert.IsAssignableFrom<FrameworkElement>(editor.Content);
            var available = new Size(1920 / dpi, 1040 / dpi);
            layout.Measure(available);
            layout.Arrange(new Rect(available));
            layout.UpdateLayout();
            Assert.Equal("Script-CAN – Namensskript bearbeiten", editor.Title);
            Assert.All(new[] { "ScriptName", "Description", "ScriptTemplate", "LoadTemplate", "Expression",
                "Sample", "TestScript", "Result", "SaveScript", "CancelScript" }, name =>
            {
                var element = Assert.IsAssignableFrom<FrameworkElement>(editor.FindName(name));
                Assert.True(element.ActualWidth > 0 && element.ActualHeight > 0, name);
            });
            var help = Assert.IsType<ScrollViewer>(editor.FindName("LanguageHelp"));
            Assert.True(help.ViewportHeight > 108);
            Assert.InRange(help.ScrollableHeight, 0, 1);

            var compact = new Size(620, 372);
            layout.Measure(compact);
            layout.Arrange(new Rect(compact));
            layout.UpdateLayout();
            var scroll = Assert.IsType<ScrollViewer>(editor.FindName("EditorViewport"));
            Assert.True(scroll.ScrollableHeight > 0);
            var save = Assert.IsType<Button>(editor.FindName("SaveScript"));
            var bounds = save.TransformToAncestor(layout).TransformBounds(new Rect(save.RenderSize));
            Assert.InRange(bounds.Bottom, 1, compact.Height);
        }
        finally { editor.Close(); }
    });

    [Theory]
    [InlineData("Speichern", true)]
    [InlineData("Abbrechen", false)]
    [InlineData("Fensterkreuz", false)]
    public void ClosingEditorPersistsPlacementAndSplitterIndependentlyOfScriptSave(string closeVia, bool maximize) => OnSta(() =>
    {
        var scriptsFile = PathFor("close-scripts.json");
        var catalog = new NamingScriptCatalog(scriptsFile);
        var store = new WindowSettingsStore(PathFor("close-window.json"));
        var editor = new NamingScriptEditorDialog(catalog, null, NamingScriptTarget.MovieFileName, null, windowSettings: store)
        {
            ShowActivated = false
        };
        System.Windows.Threading.DispatcherOperation? closing = null;
        editor.Loaded += (_, _) => closing = editor.Dispatcher.InvokeAsync(() =>
        {
            try
            {
                editor.Width = 760;
                editor.Height = 540;
                var expression = Assert.IsType<RowDefinition>(editor.FindName("ExpressionRow"));
                var help = Assert.IsType<RowDefinition>(editor.FindName("HelpRow"));
                expression.Height = new GridLength(0.31, GridUnitType.Star);
                help.Height = new GridLength(0.69, GridUnitType.Star);
                if (maximize) editor.WindowState = WindowState.Maximized;
                if (closeVia == "Speichern")
                {
                    Assert.IsType<TextBox>(editor.FindName("ScriptName")).Text = "Fenstertest";
                    Assert.IsType<TextBox>(editor.FindName("Expression")).Text = "Name";
                    Assert.IsType<Button>(editor.FindName("SaveScript")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                }
                else if (closeVia == "Abbrechen")
                {
                    Assert.True(Assert.IsType<Button>(editor.FindName("CancelScript")).IsCancel);
                    editor.DialogResult = false;
                }
            }
            finally { if (editor.IsVisible) editor.Close(); }
        });
        editor.ShowDialog();
        Assert.NotNull(closing);
        closing.Task.GetAwaiter().GetResult();
        var recorded = Assert.IsType<WindowSettings>(store.Load());
        Assert.Equal(maximize, recorded.IsMaximized);
        Assert.NotNull(recorded.Left);
        Assert.NotNull(recorded.Top);
        Assert.True(recorded.Width > 0 && recorded.Height > 0);
        Assert.Equal(0.31, recorded.ScriptExpressionFraction!.Value, 5);
        Assert.Equal(closeVia == "Speichern", File.Exists(scriptsFile));
        var reopened = new NamingScriptEditorDialog(catalog, null, NamingScriptTarget.MovieFileName, null,
            windowSettings: store);
        try { Assert.Equal(0.31, Assert.IsType<RowDefinition>(reopened.FindName("ExpressionRow")).Height.Value, 5); }
        finally { reopened.Close(); }
    });

    private readonly string _folder = Directory.CreateTempSubdirectory("can-scripts-").FullName;
    private string PathFor(string name) => Path.Combine(_folder, name);

    private static NamingScriptContext Film => new(
        "Wetterfee_sucht_Weihnachtswunder_26.11.17_20-15_swiss1_105_TVOON_DE.HD.mp4",
        "Wetterfee sucht Weihnachtswunder", null, null, null, null, "2024", new(2026, 11, 17), "20:15", "Swiss1", null);

    private static NamingScriptContext Series => NamingScriptContext.From(NameTemplateContextFactory.Create(
        "NCIS__Sydney__Breathless_S02E07_26.11.03_22-15_sat1_55_TVOON_DE.HQ.mp4"));

    [Theory]
    [InlineData(0, "Wetterfee sucht Weihnachtswunder (2024)")]
    [InlineData(1, "Wetterfee sucht Weihnachtswunder [17.11.2026]")]
    [InlineData(2, "Blade Runner (1982) - Final Cut")]
    [InlineData(3, "NCIS Sydney S02E07")]
    [InlineData(4, "NCIS Sydney S02E07 - Breathless")]
    [InlineData(5, "NCIS Sydney 02x07 - Breathless")]
    public void ProvidesAllSixExamplesForMovieAndCutlistPreview(int index, string name)
    {
        var context = index switch
        {
            2 => Film with { Name = "Blade Runner", ReleaseYear = "1982", Edition = "Final Cut" },
            >= 3 => Series,
            _ => Film
        };
        var script = NamingScriptCatalog.Examples[index];
        Assert.Equal(name + ".mp4", NamingScriptPreview.Render(script, context, NamingScriptTarget.MovieFileName));
        Assert.Equal(name, NamingScriptPreview.Render(script, context, NamingScriptTarget.CutlistMovieName));
    }

    [Theory]
    [InlineData("\"CON\"")]
    [InlineData("\"foo/bar\"")]
    [InlineData("\"foo\\\\bar\"")]
    [InlineData("\"Punkt.\"")]
    [InlineData("\"\"")]
    public void UsesExistingValidationForBothKindsOfNames(string expression)
    {
        var script = Script("Test", expression);
        Assert.Throws<ArgumentException>(() => NamingScriptPreview.Render(script, Film, NamingScriptTarget.MovieFileName));
        Assert.Throws<ArgumentException>(() => NamingScriptPreview.Render(script, Film, NamingScriptTarget.CutlistMovieName));
    }

    [Fact]
    public void SavesReloadsEditsDuplicatesAndDeletesOwnScriptsWithoutChangingTheClassicTemplate()
    {
        var settings = PathFor("naming-settings.json");
        File.WriteAllText(settings, """{"DefaultNameTemplate":"%Name%"}""");
        var scriptFile = PathFor("naming-scripts.json");
        var first = new NamingScriptCatalog(scriptFile);
        var own = Script("Ältere Vorlage", """join(" – ", Name, "Überraschung")""");
        first.Save(own);
        var restarted = new NamingScriptCatalog(scriptFile);
        Assert.Contains(own, restarted.Load().Items);
        var duplicate = own with { Id = Guid.NewGuid().ToString("N"), Name = "Kopie" };
        restarted.Save(duplicate);
        restarted.Save(own with { Name = "Geändert" });
        first.Delete(duplicate.Id);
        var stored = Assert.Single(new NamingScriptCatalog(scriptFile).Load().Items, item => !item.IsBuiltIn);
        Assert.Equal("Geändert", stored.Name);
        Assert.Equal("Wetterfee sucht Weihnachtswunder – Überraschung.mp4",
            NamingScriptPreview.Render(stored, Film, NamingScriptTarget.MovieFileName));
        Assert.Equal("""{"DefaultNameTemplate":"%Name%"}""", File.ReadAllText(settings));
        Assert.Empty(Directory.GetFiles(_folder, "*.tmp"));
        Assert.Throws<ArgumentException>(() => first.Delete(NamingScriptCatalog.Examples[0].Id));
    }

    [Theory]
    [InlineData("{ kaputt")]
    [InlineData("""{"Version":99,"Scripts":[]}""")]
    [InlineData("""{"Version":1,"Scripts":[null]}""")]
    public void UnreadableStoreKeepsExamplesAndProtectsExistingData(string content)
    {
        var file = PathFor("naming-scripts.json");
        File.WriteAllText(file, content);
        var catalog = new NamingScriptCatalog(file);
        var result = catalog.Load();
        Assert.Equal(6, result.Items.Count);
        Assert.NotNull(result.Warning);
        Assert.Throws<System.Text.Json.JsonException>(() => catalog.Save(Script("Test", "Name")));
        Assert.Equal(content, File.ReadAllText(file));
        Assert.Empty(Directory.GetFiles(_folder, "*.tmp"));
    }

    [Fact]
    public void CatalogOpensWithReloadedScriptsAndPreviewForAllDialogWorkflows()
    {
        var file = PathFor("naming-scripts.json");
        var custom = Script("Eigenes Skript", """Name + " – ÄÖÜ" """);
        OnSta(() =>
        {
            var settingsModel = new NamingSettingsViewModel(NamingSettings.CreateDefault(),
                new NameTemplateContext(Name: "Klassischer Titel"));
            var template = settingsModel.DefaultNameTemplate;
            var preview = settingsModel.Preview;
            NamingScript? saved = null;
            var settings = new NamingSettingsDialog(settingsModel, owner =>
            {
                Assert.IsType<NamingSettingsDialog>(owner);
                saved = SaveThroughManager(file, custom);
            });
            Assert.Equal("Namensmaske", settings.Title);
            Assert.Equal("Script-CAN öffnen …", Control<Button>(settings, "ManageNamingScriptsButton").Content);
            Click(settings, "ManageNamingScriptsButton");
            custom = Assert.IsType<NamingScript>(saved);
            Assert.Equal(template, settingsModel.DefaultNameTemplate);
            Assert.Equal(preview, settingsModel.Preview);
            settings.Close();
            foreach (var title in new[] { "Schneiden mit MP4Box", "Schneiden mit otr-can" })
            {
                var input = new NameTemplateContext(Name: "Mein Film", OriginalName: "aufnahme.mp4");
                var vm = new CutOutputViewModel("%Name%", input) { OutputMovieName = "Manuell.mp4" };
                var confirm = false;
                var dialog = new CutOutputDialog(vm, new WindowSettingsStore(PathFor("window.json")),
                    (_, context, target) =>
                    {
                        Assert.Equal(NamingScriptTarget.MovieFileName, target);
                        return InspectCatalog(context, target, "Mein Film – ÄÖÜ.mp4", file, custom, confirm);
                    }) { Title = title };
                ClickScriptButton(dialog);
                Assert.Equal("Manuell.mp4", vm.OutputMovieName);
                confirm = true;
                ClickScriptButton(dialog);
                Assert.Equal("Mein Film – ÄÖÜ.mp4", vm.OutputMovieName);
                vm.OutputMovieName = "Nachbearbeitung.mp4";
                Assert.Equal("Nachbearbeitung.mp4", vm.CreateNamingState().OutputMovieName);
                vm.GenerateSuggestedMovieName();
                Assert.Equal("Mein Film", vm.OutputMovieName);
                dialog.Close();
            }

            var cutlist = new CutlistGenerationViewModel(new CutlistSettings(), NamingSettings.CreateDefault(),
                new NameTemplateContext(Name: "Mein Film", OriginalName: "aufnahme.mp4"));
            cutlist.SuggestedMovieName = "Manuelle Cutlist";
            var apply = false;
            var cutlistDialog = new CutlistGenerationDialog(cutlist, new WindowSettingsStore(PathFor("window.json")),
                (_, context, target) =>
                {
                    Assert.Equal(NamingScriptTarget.CutlistMovieName, target);
                    return InspectCatalog(context, target, "Mein Film – ÄÖÜ", file, custom, apply);
                });
            ClickScriptButton(cutlistDialog);
            Assert.Equal("Manuelle Cutlist", cutlist.SuggestedMovieName);
            apply = true;
            ClickScriptButton(cutlistDialog);
            Assert.Equal("Mein Film – ÄÖÜ", cutlist.SuggestedMovieName);
            cutlist.SuggestedMovieName = "Nachbearbeitete Cutlist";
            Assert.Equal("Nachbearbeitete Cutlist", cutlist.CreateNamingState().SuggestedMovieName);
            cutlistDialog.Close();
        });
    }

    private static NamingScript SaveThroughManager(string file, NamingScript custom)
    {
        var builtIn = NamingScriptCatalog.Examples[4];
        var catalog = new NamingScriptCatalog(file);
        var manager = new NamingScriptCatalogDialog(null, NamingScriptTarget.MovieFileName, catalog, editor =>
        {
            var expression = Control<TextBox>(editor, "Expression");
            Assert.Equal(builtIn.Expression, expression.Text);
            Assert.False(expression.IsReadOnly);
            Assert.Equal("NCIS Sydney S02E07 - Breathless.mp4", Control<TextBox>(editor, "Result").Text);
            Assert.Contains("Season = 2", Control<TextBox>(editor, "SampleValues").Text);
            Assert.Contains("EpisodeTitle = Breathless", Control<TextBox>(editor, "SampleValues").Text);

            expression.Text = "system(\"test\")";
            Assert.Empty(Control<TextBox>(editor, "Result").Text);
            Click(editor, "TestScript");
            Assert.Contains("Zeile 1", Control<TextBlock>(editor, "ErrorText").Text);
            Assert.False(editor.TrySave());
            Assert.False(File.Exists(file));

            expression.Text = builtIn.Expression.Replace(" - ", " _ ", StringComparison.Ordinal);
            Click(editor, "TestScript");
            Assert.Equal("NCIS Sydney S02E07 _ Breathless.mp4", Control<TextBox>(editor, "Result").Text);
            Assert.Empty(Control<TextBlock>(editor, "ErrorText").Text);

            Control<TextBox>(editor, "ScriptName").Text = custom.Name;
            Control<TextBox>(editor, "Description").Text = custom.Description;
            expression.Text = custom.Expression;
            Assert.True(editor.TrySave());
            Assert.NotEqual(builtIn.Id, editor.SavedId);
            editor.Close();
            return true;
        });

        Assert.Equal("Script-CAN – Skriptkatalog", manager.Title);
        Assert.Equal("Script-CAN – Skriptverwaltung", Control<Expander>(manager, "ManagementActions").Header);
        Assert.Equal(Visibility.Collapsed, Control<Button>(manager, "Apply").Visibility);
        var list = Control<ListBox>(manager, "Scripts");
        list.SelectedItem = builtIn;
        Assert.Equal("NCIS Sydney S02E07 - Breathless.mp4", Control<TextBox>(manager, "Preview").Text);
        var source = Control<TextBox>(manager, "Source");
        Assert.Equal(Visibility.Collapsed, source.Visibility);
        Click(manager, "ShowSource");
        Assert.Equal(Visibility.Visible, source.Visibility);
        Assert.True(source.IsReadOnly);
        Assert.Equal(builtIn.Expression, source.Text);
        Assert.Equal(Visibility.Visible, Control<Button>(manager, "CopyExample").Visibility);
        Click(manager, "CopyExample");

        var restarted = new NamingScriptCatalog(file).Load().Items;
        var saved = Assert.Single(restarted, item => !item.IsBuiltIn);
        Assert.Equal(custom.Name, saved.Name);
        Assert.Equal(custom.Expression.Trim(), saved.Expression.Trim());
        Assert.Equal(saved, list.SelectedItem);
        Assert.Equal(builtIn, Assert.Single(restarted, script => script.Id == builtIn.Id));
        list.SelectedItem = builtIn;
        Assert.Equal(builtIn.Expression, source.Text);
        Assert.Equal("NCIS Sydney S02E07 - Breathless.mp4", Control<TextBox>(manager, "Preview").Text);
        manager.Close();
        return saved;
    }

    [Theory]
    [InlineData(0, "Wetterfee sucht Weihnachtswunder (2024).mp4")]
    [InlineData(1, "Wetterfee sucht Weihnachtswunder [17.11.2026].mp4")]
    [InlineData(2, "Blade Runner (1982) - Final Cut.mp4")]
    [InlineData(3, "NCIS Sydney S02E07.mp4")]
    [InlineData(4, "NCIS Sydney S02E07 - Breathless.mp4")]
    [InlineData(5, "NCIS Sydney 02x07 - Breathless.mp4")]
    public void EmptyEditorLoadsAndTestsEveryIncludedTemplateOnMatchingExampleData(int index, string expected)
    {
        var file = PathFor("naming-scripts.json");
        OnSta(() =>
        {
            var editor = new NamingScriptEditorDialog(new NamingScriptCatalog(file), null, NamingScriptTarget.MovieFileName, null);
            var chooser = Control<ComboBox>(editor, "ScriptTemplate");
            Assert.Equal(6, chooser.Items.Count);
            Assert.Equal(3, Control<ComboBox>(editor, "Sample").Items.Count);
            var expression = Control<TextBox>(editor, "Expression");
            Assert.Empty(expression.Text);
            chooser.SelectedIndex = index;
            Assert.Empty(expression.Text);
            Click(editor, "LoadTemplate");
            Assert.Equal(NamingScriptCatalog.Examples[index].Expression, expression.Text);
            Assert.Equal(expected, Control<TextBox>(editor, "Result").Text);
            Assert.False(File.Exists(file));
            editor.Close();
        });
    }

    private static T Control<T>(Window window, string name) where T : FrameworkElement =>
        Assert.IsType<T>(window.FindName(name));

    private static void Click(Window window, string name) =>
        Control<Button>(window, name).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));

    private static void ClickScriptButton(Window window)
    {
        var button = Control<Button>(window, "NamingScriptButton");
        Assert.Equal("Script-CAN – Skript auswählen …", button.Content);
        Assert.Contains("Script-CAN", Assert.IsType<string>(button.ToolTip));
        button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    }

    [Fact]
    public void SavesCutlistWithScriptMetadataAndOriginalTechnicalFileName()
    {
        var original = PathFor(Film.OriginalName);
        File.WriteAllText(original, "Original");
        var model = new CutlistGenerationViewModel(new CutlistSettings { DefaultAuthor = "Tester" }, NamingSettings.CreateDefault(),
            NameTemplateContextFactory.Create(Film.OriginalName)) { SelectedRating = 4 };
        var name = NamingScriptPreview.Render(NamingScriptCatalog.Examples[0], Film, NamingScriptTarget.CutlistMovieName);
        model.ApplyNamingScriptName(name);
        var plan = new CutPlan(TimeSpan.FromSeconds(60));
        plan.Add(new RemoveSegment(TimeSpan.FromSeconds(10), TimeSpan.FromSeconds(20)));
        var analysis = new MediaAnalysisResult("mp4", "mp4", 123456, TimeSpan.FromSeconds(60),
            [new VideoStreamInfo(0, "h264", null, 720, 576, null, null, 25, null)], []);
        var document = model.CreateDocument(plan, Film.OriginalName, "1.0.3", analysis);
        var target = CutlistOutputTargetResolver.Resolve(_folder, original);
        CutlistFileWriter.WriteSafely(target.FilePath, document);

        Assert.Equal(Film.OriginalName + ".cutlist", Path.GetFileName(target.FilePath));
        Assert.Equal(Film.OriginalName, document.General.ApplyToFile);
        Assert.Equal("Wetterfee sucht Weihnachtswunder (2024)", document.Info.SuggestedMovieName);
        Assert.Equal(CutlistFileWriter.CreateBytes(document), File.ReadAllBytes(target.FilePath));
        Assert.Equal("Original", File.ReadAllText(original));
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task RequestedNameSurvivesScriptChangesAndExistingTargetStillNeedsDecision(bool useOtrCan)
    {
        var original = PathFor("aufnahme.mp4");
        File.WriteAllText(original, "Original");
        var catalog = new NamingScriptCatalog(PathFor("naming-scripts.json"));
        var script = Script("Vorlage", "Name");
        catalog.Save(script);
        var name = NamingScriptPreview.Render(script, Film, NamingScriptTarget.MovieFileName);
        var destination = MovieOutputTargetResolver.Resolve(_folder, name, original);
        var request = new CutRequest(original, destination.FilePath, [new KeepSegment(TimeSpan.Zero, TimeSpan.FromSeconds(2))]);
        var job = new BatchCutJob(useOtrCan ? CutEngineKind.OtrCan : CutEngineKind.Mp4Box, request);
        catalog.Save(script with { Expression = "\"Neuer Name\"" });
        Assert.Equal("Wetterfee sucht Weihnachtswunder.mp4", Path.GetFileName(job.Request.OutputFilePath));
        File.WriteAllText(destination.FilePath, "Schon vorhanden");
        Assert.True(MovieOutputTargetResolver.Resolve(_folder, name, original).Exists);
        var queue = new SerialBatchCutQueue((_, _) => throw new InvalidOperationException("Ein vorhandenes Ziel darf den Motor nicht starten."));
        var outcome = Assert.Single(await queue.RunAsync([job]));
        Assert.Equal(BatchCutStatus.DecisionRequired, outcome.Status);
        Assert.Equal("Schon vorhanden", File.ReadAllText(destination.FilePath));
    }

    private static string? InspectCatalog(NamingScriptContext context, NamingScriptTarget target, string expectation,
        string file, NamingScript custom, bool confirm)
    {
        var dialog = new NamingScriptCatalogDialog(context, target, new NamingScriptCatalog(file));
        var scripts = Assert.IsType<ListBox>(dialog.FindName("Scripts"));
        scripts.SelectedItem = custom;
        Assert.Equal(expectation, Assert.IsType<TextBox>(dialog.FindName("Preview")).Text);
        Assert.True(Assert.IsType<Button>(dialog.FindName("Apply")).IsEnabled);
        dialog.Close();
        return confirm ? expectation : null;
    }

    private static NamingScript Script(string name, string expression) =>
        new(Guid.NewGuid().ToString("N"), name, "", NamingScriptInterpreter.LanguageVersion, expression);

    private static void OnSta(Action run)
    {
        ExceptionDispatchInfo? failure = null;
        var thread = new Thread(() =>
        {
            try { run(); }
            catch (Exception error) { failure = ExceptionDispatchInfo.Capture(error); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(20)));
        failure?.Throw();
    }

    public void Dispose() => Directory.Delete(_folder, recursive: true);
}
