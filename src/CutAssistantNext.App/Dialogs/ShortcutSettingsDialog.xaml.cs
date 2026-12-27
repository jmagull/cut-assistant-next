using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App.Dialogs;

internal partial class ShortcutSettingsDialog : GeometryWindow
{
    private sealed record Row(PlaybackShortcut Action, string Group, string Name, string Standard, string Binding);
    private PlaybackShortcut? _capturing;
    private Key _pendingLetter;
    private readonly string _shortcutsPath;
    internal PlaybackShortcuts Shortcuts { get; private set; }

    internal ShortcutSettingsDialog(PlaybackShortcuts shortcuts, WindowSettingsStore? geometryStore = null,
        string? shortcutsPath = null)
    {
        Shortcuts = shortcuts.Clone();
        _shortcutsPath = shortcutsPath ?? PlaybackShortcuts.DefaultPath;
        InitializeComponent();
        CustomGeometryStore = geometryStore;
        if (GeometryStore.Load()?.ShortcutColumns is { } widths)
        {
            RestoreWidth(GroupColumn, widths.Group);
            RestoreWidth(FunctionColumn, widths.Function);
            RestoreWidth(StandardColumn, widths.Standard);
            RestoreWidth(BindingColumn, widths.Binding);
        }
        Deactivated += (_, _) => _pendingLetter = Key.None;
        Refresh();
    }

    // Part of the dialog geometry, independent of saving or cancelling shortcut assignments.
    private protected override WindowSettings SupplementGeometry(WindowSettings geometry)
    {
        // Finish any pending layout after a column-header drag before taking the snapshot.
        Rows.UpdateLayout();
        return geometry with
        {
            ShortcutColumns = new(SerializeActualWidth(GroupColumn), SerializeActualWidth(FunctionColumn),
                SerializeActualWidth(StandardColumn), SerializeActualWidth(BindingColumn))
        };
    }

    // Width.Value can be a star weight even after dragging the header. ActualWidth is
    // the rendered width in WPF device-independent units; persist it as a fixed width.
    private static string? SerializeActualWidth(DataGridColumn column) =>
        double.IsFinite(column.ActualWidth) && column.ActualWidth > 0
            ? column.ActualWidth.ToString("R", CultureInfo.InvariantCulture)
            : null;

    private static void RestoreWidth(DataGridColumn column, string? saved)
    {
        if (string.IsNullOrWhiteSpace(saved)) return;
        try
        {
            if (new DataGridLengthConverter().ConvertFromInvariantString(saved) is DataGridLength width &&
                double.IsFinite(width.Value) && width.Value > 0)
                column.Width = width;
        }
        catch (Exception error) when (error is FormatException or ArgumentException or NotSupportedException or OverflowException)
        {
            // Invalid or obsolete layout values leave this column at its default width.
        }
    }

    private void Refresh()
    {
        var index = Math.Max(0, Rows.SelectedIndex);
        Rows.ItemsSource = PlaybackShortcuts.Definitions.Select(d =>
            new Row(d.Action, d.Group, d.Name, d.Standard.ToString(), Shortcuts[d.Action].ToString())).ToArray();
        Rows.SelectedIndex = index;
    }

    private void Capture_Click(object sender, RoutedEventArgs e)
    {
        if (Rows.SelectedItem is not Row row) return;
        _capturing = row.Action;
        _pendingLetter = Key.None;
        Status.Text = row.Action is PlaybackShortcut.SecondsBackward or PlaybackShortcut.SecondsForward
            ? "Taste drücken. Für einen Sekundensprung mit zwei Tasten den Buchstaben halten und die Pfeiltaste drücken. Esc bricht die Zuweisung ab."
            : "Neue Kombination drücken. Esc bricht die Zuweisung ab.";
    }

    private void CaptureKey(object sender, KeyEventArgs e)
    {
        if (_capturing is not { } action) return;
        e.Handled = true;
        if (e.IsRepeat) return;
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        if (key is Key.LeftCtrl or Key.RightCtrl or Key.LeftShift or Key.RightShift or Key.LeftAlt or Key.RightAlt or Key.LWin or Key.RWin) return;
        var modifiers = Keyboard.Modifiers;
        if (modifiers == ModifierKeys.None && PlaybackShortcuts.IsLetter(key))
        {
            _pendingLetter = key;
            return;
        }
        if (key == Key.Escape)
        {
            _pendingLetter = Key.None;
            _capturing = null;
            Status.Text = "";
            return;
        }
        var prefix = modifiers == ModifierKeys.None && PlaybackShortcuts.IsArrow(key) ? _pendingLetter : Key.None;
        _pendingLetter = Key.None;
        AssignCaptured(action, new(key, modifiers, prefix));
    }

    private void CaptureKeyUp(object sender, KeyEventArgs e)
    {
        if (_capturing is not { } action || e.Key != _pendingLetter) return;
        e.Handled = true;
        _pendingLetter = Key.None;
        if (Keyboard.Modifiers == ModifierKeys.None) AssignCaptured(action, new(e.Key));
    }

    private void AssignCaptured(PlaybackShortcut action, ShortcutGesture gesture)
    {
        var error = Shortcuts.Assign(action, gesture);
        Status.Text = error ?? "";
        if (error is null) { _capturing = null; Refresh(); }
    }

    private void Remove_Click(object sender, RoutedEventArgs e)
    {
        _capturing = null;
        if (Rows.SelectedItem is not Row row) return;
        Status.Text = Shortcuts.Assign(row.Action, default) ?? "";
        Refresh();
    }

    private void Reset_Click(object sender, RoutedEventArgs e)
    {
        _capturing = null;
        if (Rows.SelectedItem is not Row row) return;
        Status.Text = Shortcuts.Reset(row.Action) ?? "";
        Refresh();
    }

    private void ResetAll_Click(object sender, RoutedEventArgs e)
    {
        _capturing = null;
        Shortcuts = new();
        Status.Text = "";
        Refresh();
    }

    private void Save_Click(object sender, RoutedEventArgs e)
    {
        _capturing = null;
        try
        {
            Shortcuts.Save(_shortcutsPath);
            DialogResult = true;
        }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            Status.Text = "Tastenkürzel konnten nicht gespeichert werden. " + error.Message;
        }
    }
}
