using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Input;
using System.Windows.Threading;
using System.Runtime.ExceptionServices;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Naming;

namespace CutAssistantNext.App.Tests;

[Collection("WpfUi")]
public sealed class CutlistDynamicSettingsTests
{
    [Fact]
    public void EditableExamplesMigrateLegacyEmptyProfilesButNeverReplaceExistingOrExplicitlyClearedFavorites()
    {
        // Old JSON could contain an empty Favorites array even when no author was ever entered.
        var legacyEmpty = System.Text.Json.JsonSerializer.Deserialize<CutlistSettings>("""{"FavoriteAuthors":[]}""")!;
        var editor = new CutlistSettingsViewModel(legacyEmpty);
        Assert.Equal(new[] { "Yoda", "LukeSkywalker", "ObiWan" }, editor.FavoriteAuthors.Select(row => row.Text));
        Assert.Empty(legacyEmpty.GetFavoriteAuthors());
        editor.FavoriteAuthors[0].Text = "witty";
        var saved = editor.CreateSettings();
        Assert.True(saved.FavoriteAuthorsInitialized);
        Assert.Equal(new[] { "witty", "LukeSkywalker", "ObiWan" }, saved.GetFavoriteAuthors());
        var individual = new CutlistSettings { FavoriteAuthors = ["Ralf", "witty"] };
        Assert.Equal(individual.FavoriteAuthors, new CutlistSettingsViewModel(individual).FavoriteAuthors.Select(row => row.Text));
        editor.FavoriteAuthors.Clear();
        var cleared = System.Text.Json.JsonSerializer.Deserialize<CutlistSettings>(
            System.Text.Json.JsonSerializer.Serialize(editor.CreateSettings()))!;
        Assert.True(cleared.FavoriteAuthorsInitialized);
        Assert.Empty(new CutlistSettingsViewModel(cleared).FavoriteAuthors);
    }

    [Fact]
    public void MoveSlotsRespectIdentityRejectCrossListAndPersistBothOrders()
    {
        var model = new CutlistSettingsViewModel(new CutlistSettings
        {
            QuickTexts = ["one", "two", "one", "four"], QuickText6 = null,
            FavoriteAuthors = ["Ralf", "witty", "Yoda"]
        });
        var quick = model.QuickTexts;
        var authors = model.FavoriteAuthors;
        var duplicate = quick[2];
        Assert.True(model.TryMoveRow(quick, quick, duplicate, 0));
        Assert.Same(duplicate, quick[0]);
        Assert.True(model.TryMoveRow(quick, quick, quick[1], quick.Count));
        Assert.Equal(new[] { "one", "two", "four", "one" }, quick.Select(row => row.Text));
        Assert.True(model.TryMoveRow(authors, authors, authors[2], 0));
        Assert.True(model.TryMoveRow(authors, authors, authors[1], authors.Count));
        Assert.Equal(new[] { "Yoda", "witty", "Ralf" }, authors.Select(row => row.Text));
        Assert.False(model.TryMoveRow(quick, authors, duplicate, 1));
        Assert.False(model.TryMoveRow(quick, quick, duplicate, -1));
        Assert.False(model.TryMoveRow(quick, quick, duplicate, quick.Count + 1));
        Assert.False(model.TryMoveRow(quick, quick, duplicate, 1));
        Assert.False(model.TryMoveRow(quick, quick, new("one"), 2));
        var settings = System.Text.Json.JsonSerializer.Deserialize<CutlistSettings>(
            System.Text.Json.JsonSerializer.Serialize(model.CreateSettings()))!;
        var reopened = new CutlistSettingsViewModel(settings);
        Assert.Equal(quick.Select(row => row.Text), reopened.QuickTexts.Select(row => row.Text));
        Assert.Equal(authors.Select(row => row.Text), reopened.FavoriteAuthors.Select(row => row.Text));
        var generation = new CutlistGenerationViewModel(settings, NamingSettings.CreateDefault(), new NameTemplateContext(Name: "Testfilm"));
        Assert.Equal(quick.Select(row => row.Text), generation.QuickTexts);
    }

