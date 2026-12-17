[CmdletBinding()]
param(
    [Parameter(Mandatory)][int]$ProcessId,
    [ValidateRange(5, 600)][int]$Seconds = 90,
    [string]$OutputFile = (Join-Path $env:TEMP ("CAN-Fenster-" + [guid]::NewGuid().ToString('N') + '.txt'))
)

$ErrorActionPreference = 'Stop'
$target = Get-Process -Id $ProcessId
if ($target.ProcessName -ne 'CutAssistantNext.App') {
    throw 'Bitte die Prozess-ID von CutAssistantNext.App angeben.'
}

if (-not ('CanBatchWindowTrace' -as [type])) {
    Add-Type -TypeDefinition @'
using System;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using System.Text;

public static class CanBatchWindowTrace
{
    private delegate bool WindowCallback(IntPtr hwnd, IntPtr unused);
    [DllImport("user32.dll")] private static extern bool EnumWindows(WindowCallback callback, IntPtr unused);
    [DllImport("user32.dll")] private static extern uint GetWindowThreadProcessId(IntPtr hwnd, out uint processId);
    [DllImport("user32.dll", CharSet = CharSet.Unicode)] private static extern int GetWindowText(IntPtr hwnd, StringBuilder title, int length);
    [DllImport("user32.dll")] private static extern IntPtr GetWindow(IntPtr hwnd, uint relation);
    [DllImport("user32.dll")] private static extern IntPtr GetForegroundWindow();
    [DllImport("user32.dll")] private static extern IntPtr GetAncestor(IntPtr hwnd, uint relation);
    [DllImport("user32.dll")] private static extern IntPtr MonitorFromWindow(IntPtr hwnd, uint flags);
    [DllImport("user32.dll")] private static extern bool IsWindowVisible(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool IsIconic(IntPtr hwnd);
    [DllImport("user32.dll")] private static extern bool GetGUIThreadInfo(uint threadId, ref GuiThreadInfo info);

    [StructLayout(LayoutKind.Sequential)]
    private struct GuiThreadInfo
    {
        public int Size, Flags;
        public IntPtr Active, Focus, Capture, MenuOwner, MoveSize, Caret;
        public int Left, Top, Right, Bottom;
    }

    public static string Sample(uint canProcessId)
    {
        IntPtr main = IntPtr.Zero, batch = IntPtr.Zero;
        var visible = new List<IntPtr>();
        if (!EnumWindows((hwnd, unused) =>
        {
            if (IsWindowVisible(hwnd) && !IsIconic(hwnd))
                visible.Add(hwnd);
            GetWindowThreadProcessId(hwnd, out uint pid);
            if (pid != canProcessId)
                return true;
            var title = new StringBuilder(96);
            GetWindowText(hwnd, title, title.Capacity);
            var name = title.ToString();
            if (name.StartsWith("Cut Assistant Next", StringComparison.Ordinal) && GetWindow(hwnd, 4) == IntPtr.Zero)
                main = hwnd;
            else if (name.StartsWith("Batch-CAN", StringComparison.Ordinal) && GetWindow(hwnd, 4) != IntPtr.Zero)
                batch = hwnd;
            return true;
        }, IntPtr.Zero))
            return "Fensterliste nicht verfügbar";

        string Role(IntPtr hwnd)
        {
            if (hwnd == IntPtr.Zero) return "Entfällt";
            if (hwnd == main) return "Hauptfenster";
            if (hwnd == batch) return "Batch";
            GetWindowThreadProcessId(hwnd, out uint pid);
            return pid == canProcessId ? "Anderes CAN-Fenster" : "Fremdanwendung";
        }

        var info = new GuiThreadInfo { Size = Marshal.SizeOf<GuiThreadInfo>() };
        IntPtr focusRoot = GetGUIThreadInfo(0, ref info) && info.Focus != IntPtr.Zero
            ? GetAncestor(info.Focus, 2) : IntPtr.Zero;
        IntPtr mainMonitor = main == IntPtr.Zero ? IntPtr.Zero : MonitorFromWindow(main, 2);
        bool? sameMonitor = mainMonitor != IntPtr.Zero && batch != IntPtr.Zero
            ? mainMonitor == MonitorFromWindow(batch, 2) : (bool?)null;
        int monitorRank = mainMonitor != IntPtr.Zero
            ? visible.FindAll(hwnd => MonitorFromWindow(hwnd, 2) == mainMonitor).IndexOf(main) : -1;
        return $"Vordergrund={Role(GetForegroundWindow())} Tastaturfokus={Role(focusRoot)} " +
            $"HauptfensterRang={visible.IndexOf(main)} BatchRang={visible.IndexOf(batch)} " +
            $"HauptfensterRangAmMonitor={monitorRank} " +
            $"BatchOwner={Role(batch == IntPtr.Zero ? IntPtr.Zero : GetWindow(batch, 4))} " +
            $"GleicherMonitor={sameMonitor?.ToString() ?? "Entfällt"}";
    }
}
'@
}

$path = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($OutputFile)
$stream = [IO.FileStream]::new($path, [IO.FileMode]::CreateNew)
try {
    $writer = [IO.StreamWriter]::new($stream, [Text.UTF8Encoding]::new($false))
    try {
        $writer.AutoFlush = $true
        $writer.WriteLine("Cut Assistant Next $($target.MainModule.FileVersionInfo.FileVersion)")
        Write-Host "Fensterprobe läuft für $Seconds Sekunden. Ergebnisdatei $path"
        $deadline = [Diagnostics.Stopwatch]::StartNew()
        $last = $null
        while ($deadline.Elapsed.TotalSeconds -lt $Seconds -and -not $target.HasExited) {
            $current = [CanBatchWindowTrace]::Sample([uint32]$ProcessId)
            if ($current -ne $last) {
                $writer.WriteLine(('{0:O} {1}' -f [DateTimeOffset]::Now, $current))
                $last = $current
            }
            Start-Sleep -Milliseconds 40
        }
    }
    finally { $writer.Dispose() }
}
finally { $stream.Dispose() }
