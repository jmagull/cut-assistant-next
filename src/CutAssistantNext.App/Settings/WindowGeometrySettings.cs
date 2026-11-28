using System.Windows;

namespace CutAssistantNext.App.Settings;

internal sealed record MonitorWorkArea(Rect Bounds, double DpiScale, string? Name = null, bool IsPrimary = false);
internal sealed record WindowGeometryPlacement(Rect Bounds, double MinWidth, double MinHeight, bool IsMaximized,
    bool PreserveSavedBounds);

internal static class WindowGeometrySettings
{
    internal const int CurrentFormat = 1;

    internal static WindowGeometryPlacement Restore(WindowSettings? saved, IReadOnlyList<MonitorWorkArea> monitors,
        Rect owner, double defaultWidth, double defaultHeight, double minWidth, double minHeight,
        double maxWidth = double.PositiveInfinity, double maxHeight = double.PositiveInfinity)
    {
        ArgumentOutOfRangeException.ThrowIfZero(monitors.Count);
        saved = ReadSupportedGeometry(saved);
        var hasPosition = saved?.Left is { } x && Coordinate(x) && saved.Top is { } y && Coordinate(y);
        var reference = hasPosition
            ? new Rect(saved!.Left!.Value, saved.Top!.Value, Dimension(saved.Width, defaultWidth), Dimension(saved.Height, defaultHeight))
            : owner;
        var namedMonitor = saved?.MonitorName is { } name
            ? monitors.FirstOrDefault(m => string.Equals(m.Name, name, StringComparison.OrdinalIgnoreCase))
            : null;
        var monitor = namedMonitor ?? BestMonitor(reference, monitors);
        var scale = monitor.DpiScale;
        // Older size-only settings were DIPs. Older full placements were pixels with an optional DPI.
        var storedScale = saved?.DpiScale is >= 0.5 and <= 8 ? saved.DpiScale.Value : hasPosition ? scale : 1;
        var width = Dimension(saved?.Width / storedScale, defaultWidth);
        var height = Dimension(saved?.Height / storedScale, defaultHeight);
        var availableWidth = Math.Min(monitor.Bounds.Width / scale, maxWidth);
        var availableHeight = Math.Min(monitor.Bounds.Height / scale, maxHeight);
        var fittedMinWidth = Math.Min(minWidth, availableWidth);
        var fittedMinHeight = Math.Min(minHeight, availableHeight);
        var fittedWidth = Math.Clamp(width, fittedMinWidth, availableWidth) * scale;
        var fittedHeight = Math.Clamp(height, fittedMinHeight, availableHeight) * scale;

        var left = hasPosition ? reference.Left : owner.Left + (owner.Width - fittedWidth) / 2;
        var top = hasPosition ? reference.Top : owner.Top + (owner.Height - fittedHeight) / 2;
        if (hasPosition && namedMonitor is not null && saved?.WorkAreaLeft is { } originX &&
            saved.WorkAreaTop is { } originY && Coordinate(originX) && Coordinate(originY))
        {
            left = monitor.Bounds.Left + (left - originX) * scale / storedScale;
            top = monitor.Bounds.Top + (top - originY) * scale / storedScale;
        }

        var bounds = new Rect(Math.Clamp(left, monitor.Bounds.Left, Math.Max(monitor.Bounds.Left, monitor.Bounds.Right - fittedWidth)),
            Math.Clamp(top, monitor.Bounds.Top, Math.Max(monitor.Bounds.Top, monitor.Bounds.Bottom - fittedHeight)),
            fittedWidth, fittedHeight);
        var missingMonitor = hasPosition && (saved?.MonitorName is not null
            ? namedMonitor is null : monitors.All(m => Overlap(reference, m.Bounds) == 0));
        var reducedByWorkArea = monitor.Bounds.Width / scale + 1 < Math.Min(width, maxWidth) ||
            monitor.Bounds.Height / scale + 1 < Math.Min(height, maxHeight);
        var movedByWorkArea = hasPosition && (Math.Abs(bounds.Left - left) > 2 || Math.Abs(bounds.Top - top) > 2);
        var preserve = saved is not null && (missingMonitor || reducedByWorkArea || movedByWorkArea);
        return new(bounds, fittedMinWidth, fittedMinHeight, saved?.IsMaximized ?? false, preserve);
    }

    internal static MonitorWorkArea BestMonitor(Rect reference, IReadOnlyList<MonitorWorkArea> monitors) =>
        monitors.OrderByDescending(m => Overlap(reference, m.Bounds))
            .ThenBy(m => Distance(reference, m.Bounds)).ThenByDescending(m => m.IsPrimary).First();

    internal static WindowSettings? ReadSupportedGeometry(WindowSettings? saved) =>
        saved is { GeometryVersion: null or CurrentFormat } ? saved : null;

    internal static bool HasSize(WindowSettings? saved) =>
        saved is not null && Positive(saved.Width) && Positive(saved.Height);

    internal static bool NearlyEqual(Rect a, Rect b) =>
        Math.Abs(a.Left - b.Left) <= 2 && Math.Abs(a.Top - b.Top) <= 2 &&
        Math.Abs(a.Width - b.Width) <= 2 && Math.Abs(a.Height - b.Height) <= 2;

    private static bool Coordinate(double value) => double.IsFinite(value) && Math.Abs(value) <= int.MaxValue / 2;
    private static bool Positive(double value) => double.IsFinite(value) && value > 0;
    private static double Dimension(double? value, double fallback) =>
        value is { } n && Positive(n) ? Math.Min(n, 100000) : Positive(fallback) ? fallback : 1;

    private static double Overlap(Rect a, Rect b)
    {
        a.Intersect(b);
        return a.IsEmpty ? 0 : a.Width * a.Height;
    }

    private static double Distance(Rect a, Rect b)
    {
        var dx = Math.Max(0, Math.Max(b.Left - a.Right, a.Left - b.Right));
        var dy = Math.Max(0, Math.Max(b.Top - a.Bottom, a.Top - b.Bottom));
        return dx * dx + dy * dy;
    }
}