    [Fact]
    public void DynamicListsPersistWithoutDefaultsResurrectingAfterExplicitRemoval()
    {
        var path = Path.Combine(Path.GetTempPath(), $"can-dynamic-{Guid.NewGuid():N}.json");
        try
        {
            var store = new CutlistSettingsStore(path);
            store.Save(new CutlistSettings
            {
                QuickTexts = ["one", "two", "three", "four", "five"],
                QuickText6 = "six",
                DefaultAuthor = "Ralf",
                FileSizeLoad = CutlistFileSizeLoadPreference.LoadDirectly
            });
            var model = new CutlistSettingsViewModel(store.Load()!);
            Assert.Equal(new[] { "Yoda", "LukeSkywalker", "ObiWan" }, model.FavoriteAuthors.Select(row => row.Text));
            Assert.Empty(store.Load()!.GetFavoriteAuthors()); // No implicit persistence.
            Assert.Equal(new[] { "Yoda", "LukeSkywalker", "ObiWan" }, model.CreateSettings().GetFavoriteAuthors());
            Assert.Equal(new[] { "one", "two", "three", "four", "five", "six" }, model.QuickTexts.Select(row => row.Text));
            model.QuickTexts.RemoveAt(5);
            for (int i = 0; i < 12; i++) model.QuickTexts.Add(new($"snip {i}"));
            model.QuickTexts.Add(new(" "));
            model.FavoriteAuthors[0].Text = " Ralf ";
            model.FavoriteAuthors[1].Text = "RALF";
            model.FavoriteAuthors[2].Text = " ";
            for (int i = 0; i < 12; i++) model.FavoriteAuthors.Add(new($"Author{i}"));
            model.FavoriteAuthors.RemoveAt(3);
            store.Save(model.CreateSettings());
            var loaded = store.Load()!;
            Assert.Equal(17, loaded.GetQuickTexts().Count);
            Assert.Equal(model.QuickTexts.Where(row => !string.IsNullOrWhiteSpace(row.Text)).Select(row => row.Text), loaded.GetQuickTexts());
            Assert.DoesNotContain("six", loaded.GetQuickTexts());
            Assert.Null(loaded.QuickText6);
            Assert.Equal(12, loaded.GetFavoriteAuthors().Count);
            Assert.Equal("Ralf", loaded.GetFavoriteAuthors()[0]);
            Assert.Equal("Ralf", loaded.DefaultAuthor);
            Assert.Equal(CutlistFileSizeLoadPreference.LoadDirectly, loaded.FileSizeLoad);
            var reopened = new CutlistSettingsViewModel(loaded);
            reopened.QuickTexts.Clear();
            reopened.FavoriteAuthors.Clear();
            store.Save(reopened.CreateSettings());
            Assert.Empty(store.Load()!.GetQuickTexts());
            Assert.Empty(store.Load()!.GetFavoriteAuthors());
        }
        finally { File.Delete(path); }
    }

