using System.ComponentModel;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Threading;
using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App.Dialogs;

internal sealed class WindowGeometryPersistence
{
    private static readonly ConditionalWeakTable<Window, WindowGeometryPersistence> Attached = new();
    private readonly Window _window;
    private readonly Func<WindowSettingsStore> _resolveStore;
    private readonly Func<WindowSettings, WindowSettings> _supplement;
    private readonly Func<IReadOnlyList<MonitorWorkArea>> _getMonitors;
    private WindowSettingsStore? _store;
    private HwndSource? _source;
    private nint _handle;
    private Size _minimum;
    private IReadOnlyList<MonitorWorkArea> _validatedMonitors = [];
    private bool _shown;
    private bool _wasMaximized;
    private bool _refreshQueued;
    private bool _validatePending;
    private bool _topologyChanged;
    private bool _closed;
    private WindowSettings? _latest;
    private WindowSettings? _closing;
    private CancelEventArgs? _closingRequest;
    private WindowSettings? _lastWritten;
    private WindowSettings? _preferred;
    private Rect _fallbackBounds;

    private WindowGeometryPersistence(Window window, Func<WindowSettingsStore> resolveStore,
        Func<WindowSettings, WindowSettings>? supplement, Func<IReadOnlyList<MonitorWorkArea>>? getMonitors)
    {
        _window = window;
        _resolveStore = resolveStore;
        _supplement = supplement ?? (settings => settings);
        _getMonitors = getMonitors ?? NativeWindowGeometry.GetMonitors;
    }

    internal static void Attach(Window window, Func<WindowSettingsStore> resolveStore,
        Func<WindowSettings, WindowSettings>? supplement = null,
        Func<IReadOnlyList<MonitorWorkArea>>? getMonitors = null)
    {
        var persistence = new WindowGeometryPersistence(window, resolveStore, supplement, getMonitors);
        Attached.Add(window, persistence);
        window.SourceInitialized += persistence.SourceInitialized;
        window.Loaded += persistence.Loaded;
        window.IsVisibleChanged += persistence.VisibilityChanged;
        window.LocationChanged += persistence.GeometryChanged;
        window.SizeChanged += persistence.SizeChanged;
        window.StateChanged += persistence.StateChanged;
        window.Closing += persistence.Closing;
        window.Closed += persistence.Closed;
    }

    // Called for deliberate Hide() and for a confirmed application shutdown.
    internal static void Commit(Window window)
    {
        if (Attached.TryGetValue(window, out var geometry) && geometry._shown)
            geometry.Write(geometry.Snapshot());
    }

    private void SourceInitialized(object? sender, EventArgs e)
    {
        _handle = new WindowInteropHelper(_window).Handle;
        _source = HwndSource.FromHwnd(_handle);
        _source?.AddHook(WindowMessage);
        _minimum = new Size(_window.MinWidth, _window.MinHeight);
        _store = _resolveStore();
        var saved = WindowGeometrySettings.ReadSupportedGeometry(_store.Load());
        var monitors = _validatedMonitors = _getMonitors();
        if (monitors.Count > 0)
        {
            var owner = _window.Owner is { } parent
                ? NativeWindowGeometry.GetBounds(new WindowInteropHelper(parent).Handle) : null;
            var placement = Calculate(saved, monitors, owner ?? Primary(monitors).Bounds);
            SetEffectiveMinimum(placement);
            if (WindowGeometrySettings.HasSize(saved))
            {
                _window.SizeToContent = SizeToContent.Manual;
                _window.WindowStartupLocation = WindowStartupLocation.Manual;
                NativeWindowGeometry.Place(_handle, placement.Bounds);
                RememberFallback(saved, placement);
            }
        }

        _wasMaximized = saved?.IsMaximized ?? _window.WindowState == WindowState.Maximized;
        if (_wasMaximized)
            _window.WindowState = WindowState.Maximized;
    }

    private void Loaded(object sender, RoutedEventArgs e)
    {
        _shown = true;
        RefreshWhenReady(validate: true);
    }

    private void VisibilityChanged(object sender, DependencyPropertyChangedEventArgs e)
    {
        if (_shown && e.NewValue is true)
            RefreshWhenReady(validate: true);
    }

    private void GeometryChanged(object? sender, EventArgs e) => RefreshWhenReady();
    private void SizeChanged(object sender, SizeChangedEventArgs e) => RefreshWhenReady();

    private void StateChanged(object? sender, EventArgs e)
    {
        if (_window.WindowState != WindowState.Minimized)
            _wasMaximized = _window.WindowState == WindowState.Maximized;
        RefreshWhenReady(validate: _window.WindowState == WindowState.Normal);
    }

    private nint WindowMessage(nint window, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (message == NativeWindowGeometry.DisplayChange ||
            message == NativeWindowGeometry.SettingChange && wParam == NativeWindowGeometry.SetWorkArea)
        {
            _topologyChanged = true;
            RefreshWhenReady(validate: true);
        }
        else if (message == NativeWindowGeometry.DpiChange)
        {
            RefreshWhenReady(validate: true);
        }

        return 0;
    }

