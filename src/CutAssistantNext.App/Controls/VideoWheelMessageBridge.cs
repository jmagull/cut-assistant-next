using System.Runtime.InteropServices;

namespace CutAssistantNext.App.Controls;

// libmpv consumes wheel messages on its own GUI thread before the parent sees them.
internal sealed class VideoWheelMessageBridge : IDisposable
{
    internal const int WheelMessage = 0x020A;
    private const int GetMessageHook = 3;
    private const uint ObjectCreateEvent = 0x8000;
    private const uint ObjectDestroyEvent = 0x8001;
    private readonly nint _host;
    private readonly uint _hostThread;
    private readonly uint _process;
    private readonly Func<int, int, bool> _isOverVideo;
    private readonly Action<string> _reportError;
    private readonly Dictionary<uint, nint> _hooks = [];
    private readonly WinEventProc _windowChanged;
    private readonly HookProc _messageReceived;
    private readonly nint _windowEvents;
    private volatile bool _enabled;

    internal VideoWheelMessageBridge(nint host, Func<int, int, bool> isOverVideo, Action<string> reportError)
    {
        _host = host;
        _hostThread = GetWindowThreadProcessId(host, out _process);
        if (_hostThread == 0 || _process != (uint)Environment.ProcessId)
            throw new ArgumentException("Das Videofenster muss zum CAN-Prozess gehören.", nameof(host));
        _isOverVideo = isOverVideo;
        _reportError = reportError;
        _windowChanged = OnWindowChanged;
        _messageReceived = OnMessageReceived;
        // Out-of-context delivery runs on the installing WPF thread and is restricted to this process.
        _windowEvents = SetWinEventHook(ObjectCreateEvent, ObjectDestroyEvent, 0, _windowChanged, _process, 0, 0);
        if (_windowEvents == 0) _reportError("Fensterereignisse der Videovorschau konnten nicht registriert werden.");
        RefreshThreads();
    }

    internal void SetEnabled(bool enabled)
    {
        if (enabled && !_enabled) RefreshThreads();
        _enabled = enabled;
    }

    private void OnWindowChanged(nint hook, uint type, nint window, int objectId, int childId, uint thread, uint time)
    {
        if (objectId != 0 || childId != 0 || !_enabled) return;
        if (type == ObjectCreateEvent && IsChild(_host, window) ||
            type == ObjectDestroyEvent && _hooks.ContainsKey(thread))
            RefreshThreads();
    }

    private void RefreshThreads()
    {
        var threads = new HashSet<uint>();
        EnumChildWindows(_host, (window, _) =>
        {
            var thread = GetWindowThreadProcessId(window, out var process);
            if (thread != 0 && thread != _hostThread && process == _process) threads.Add(thread);
            return true;
        }, 0);

        foreach (var thread in _hooks.Keys.ToArray())
        {
            if (threads.Contains(thread)) continue;
            UnhookWindowsHookEx(_hooks[thread]);
            _hooks.Remove(thread);
        }

        foreach (var thread in threads)
        {
            if (_hooks.ContainsKey(thread)) continue;
            var hook = SetWindowsHookExW(GetMessageHook, _messageReceived, 0, thread);
            if (hook != 0) _hooks.Add(thread, hook);
            else _reportError($"Mausrad-Nachrichten konnten nicht für den Video-Thread {thread} registriert werden.");
        }
    }

    private nint OnMessageReceived(int code, nint remove, nint data)
    {
        if (code >= 0 && remove == 1 && _enabled)
        {
            var message = Marshal.PtrToStructure<NativeMessage>(data);
            if (message.Id == WheelMessage && _enabled && IsChild(_host, message.Window) &&
                _isOverVideo(unchecked((short)message.LParam), unchecked((short)(message.LParam >> 16))) &&
                PostMessageW(_host, WheelMessage, message.WParam, message.LParam))
            {
                // The original must not be interpreted by mpv or forwarded a second time.
                Marshal.WriteInt32(data, IntPtr.Size, 0);
            }
        }
        return CallNextHookEx(0, code, remove, data);
    }

    public void Dispose()
    {
        _enabled = false;
        if (_windowEvents != 0) UnhookWinEvent(_windowEvents);
        foreach (var hook in _hooks.Values) UnhookWindowsHookEx(hook);
        _hooks.Clear();
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct NativeMessage
    {
        internal nint Window;
        internal int Id;
        internal nint WParam;
        internal nint LParam;
    }

    private delegate nint HookProc(int code, nint wParam, nint lParam);
    private delegate void WinEventProc(nint hook, uint type, nint window, int objectId, int childId, uint thread, uint time);
    private delegate bool EnumWindowProc(nint window, nint parameter);

    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(nint window, out uint process);
    [DllImport("user32.dll")] private static extern bool EnumChildWindows(nint window, EnumWindowProc callback, nint parameter);
    [DllImport("user32.dll")] private static extern bool IsChild(nint parent, nint child);
    [DllImport("user32.dll")] private static extern nint SetWinEventHook(uint first, uint last, nint module, WinEventProc callback, uint process, uint thread, uint flags);
    [DllImport("user32.dll")] private static extern bool UnhookWinEvent(nint hook);
    [DllImport("user32.dll")] private static extern nint SetWindowsHookExW(int type, HookProc callback, nint module, uint thread);
    [DllImport("user32.dll")] private static extern bool UnhookWindowsHookEx(nint hook);
    [DllImport("user32.dll")] private static extern nint CallNextHookEx(nint hook, int code, nint wParam, nint lParam);
    [DllImport("user32.dll")] private static extern bool PostMessageW(nint window, int message, nint wParam, nint lParam);
}
