using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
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
    public void DynamicListsPersistWithoutDefaultsResurrectingOrSavingPlaceholders()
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
            Assert.Equal(new[] { "Yoda", "LukeSkywalker", "ObiWan" }, model.FavoriteAuthors.Select(row => row.Placeholder));
            Assert.All(model.FavoriteAuthors, row => Assert.Empty(row.Text));
            Assert.Empty(model.CreateSettings().FavoriteAuthors);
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
                input.Text = "Ralf";
                Assert.Equal("Ralf", model.FavoriteAuthors[0].Text);
                Descendants<Button>(authors.ItemContainerGenerator.ContainerFromIndex(3)).Single()
                    .RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Equal(3, model.FavoriteAuthors.Count);
                for (int i = 6; i < model.QuickTexts.Count; i++)
                    model.QuickTexts[i].Text = $"Additional comment {i} with extra words";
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