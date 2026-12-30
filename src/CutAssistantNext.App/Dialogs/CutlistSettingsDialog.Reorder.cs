using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using CutAssistantNext.App.ViewModels;

namespace CutAssistantNext.App.Dialogs;

public partial class CutlistSettingsDialog
{
    private sealed record RowDrag(ItemsControl Source, EditableCutlistText Row);
    private sealed record PendingRowDrag(FrameworkElement Grip, RowDrag Drag, Point Origin);

    private PendingRowDrag? _pendingRowDrag;
    private RowDrag? _activeRowDrag;
    private Border? _insertionMark;
    private DispatcherTimer? _dragScrollTimer;
    private Point _dragViewportPoint;

    private void DragGrip_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (sender is not FrameworkElement { DataContext: EditableCutlistText row } grip ||
            FindRows(grip) is not { } rows)
            return;

        if (grip.CaptureMouse())
            _pendingRowDrag = new(grip, new(rows, row), e.GetPosition(grip));
        e.Handled = true;
    }

    private void DragGrip_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (_pendingRowDrag is { } pending && ReferenceEquals(sender, pending.Grip))
        {
            _pendingRowDrag = null;
            pending.Grip.ReleaseMouseCapture();
            e.Handled = true;
        }
    }

    private void DragGrip_LostMouseCapture(object sender, MouseEventArgs e)
    {
        if (_pendingRowDrag is { } pending && ReferenceEquals(sender, pending.Grip))
            _pendingRowDrag = null;
    }

    private void DragGrip_MouseMove(object sender, MouseEventArgs e)
    {
        if (_pendingRowDrag is not { } pending || !ReferenceEquals(sender, pending.Grip))
            return;

        if (e.LeftButton != MouseButtonState.Pressed)
        {
            _pendingRowDrag = null;
            pending.Grip.ReleaseMouseCapture();
            return;
        }

        Point point = e.GetPosition(pending.Grip);
        if (Math.Abs(point.X - pending.Origin.X) < SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(point.Y - pending.Origin.Y) < SystemParameters.MinimumVerticalDragDistance)
            return;

        _pendingRowDrag = null;
        pending.Grip.ReleaseMouseCapture();
        _activeRowDrag = pending.Drag;
        e.Handled = true;
        try
        {
            DragDrop.DoDragDrop(pending.Grip, new DataObject(typeof(RowDrag), pending.Drag), DragDropEffects.Move);
        }
        finally
        {
            _activeRowDrag = null;
            StopDragScroll();
            ClearInsertionMark();
        }
    }

    private void Rows_DragOver(object sender, DragEventArgs e)
    {
        if (_activeRowDrag is null || sender is not ItemsControl rows)
            return;

        if (!IsValidDrag(rows, e) || (e.AllowedEffects & DragDropEffects.Move) == 0)
        {
            e.Effects = DragDropEffects.None;
            e.Handled = true;
            StopDragScroll();
            ClearInsertionMark();
            return;
        }

        ShowInsertionMark(rows, FindDropSlot(rows, e.GetPosition(rows).Y));
        _dragViewportPoint = e.GetPosition(SettingsScrollViewer);
        _dragScrollTimer ??= new DispatcherTimer(TimeSpan.FromMilliseconds(70),
            DispatcherPriority.Input, DragScrollTick, Dispatcher);
        _dragScrollTimer.Start();
        e.Effects = DragDropEffects.Move;
        e.Handled = true;
    }

    private void Rows_Drop(object sender, DragEventArgs e)
    {
        if (_activeRowDrag is not { } drag || sender is not ItemsControl rows)
            return;

        e.Effects = IsValidDrag(rows, e) &&
            (e.AllowedEffects & DragDropEffects.Move) != 0 &&
            TryDropRow(drag.Source, rows, drag.Row, FindDropSlot(rows, e.GetPosition(rows).Y))
            ? DragDropEffects.Move : DragDropEffects.None;
        e.Handled = true;
        StopDragScroll();
        ClearInsertionMark();
    }

    private void Rows_DragLeave(object sender, DragEventArgs e)
    {
        if (_activeRowDrag is null || sender is not ItemsControl rows)
            return;
        Point p = e.GetPosition(rows);
        if (p.X < 0 || p.Y < 0 || p.X >= rows.ActualWidth || p.Y >= rows.ActualHeight)
        {
            StopDragScroll();
            ClearInsertionMark();
        }
    }

    private bool IsValidDrag(ItemsControl rows, DragEventArgs e) =>
        _activeRowDrag is { } drag && ReferenceEquals(drag.Source, rows) &&
        e.Data.GetDataPresent(typeof(RowDrag)) &&
        ReferenceEquals(e.Data.GetData(typeof(RowDrag)), drag) &&
        rows.Items.Contains(drag.Row);

    internal bool TryDropRow(ItemsControl source, ItemsControl target, EditableCutlistText row, int slot) =>
        ReferenceEquals(source, target) && DataContext is CutlistSettingsViewModel model &&
        source.ItemsSource is ObservableCollection<EditableCutlistText> sourceRows &&
        target.ItemsSource is ObservableCollection<EditableCutlistText> targetRows &&
        model.TryMoveRow(sourceRows, targetRows, row, slot);

    // Every row is realized in the ordinary vertical ItemsControl. Use its
    // midpoint instead of the original event child (which may be a text editor).
    internal static int FindDropSlot(ItemsControl rows, double y)
    {
        for (int i = 0; i < rows.Items.Count; i++)
        {
            if (rows.ItemContainerGenerator.ContainerFromIndex(i) is FrameworkElement container &&
                y < container.TranslatePoint(new Point(), rows).Y + container.ActualHeight / 2)
                return i;
        }
        return rows.Items.Count;
    }

    internal void ShowInsertionMark(ItemsControl rows, int slot)
    {
        if (rows.Items.Count == 0 || slot < 0 || slot > rows.Items.Count)
        {
            ClearInsertionMark();
            return;
        }
        bool afterLast = slot == rows.Items.Count;
        int index = afterLast ? slot - 1 : slot;
        var mark = (rows.ItemContainerGenerator.ContainerFromIndex(index) as ContentPresenter) is { } presenter
            ? presenter.ContentTemplate?.FindName("InsertionMark", presenter) as Border
            : null;
        if (!ReferenceEquals(mark, _insertionMark)) ClearInsertionMark();
        _insertionMark = mark;
        if (mark is not null)
        {
            mark.VerticalAlignment = afterLast ? VerticalAlignment.Bottom : VerticalAlignment.Top;
            mark.Visibility = Visibility.Visible;
        }
    }

    internal void ClearInsertionMark()
    {
        if (_insertionMark is not null) _insertionMark.Visibility = Visibility.Collapsed;
        _insertionMark = null;
    }

    private void DragScrollTick(object? sender, EventArgs e)
    {
        if (_activeRowDrag is not { } drag)
        {
            StopDragScroll();
            return;
        }
        // Keep long lists usable while the mouse is held near the viewport edge.
        const double edge = 36;
        double height = SettingsScrollViewer.ViewportHeight;
        if (_dragViewportPoint.Y < 0 || _dragViewportPoint.Y > height) return;
        double delta = _dragViewportPoint.Y < edge ? -24 :
            _dragViewportPoint.Y > height - edge ? 24 : 0;
        if (delta == 0) return;
        double offset = Math.Clamp(SettingsScrollViewer.VerticalOffset + delta, 0,
            SettingsScrollViewer.ScrollableHeight);
        if (offset == SettingsScrollViewer.VerticalOffset) return;
        SettingsScrollViewer.ScrollToVerticalOffset(offset);
        SettingsScrollViewer.UpdateLayout();
        Point point = SettingsScrollViewer.TranslatePoint(_dragViewportPoint, drag.Source);
        if (point.Y >= 0 && point.Y < drag.Source.ActualHeight)
            ShowInsertionMark(drag.Source, FindDropSlot(drag.Source, point.Y));
        else
        {
            StopDragScroll();
            ClearInsertionMark();
        }
    }

    private void StopDragScroll() => _dragScrollTimer?.Stop();

    private static ItemsControl? FindRows(DependencyObject element)
    {
        for (DependencyObject? current = element; current is not null; current = VisualTreeHelper.GetParent(current))
            if (current is ItemsControl rows) return rows;
        return null;
    }
}