    [Fact]
    public void ActualSettingsButtonsAddRemoveRowsAndGenerationWrapsAndAppends() => Sta(() =>
    {
        var root = Path.Combine(Path.GetTempPath(), $"can-dynamic-ui-{Guid.NewGuid():N}");
        Directory.CreateDirectory(root);
        try
        {
            var geometry = new WindowSettingsStore(Path.Combine(root, "geometry.json"));
            var model = new CutlistSettingsViewModel(CutlistSettings.CreateDefault());
            var settings = new CutlistSettingsDialog(model) { ShowInTaskbar = false };
            typeof(GeometryWindow).GetProperty("CustomGeometryStore", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic)!
                .SetValue(settings, geometry);
            settings.Show();
            try
            {
                settings.UpdateLayout();
                var plus = (Button)settings.FindName("AddQuickTextButton");
                for (int i = 0; i < 5; i++) plus.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                settings.UpdateLayout();
                Assert.Equal(11, model.QuickTexts.Count);
                var favoritePlus = (Button)settings.FindName("AddFavoriteAuthorButton");
                favoritePlus.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Equal(4, model.FavoriteAuthors.Count);
                settings.UpdateLayout();
                var authors = (ItemsControl)settings.FindName("FavoriteAuthorRows");
                var first = authors.ItemContainerGenerator.ContainerFromIndex(0);
                var input = Descendants<TextBox>(first).Single();
                Assert.Equal("Yoda", input.Text);
                input.Text = "Ralf";
                Assert.Equal("Ralf", model.FavoriteAuthors[0].Text);
                Descendants<Button>(authors.ItemContainerGenerator.ContainerFromIndex(3)).Single()
                    .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Equal(3, model.FavoriteAuthors.Count);
                for (int i = 6; i < model.QuickTexts.Count; i++)
                    model.QuickTexts[i].Text = $"Additional comment {i} with extra words";
                var snippets = (ItemsControl)settings.FindName("QuickTextRows");
                Assert.Contains(Descendants<TextBlock>(settings), text =>
                    text.Text == "Die vorgegebenen Namen sind Beispiele und können durch eigene Lieblingsautoren ersetzt werden.");
                Assert.Contains(Descendants<TextBlock>(settings), text =>
                    text.Text == "Favorisierte Autoren werden bei lokalen und Server-Cutlists grün und fett hervorgehoben.");
                foreach (var list in new[] { snippets, authors })
                {
                    Assert.True(list.AllowDrop);
                    settings.UpdateLayout();
                    for (int i = 0; i < list.Items.Count; i++)
                    {
                        var presenter = Assert.IsType<ContentPresenter>(list.ItemContainerGenerator.ContainerFromIndex(i));
                        var grip = Assert.IsType<Border>(presenter.ContentTemplate.FindName("DragGrip", presenter));
                        Assert.Equal(Cursors.SizeAll, grip.Cursor);
                        Assert.Equal("⠿", Assert.IsType<TextBlock>(grip.Child).Text);
                        Assert.Equal(Visibility.Collapsed,
                            Assert.IsType<Border>(presenter.ContentTemplate.FindName("InsertionMark", presenter)).Visibility);
                    }
                    var firstRow = Assert.IsType<ContentPresenter>(list.ItemContainerGenerator.ContainerFromIndex(0));
                    var lastRow = Assert.IsType<ContentPresenter>(list.ItemContainerGenerator.ContainerFromIndex(list.Items.Count - 1));
                    var firstMark = Assert.IsType<Border>(firstRow.ContentTemplate.FindName("InsertionMark", firstRow));
                    var lastMark = Assert.IsType<Border>(lastRow.ContentTemplate.FindName("InsertionMark", lastRow));
                    Assert.Equal(0, CutlistSettingsDialog.FindDropSlot(list, 0));
                    Assert.Equal(list.Items.Count, CutlistSettingsDialog.FindDropSlot(list, list.ActualHeight));
                    settings.ShowInsertionMark(list, 0);
                    Assert.Equal(Visibility.Visible, firstMark.Visibility);
                    Assert.Equal(VerticalAlignment.Top, firstMark.VerticalAlignment);
                    settings.ShowInsertionMark(list, list.Items.Count);
                    Assert.Equal(Visibility.Collapsed, firstMark.Visibility);
                    Assert.Equal(Visibility.Visible, lastMark.Visibility);
                    Assert.Equal(VerticalAlignment.Bottom, lastMark.VerticalAlignment);
                    settings.ClearInsertionMark();
                    Assert.Equal(Visibility.Collapsed, lastMark.Visibility);
                }

                var movingSnippet = model.QuickTexts[^1];
                var movingAuthor = model.FavoriteAuthors[^1];
                Assert.False(settings.TryDropRow(snippets, authors, movingSnippet, 0));
                Assert.True(settings.TryDropRow(snippets, snippets, movingSnippet, 0));
                Assert.True(settings.TryDropRow(authors, authors, movingAuthor, 0));
                settings.UpdateLayout();
                Assert.Equal(movingSnippet.Text, Descendants<TextBox>(snippets.ItemContainerGenerator.ContainerFromIndex(0)).Single().Text);
                Assert.Equal(movingAuthor.Text, Descendants<TextBox>(authors.ItemContainerGenerator.ContainerFromIndex(0)).Single().Text);
                Assert.Equal(new[] { "ObiWan", "Ralf", "LukeSkywalker" }, model.CreateSettings().GetFavoriteAuthors());
                Assert.Equal(11, model.CreateSettings().GetQuickTexts().Count);
            }
            finally { settings.Close(); }
            var generation = new CutlistGenerationViewModel(model.CreateSettings(), NamingSettings.CreateDefault(), new NameTemplateContext(Name: "Testfilm"));
            var dialog = new CutlistGenerationDialog(generation, geometry) { Width = 600, Height = 450, ShowInTaskbar = false };
            dialog.Show();
            try
            {
                dialog.Width = 600;
                dialog.Height = 450;
                dialog.UpdateLayout();
                var items = (ItemsControl)dialog.FindName("QuickTextButtons");
                var panel = Descendants<WrapPanel>(items).Single();
                var buttons = Descendants<Button>(panel).ToArray();
                Assert.Equal(11, buttons.Length);
                Assert.Equal(model.QuickTexts.Select(row => row.Text), buttons.Select(button => (string)button.Content));
                Assert.True(buttons.Select(button => button.TranslatePoint(new Point(), panel).Y).Distinct().Count() > 1);
                Assert.All(buttons, button => Assert.True(button.ActualWidth <= panel.ActualWidth + 1));
                buttons[^1].RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Contains(generation.QuickTexts[^1], generation.UserComment);
                Assert.Contains(Descendants<ScrollViewer>(dialog), viewer =>
                    viewer.VerticalScrollBarVisibility == ScrollBarVisibility.Auto &&
                    viewer.HorizontalScrollBarVisibility == ScrollBarVisibility.Disabled &&
                    viewer.ScrollableHeight > 0);
            }
            finally { dialog.Close(); }
        }
        finally { Directory.Delete(root, true); }
    });

    private static IEnumerable<T> Descendants<T>(DependencyObject root) where T : DependencyObject
    {
        for (int i = 0; i < VisualTreeHelper.GetChildrenCount(root); i++)
        {
            var child = VisualTreeHelper.GetChild(root, i);
            if (child is T match) yield return match;
            foreach (var nested in Descendants<T>(child)) yield return nested;
        }
    }

    private static void Sta(Action action)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try { action(); }
            catch (Exception ex) { failure = ex; }
            finally { Dispatcher.CurrentDispatcher.InvokeShutdown(); }
        }) { IsBackground = true };
        thread.SetApartmentState(ApartmentState.STA);
        thread.Start();
        Assert.True(thread.Join(TimeSpan.FromSeconds(30)));
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
}