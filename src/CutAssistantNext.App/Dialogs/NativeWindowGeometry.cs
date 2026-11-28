using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Windows;
using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App.Dialogs;

internal static class NativeWindowGeometry
{
    internal const int DisplayChange = 0x007E;
    internal const int SettingChange = 0x001A;
    internal const int SetWorkArea = 0x002F;
    internal const int DpiChange = 0x02E0;

    internal static IReadOnlyList<MonitorWorkArea> GetMonitors()
    {
        var monitors = new List<MonitorWorkArea>();
        EnumDisplayMonitors(0, 0, (nint monitor, nint dc, ref NativeRect rect, nint data) =>
        {
            var info = NewMonitorInfo();
            if (GetMonitorInfo(monitor, ref info) && info.Work.Right > info.Work.Left && info.Work.Bottom > info.Work.Top)
            {
                var scale = MonitorScale(monitor, 1);
                monitors.Add(new(info.Work.ToRect(), scale, info.Device, (info.Flags & 1) != 0));
            }
            return true;
        }, 0);
        return monitors;
    }

    internal static Rect? GetBounds(nint handle) => GetWindowRect(handle, out var rect) ? rect.ToRect() : null;

    internal static void Place(nint handle, Rect bounds)
    {
        const uint noZOrder = 0x0004;
        const uint noActivate = 0x0010;
        if (!SetWindowPos(handle, 0, (int)Math.Round(bounds.Left), (int)Math.Round(bounds.Top),
            (int)Math.Round(bounds.Width), (int)Math.Round(bounds.Height), noZOrder | noActivate))
            Trace.TraceWarning("Die CAN-Fenstergeometrie konnte nicht wiederhergestellt werden.");
    }

    internal static WindowSettings? Capture(nint handle, WindowState state)
    {
        var monitor = MonitorFromWindow(handle, 2);
        var info = NewMonitorInfo();
        var hasMonitor = GetMonitorInfo(monitor, ref info);
        Rect? bounds;
        if (state == WindowState.Normal)
        {
            bounds = GetBounds(handle);
        }
        else
        {
            var placement = new WindowPlacement { Length = Marshal.SizeOf<WindowPlacement>() };
            if (!GetWindowPlacement(handle, ref placement)) return null;
            var normal = placement.Normal.ToRect();
            const int extendedStyle = -20;
            const int toolWindow = 0x80;
            // Ordinary top-level windows report workspace coordinates; tool windows report screen coordinates.
            if (hasMonitor && (GetWindowLong(handle, extendedStyle) & toolWindow) == 0)
                normal.Offset(info.Work.Left - info.Monitor.Left, info.Work.Top - info.Monitor.Top);
            bounds = normal;
        }

        if (bounds is not { Width: > 0, Height: > 0 } rect) return null;
        // Use the normal rectangle's display when the window's displayed state is maximized or minimized.
        var screenRect = NativeRect.From(rect);
        var normalMonitor = MonitorFromRect(ref screenRect, 2);
        if (normalMonitor != monitor)
        {
            info = NewMonitorInfo();
            hasMonitor = GetMonitorInfo(normalMonitor, ref info);
        }

        var scale = DpiScale(GetDpiForWindow(handle));
        if (normalMonitor != monitor)
            scale = MonitorScale(normalMonitor, scale);
        return new WindowSettings
        {
            GeometryVersion = WindowGeometrySettings.CurrentFormat,
            Left = rect.Left,
            Top = rect.Top,
            Width = rect.Width,
            Height = rect.Height,
            DpiScale = scale,
            MonitorName = hasMonitor ? info.Device : null,
            WorkAreaLeft = hasMonitor ? info.Work.Left : null,
            WorkAreaTop = hasMonitor ? info.Work.Top : null,
            IsMaximized = state == WindowState.Maximized,
        };
    }

    private static double MonitorScale(nint monitor, double fallback) =>
        GetScaleFactorForMonitor(monitor, out var scale) == 0 && scale > 0 ? scale / 100d : fallback;

    private static double DpiScale(uint dpi) => dpi == 0 ? 1 : dpi / 96d;
    private static MonitorInfo NewMonitorInfo() => new() { Size = Marshal.SizeOf<MonitorInfo>() };

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeRect
    {
        public int Left, Top, Right, Bottom;

        public readonly Rect ToRect() => new(Left, Top, Math.Max(0, Right - Left), Math.Max(0, Bottom - Top));

        public static NativeRect From(Rect rectangle) => new()
        {
            Left = (int)Math.Round(rectangle.Left),
            Top = (int)Math.Round(rectangle.Top),
            Right = (int)Math.Round(rectangle.Right),
            Bottom = (int)Math.Round(rectangle.Bottom),
        };
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativePoint { public int X, Y; }

    [StructLayout(LayoutKind.Sequential)]
    private struct WindowPlacement { public int Length, Flags, Show; public NativePoint Min, Max; public NativeRect Normal; }

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct MonitorInfo
    {
        public int Size;
        public NativeRect Monitor, Work;
        public int Flags;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)] public string Device;
    }

    private delegate bool MonitorCallback(nint monitor, nint dc, ref NativeRect rect, nint data);

    [DllImport("user32.dll")] private static extern bool EnumDisplayMonitors(nint dc, nint clip, MonitorCallback callback, nint data);
    [DllImport("user32.dll", EntryPoint = "GetMonitorInfoW")] private static extern bool GetMonitorInfo(nint monitor, ref MonitorInfo info);
    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")] private static extern int GetWindowLong(nint window, int index);
    [DllImport("user32.dll")] private static extern nint MonitorFromWindow(nint window, int flags);
    [DllImport("user32.dll")] private static extern nint MonitorFromRect(ref NativeRect rect, int flags);
    [DllImport("user32.dll")] private static extern bool GetWindowRect(nint window, out NativeRect rect);
    [DllImport("user32.dll")] private static extern bool GetWindowPlacement(nint window, ref WindowPlacement placement);
    [DllImport("user32.dll")] private static extern uint GetDpiForWindow(nint window);
    [DllImport("shcore.dll")] private static extern int GetScaleFactorForMonitor(nint monitor, out uint scale);
    [DllImport("user32.dll")] private static extern bool SetWindowPos(nint window, nint after, int x, int y, int width, int height, uint flags);
}

