using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Interop;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.ViewModels;

namespace CutAssistantNext.App;

public partial class MainWindow
{
    private PlaybackShortcuts _shortcuts = PlaybackShortcuts.Load(PlaybackShortcuts.DefaultPath);
    private readonly HashSet<Key> _secondsJumpKeys = [];
    private Key _navigationKey;
    private Key _pendingStandaloneKey;
    private ShortcutGesture _heldGesture;
    private Button? _navigationButton;
    private readonly FrameWheelInput _frameWheel = new();
    private bool _drainingFrameWheel;
    private VideoWheelMessageBridge? _videoWheelBridge;

    private void InitializeSecondsJump()
    {
        PreviewKeyUp += Navigation_PreviewKeyUp;
        PreviewMouseWheel += Video_PreviewMouseWheel;
        VideoHost.MessageHook += VideoWindow_MessageHook;
        VideoHost.VideoWindowHandleCreated += (_, _) => AttachVideoWheelBridge();
        VideoHost.VideoWindowHandleDestroying += (_, _) =>
        {
            _videoWheelBridge?.Dispose();
            _videoWheelBridge = null;
        };
        if (VideoHost.IsVideoWindowReady) AttachVideoWheelBridge();
        PreviewLostKeyboardFocus += (_, _) => StopSecondsJump();
        Deactivated += (_, _) =>
        {
            _secondsJumpKeys.Clear();
            StopSecondsJump();
        };
        PlaybackControls.IsEnabledChanged += (_, _) =>
        {
            if (!PlaybackControls.IsEnabled) StopSecondsJump();
        };
        _playbackViewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(PlaybackViewModel.CanStepFrame) or nameof(PlaybackViewModel.CanSeek))
                _videoWheelBridge?.SetEnabled(_playbackViewModel.CanStepFrame && _playbackViewModel.CanSeek);
            if (e.PropertyName == nameof(PlaybackViewModel.CanSeek) && !_playbackViewModel.CanSeek)
                StopSecondsJump();
        };
    }

    private void AttachVideoWheelBridge()
    {
        var host = VideoHost.VideoWindowHandle;
        var main = new WindowInteropHelper(this).Handle;
        if (host == 0 || main == 0 || _videoWheelBridge is not null) return;
        _videoWheelBridge = new VideoWheelMessageBridge(host,
            (x, y) => MpvVideoHost.IsForegroundWindow(main) && MpvVideoHost.IsNativeVideoWindowAt(host, x, y),
            message => _logger.Error(message, new InvalidOperationException(message)));
        _videoWheelBridge.SetEnabled(_playbackViewModel.CanStepFrame && _playbackViewModel.CanSeek);
    }

    private bool CanNavigate(PlaybackShortcut action) => !_isClosed && !_mediaLoadInProgress && !_frameLoupeOpening &&
        IsEnabled && PlaybackControls.IsEnabled && !_playerFrameSearch.IsNavigating && !_keyframeNavigation.IsNavigating &&
        !_playbackViewModel.IsSeeking && (action switch
        {
            PlaybackShortcut.FrameBackward or PlaybackShortcut.FrameForward => _playbackViewModel.CanStepFrame,
            PlaybackShortcut.KeyframeBackward => _keyframeNavigation.CanPrevious,
            PlaybackShortcut.KeyframeForward => _keyframeNavigation.CanNext,
            PlaybackShortcut.ShuffleBackward or PlaybackShortcut.ShuffleForward =>
                !_schnittshuffleSeeking && _cutPlanViewModel.CanShuffleBoundaries && _playbackViewModel.CanSeek,
            _ => _playbackViewModel.CanSeek
        });

    internal bool TryHandleSecondsJumpKey(KeyEventArgs e, ModifierKeys modifiers, Func<Key, bool>? isDown = null)
    {
        if (e.Handled || IsPlaybackTextInput(e.OriginalSource as DependencyObject) ||
            IsPlaybackTextInput(Keyboard.FocusedElement as DependencyObject)) return false;
        if (_secondsJumpKeys.Contains(e.Key)) return true;
        var action = _shortcuts.Match(e.Key, modifiers, isDown);
        if (action is not (PlaybackShortcut.SecondsBackward or PlaybackShortcut.SecondsForward)) return false;
        if (!e.IsRepeat)
        {
            _secondsJumpKeys.Add(e.Key);
            if (CanNavigate(action.Value)) _ = HoldNavigationKeyAsync(action.Value, e.Key);
        }
        return true;
    }

    private async Task HoldNavigationKeyAsync(PlaybackShortcut action, Key key)
    {
        if (_navigationKey != Key.None || _navigationButton is not null) return;
        _navigationKey = key;
        _heldGesture = _shortcuts[action];
        try
        {
            await _secondsJump.HoldAsync((int)action, () => _navigationKey == key &&
                Keyboard.IsKeyDown(key) && Keyboard.Modifiers == _heldGesture.Modifiers &&
                (_heldGesture.Prefix == Key.None || Keyboard.IsKeyDown(_heldGesture.Prefix)) &&
                !IsPlaybackTextInput(Keyboard.FocusedElement as DependencyObject) && CanRepeatNavigation(action));
        }
        finally
        {
            if (_navigationKey == key) _navigationKey = Key.None;
        }
    }

    private async void Navigation_PreviewKeyUp(object sender, KeyEventArgs e) =>
        await HandlePlaybackKeyUpAsync(e, Keyboard.Modifiers);

    internal async Task HandlePlaybackKeyUpAsync(KeyEventArgs e, ModifierKeys modifiers)
    {
        var key = e.Key == Key.System ? e.SystemKey : e.Key;
        _secondsJumpKeys.Remove(key);
        if (_navigationKey != Key.None && (key == _navigationKey || key == _heldGesture.Prefix ||
            modifiers != _heldGesture.Modifiers)) StopSecondsJump();

        if (_pendingStandaloneKey == Key.None || key != _pendingStandaloneKey) return;
        _pendingStandaloneKey = Key.None;
        if (e.Handled || modifiers != ModifierKeys.None ||
            IsPlaybackTextInput(e.OriginalSource as DependencyObject) ||
            IsPlaybackTextInput(Keyboard.FocusedElement as DependencyObject)) return;
        if (_shortcuts.Match(key, ModifierKeys.None) is { } action)
            await ExecutePlaybackShortcutAsync(e, action, single: true);
    }

    private bool CanRepeatNavigation(PlaybackShortcut action) => CanNavigate(action) &&
        ((int)action < 0 ? _playbackViewModel.Position > TimeSpan.Zero : _playbackViewModel.Position < _playbackViewModel.Duration);

    private void SecondsJumpButton_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (ReferenceEquals(sender, _navigationButton)) StopSecondsJump();
    }

    private void SecondsJumpButton_LostMouseCapture(object sender, MouseEventArgs e)
    {
        if (ReferenceEquals(sender, _navigationButton)) StopSecondsJump();
    }

    private void StopSecondsJump()
    {
        _pendingStandaloneKey = Key.None;
        _frameWheel.Clear();
        _secondsJump.Stop();
        _navigationKey = Key.None;
        var button = _navigationButton;
        _navigationButton = null;
        if (button?.IsMouseCaptured == true) button.ReleaseMouseCapture();
    }

    private void Video_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
    {
        if (e.Handled || !IsActive || Content is not UIElement root) return;
        var point = e.GetPosition(root);
        var screen = root.PointToScreen(point);
        var windowAtPoint = MpvVideoHost.WindowAtScreenPoint((int)Math.Round(screen.X), (int)Math.Round(screen.Y));
        var main = new WindowInteropHelper(this).Handle;
        e.Handled = TryHandleVideoPreviewWheel(e.Delta, root, point, IsActive, main, windowAtPoint);
    }

    internal bool TryHandleVideoPreviewWheel(int delta, UIElement root, Point point, bool active, nint main, nint windowAtPoint)
    {
        if (!active || !VideoHost.IsVisible || !VideoHost.IsVideoWindowReady) return false;
        var ownedHit = windowAtPoint != 0 && (windowAtPoint == main ||
            MpvVideoHost.IsNativeVideoWindow(VideoHost.VideoWindowHandle, windowAtPoint));
        var inBounds = new Rect(VideoHost.RenderSize).Contains(root.TranslatePoint(point, VideoHost));
        // WPF can receive a wheel hit on the black border around the hosted HWND.
        // Its visual hit test also accounts for clipping and controls drawn across the preview.
        var visual = ownedHit && inBounds ? root.InputHitTest(point) : null;
        var videoHit = ReferenceEquals(visual, VideoDropBorder) || ReferenceEquals(visual, VideoHost);
        return videoHit && TryNavigateWithFrameWheel(delta);
    }

    private nint VideoWindow_MessageHook(nint hwnd, int message, nint wParam, nint lParam, ref bool handled)
    {
        if (message != VideoWheelMessageBridge.WheelMessage) return 0;
        var x = unchecked((short)lParam);
        var y = unchecked((short)(lParam >> 16));
        var hit = IsActive && VideoHost.IsVideoWindowAt(x, y);
        if (hit)
            handled = TryNavigateWithFrameWheel(unchecked((short)(wParam >> 16)));
        return 0;
    }

    internal bool TryNavigateWithFrameWheel(int delta)
    {
        if (delta == 0 || !_playbackViewModel.CanSeek || !CanNavigate(PlaybackShortcut.FrameForward) || _schnittshuffleSeeking ||
            (!_drainingFrameWheel && _secondsJump.IsBusy))
            return false;

        _frameWheel.Add(delta);
        if (!_drainingFrameWheel) _ = DrainFrameWheelAsync();
        return true;
    }

    private async Task DrainFrameWheelAsync()
    {
        _drainingFrameWheel = true;
        try
        {
            while (_frameWheel.TryTake(out var direction))
            {
                var action = direction > 0 ? PlaybackShortcut.FrameForward : PlaybackShortcut.FrameBackward;
                if (!CanRepeatNavigation(action))
                {
                    _frameWheel.Clear();
                    break;
                }
                await _secondsJump.JumpOnceAsync((int)action);
            }
        }
        finally
        {
            _drainingFrameWheel = false;
        }
    }

    private Task ExecuteNavigationAsync(int code) => ExecutePlaybackActionAsync(async () =>
    {
        try
        {
            var token = _mediaInputCancellation.Token;
            switch ((PlaybackShortcut)code)
            {
                case PlaybackShortcut.ShuffleBackward:
                case PlaybackShortcut.ShuffleForward:
                    await SeekSchnittshuffleAsync(forward: code > 0);
                    break;
                case PlaybackShortcut.FrameBackward: await _playbackViewModel.StepBackwardAsync(token); break;
                case PlaybackShortcut.FrameForward: await _playbackViewModel.StepForwardAsync(token); break;
                case PlaybackShortcut.KeyframeBackward:
                case PlaybackShortcut.KeyframeForward: await _keyframeNavigation.JumpAsync(Math.Sign(code)); break;
                default: await _playbackViewModel.JumpAsync(Math.Sign(code), token); break;
            }
        }
        catch
        {
            StopSecondsJump();
            throw;
        }
    });

    private void SecondsJumpButton_Click(object sender, RoutedEventArgs e) => NavigationButton_Click(sender, e);

    private async void NavigationButton_Click(object sender, RoutedEventArgs e)
    {
        if (sender is not Button button) return;
        var action = button == JumpBackwardButton ? PlaybackShortcut.SecondsBackward :
            button == JumpForwardButton ? PlaybackShortcut.SecondsForward :
            button == StepBackwardButton ? PlaybackShortcut.FrameBackward :
            button == StepForwardButton ? PlaybackShortcut.FrameForward :
            button == PreviousKeyframeButton ? PlaybackShortcut.KeyframeBackward : PlaybackShortcut.KeyframeForward;

        if (!CanNavigate(action)) return;
        if (!button.IsMouseCaptured || Mouse.LeftButton != MouseButtonState.Pressed)
        {
            await _secondsJump.JumpOnceAsync((int)action);
            return;
        }
        if (_navigationButton is not null || _navigationKey != Key.None) return;
        _navigationButton = button;
        await _secondsJump.HoldAsync((int)action, () => button.IsMouseCaptured &&
            Mouse.LeftButton == MouseButtonState.Pressed && CanRepeatNavigation(action));
    }

    private void ShortcutSettingsMenuItem_Click(object sender, RoutedEventArgs e)
    {
        StopSecondsJump();
        var dialog = new ShortcutSettingsDialog(_shortcuts) { Owner = this };
        if (dialog.ShowDialog() != true) return;
        _shortcuts = dialog.Shortcuts;
        UpdateShortcutTooltips();
    }

    private void UpdateShortcutTooltips()
    {
        string Caption(PlaybackShortcut action)
        {
            var definition = PlaybackShortcuts.Definitions.First(d => d.Action == action);
            var binding = _shortcuts[action];
            return binding.Key == Key.None ? definition.Name : $"{definition.Name} ({binding})";
        }
        var cancel = _shortcuts[PlaybackShortcut.CancelCut].ToString();
        _cutPlanViewModel.UpdateCancelCutGesture(cancel);
        PendingStartLabel.ToolTip = $"{cancel} verwirft den offenen Anfang samt Vorschau.";
        PlayPauseButton.ToolTip = Caption(PlaybackShortcut.TogglePlayback);
        OpenBatchCanButton.ToolTip = Caption(PlaybackShortcut.OpenBatchCan);
        JumpBackwardButton.ToolTip = Caption(PlaybackShortcut.SecondsBackward);
        JumpForwardButton.ToolTip = Caption(PlaybackShortcut.SecondsForward);
        JumpSecondsPicker.ToolTip = $"{Caption(PlaybackShortcut.DecreaseJumpSeconds)} / {Caption(PlaybackShortcut.IncreaseJumpSeconds)}";
        StepBackwardButton.ToolTip = Caption(PlaybackShortcut.FrameBackward);
        StepForwardButton.ToolTip = Caption(PlaybackShortcut.FrameForward);
        var previousCut = Caption(PlaybackShortcut.ShuffleBackward);
        var nextCut = Caption(PlaybackShortcut.ShuffleForward);
        SchnittshuffleStartButton.ToolTip = previousCut;
        SchnittshuffleEndButton.ToolTip = nextCut;
        AutomationProperties.SetName(SchnittshuffleStartButton, previousCut);
        AutomationProperties.SetName(SchnittshuffleEndButton, nextCut);
        CutStartButton.ToolTip = Caption(PlaybackShortcut.CutStart);
        CutEndButton.ToolTip = Caption(PlaybackShortcut.CutEnd);
        VideoStartButton.ToolTip = Caption(PlaybackShortcut.VideoStart);
        VideoEndButton.ToolTip = Caption(PlaybackShortcut.VideoEnd);
        _keyframeNavigation.UpdateShortcutCaptions(Caption(PlaybackShortcut.KeyframeBackward), Caption(PlaybackShortcut.KeyframeForward));
        _viewModel.UpdateFrameLoupeCaption(_shortcuts[PlaybackShortcut.FrameLoupe] == new ShortcutGesture(Key.F, ModifierKeys.Shift)
            ? "Frame-Lupe öffnen (Shift+F)" : Caption(PlaybackShortcut.FrameLoupe));
    }
}