    private void RefreshWhenReady(bool validate = false)
    {
        if (!_shown || _closed || !_window.IsVisible) return;
        _validatePending |= validate;
        if (_refreshQueued) return;

        _refreshQueued = true;
        _window.Dispatcher.BeginInvoke(DispatcherPriority.Loaded, new Action(() =>
        {
            _refreshQueued = false;
            if (_closed || !_window.IsVisible) return;
            if (_validatePending && _window.WindowState == WindowState.Normal)
            {
                Revalidate();
                _validatePending = false;
                _topologyChanged = false;
            }
            if (_window.WindowState == WindowState.Normal)
                _latest = ReadGeometry() ?? _latest;
        }));
    }

    private void Revalidate()
    {
        var monitors = _getMonitors();
        if (monitors.Count == 0 || ReadGeometry() is not { } observed) return;

        var current = Bounds(observed);
        var topologyChanged = _topologyChanged || !_validatedMonitors.SequenceEqual(monitors);
        _validatedMonitors = monitors;
        var preferred = _preferred;
        if (preferred is not null && !topologyChanged && !WindowGeometrySettings.NearlyEqual(current, _fallbackBounds))
            preferred = _preferred = null;

        var requested = preferred ?? (topologyChanged ? _latest : null) ?? observed;
        var placement = Calculate(requested, monitors, current);
        SetEffectiveMinimum(placement);
        if (!WindowGeometrySettings.NearlyEqual(current, placement.Bounds))
        {
            // Respect a window's original content-height behavior on its first open.
            // An explicit fit is required only if the layout doesn't fit the current work area.
            if (current.Width > placement.Bounds.Width + 2 || current.Height > placement.Bounds.Height + 2)
                _window.SizeToContent = SizeToContent.Manual;
            NativeWindowGeometry.Place(_handle, placement.Bounds);
        }
        RememberFallback(requested, placement);
    }

    private WindowGeometryPlacement Calculate(WindowSettings? saved, IReadOnlyList<MonitorWorkArea> monitors, Rect owner) =>
        WindowGeometrySettings.Restore(saved, monitors, owner, _window.Width, _window.Height,
            _minimum.Width, _minimum.Height, _window.MaxWidth, _window.MaxHeight);

    private static MonitorWorkArea Primary(IReadOnlyList<MonitorWorkArea> monitors) =>
        monitors.FirstOrDefault(monitor => monitor.IsPrimary) ?? monitors[0];

    private void SetEffectiveMinimum(WindowGeometryPlacement placement)
    {
        _window.MinWidth = placement.MinWidth;
        _window.MinHeight = placement.MinHeight;
    }

    private void RememberFallback(WindowSettings? requested, WindowGeometryPlacement placement)
    {
        _preferred = placement.PreserveSavedBounds ? requested : null;
        _fallbackBounds = placement.Bounds;
    }

    private WindowSettings? ReadGeometry() => NativeWindowGeometry.Capture(_handle, _window.WindowState);

    private WindowSettings? Snapshot()
    {
        var state = _window.WindowState;
        var observed = state == WindowState.Normal ? ReadGeometry() ?? _latest : ReadGeometry();
        // The last measured normal rectangle is authoritative on this monitor. A maximized
        // window transferred to another monitor may have different native return bounds.
        if (state != WindowState.Normal && _latest is { } normal && (observed is null ||
            string.Equals(normal.MonitorName, observed.MonitorName, StringComparison.OrdinalIgnoreCase)))
            observed = normal;
        if (observed is null) return null;

        var retained = _preferred is { } original && WindowGeometrySettings.NearlyEqual(Bounds(observed), _fallbackBounds)
            ? original : observed;
        return _supplement(retained with { IsMaximized = _wasMaximized });
    }

    private static Rect Bounds(WindowSettings settings) =>
        new(settings.Left!.Value, settings.Top!.Value, settings.Width, settings.Height);

    private void Closing(object? sender, CancelEventArgs e)
    {
        if (!_shown) return;
        _closingRequest = e;
        _closing = Snapshot();
    }

    private void Closed(object? sender, EventArgs e)
    {
        _closed = true;
        _source?.RemoveHook(WindowMessage);
        _window.SourceInitialized -= SourceInitialized;
        _window.Loaded -= Loaded;
        _window.IsVisibleChanged -= VisibilityChanged;
        _window.LocationChanged -= GeometryChanged;
        _window.SizeChanged -= SizeChanged;
        _window.StateChanged -= StateChanged;
        _window.Closing -= Closing;
        _window.Closed -= Closed;
        // WPF can close an owned modeless window without calling its Closing event.
        Write(_closingRequest is { Cancel: false } ? _closing : _shown ? Snapshot() : null);
        Attached.Remove(_window);
    }

    private void Write(WindowSettings? settings)
    {
        if (settings is null || _store is null || settings == _lastWritten) return;
        if (_store.Save(settings))
            _lastWritten = settings;
        else
            Trace.TraceWarning("Die CAN-Fenstergeometrie konnte nicht gespeichert werden: {0}", _window.GetType().Name);
    }
}

