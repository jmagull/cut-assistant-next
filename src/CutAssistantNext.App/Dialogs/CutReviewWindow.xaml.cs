using System.ComponentModel;
using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Media.Playback;
using CutAssistantNext.Core.Logging;

namespace CutAssistantNext.App.Dialogs;

internal partial class CutReviewWindow : GeometryWindow
{
    private readonly CutReviewViewModel _viewModel;
    private readonly TaskCompletionSource<nint> _handle = new(TaskCreationOptions.RunContinuationsAsynchronously);
    private Task? _closeTask;
    private bool _allowClose;
    private bool _sliderDragging;
    private CutReviewContext? _context;
    private bool _reviewReady;
    private bool _reviewFailed;
    private bool _cancelApproval;
    private int _pendingOperations;
    private int _reviewVersion;

    internal CutReviewWindow(IMediaPlayerService player, IAppLogger? logger = null,
        PlaybackViewModel? centralPlayback = null)
    {
        _viewModel = new CutReviewViewModel(player, logger: logger, centralPlayback: centralPlayback);
        InitializeComponent();
        DataContext = _viewModel;
        VideoHost.VideoWindowHandleCreated += VideoHost_HandleCreated;
        Closing += Window_Closing;
        _viewModel.PropertyChanged += ReviewStateChanged;
        _viewModel.Playback.PropertyChanged += ReviewStateChanged;
        if (VideoHost.IsVideoWindowReady) VideoHost_HandleCreated(null, EventArgs.Empty);
    }

    internal bool ReturnActivationToOwner { get; private set; }
    internal bool IsClosing => _viewModel.IsClosing;
    internal CutReviewContext? Context => _context;
    internal async Task ReviewAsync(CutReviewContext context, int index)
    {
        if (IsClosing) return;
        var version = ++_reviewVersion;
        _context = context;
        _reviewReady = false;
        _reviewFailed = false;
        context.SetReady(false);
        UpdateApproval();
        var success = await RunAsync(async () =>
        {
            var handle = await _handle.Task.WaitAsync(_viewModel.LifetimeToken);
            await _viewModel.ReviewAsync(context.Completion, index, handle);
        });
        if (version != _reviewVersion || IsClosing) return;
        _reviewReady = success && !_reviewFailed && _viewModel.IsReadyForApproval(context.Completion);
        context.SetReady(_reviewReady);
        UpdateApproval();
    }

    private bool CanApprove => !IsClosing && _pendingOperations == 0 && _reviewReady && !_reviewFailed &&
        _context is { CanApprove: true } context && _viewModel.IsReadyForApproval(context.Completion);

    private void UpdateApproval()
    {
        ApproveButton.IsEnabled = CanApprove;
        ApproveButton.Visibility = _context is { OffersApproval: true } ? Visibility.Visible : Visibility.Collapsed;
        PersonalReviewText.Text = _context is { OffersApproval: true } context
            ? context.Completion.PersonalReviewStatus +
              (context.Completion.ReviewIdentity is null ? "\nAusgabeidentität fehlt – Freigabe nicht möglich." : string.Empty) +
              (context.ApprovalNotice is { } notice ? "\n" + notice : string.Empty)
            : string.Empty;
    }

    private void ReviewStateChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (_context is not null && (_viewModel.Playback.State == MediaPlayerState.Error ||
            !string.IsNullOrWhiteSpace(_viewModel.Playback.ErrorMessage)))
        {
            _reviewFailed = true;
            _context.SetReady(false);
        }
        UpdateApproval();
    }

    private void VideoHost_HandleCreated(object? sender, EventArgs e) =>
        _handle.TrySetResult(VideoHost.VideoWindowHandle);

    private async Task<bool> RunAsync(Func<Task> action)
    {
        if (IsClosing) return false;
        var version = _reviewVersion;
        _pendingOperations++;
        UpdateApproval();
        ErrorText.Text = string.Empty;
        try { await action(); return !IsClosing; }
        catch (OperationCanceledException) when (IsClosing) { }
        catch (Exception exception)
        {
            if (!IsClosing && version == _reviewVersion)
            {
                _reviewFailed = true;
                _context?.SetReady(false);
                ErrorText.Text = $"Kontrolle nicht möglich: {exception.Message}";
            }
        }
        finally { _pendingOperations--; UpdateApproval(); }
        return false;
    }

    private async void ReviewAudio_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
    {
        if (_viewModel.IsIdle && ReviewAudio.SelectedItem is PlayerAudioTrack track && track.Id != _viewModel.SelectedAudioTrack?.Id)
            await RunAsync(() => _viewModel.SelectAudioAsync(track));
    }

    private async void PreviousButton_Click(object sender, RoutedEventArgs e) =>
        await RunAsync(() => _viewModel.MoveAsync(-1, VideoHost.VideoWindowHandle));
    private async void NextButton_Click(object sender, RoutedEventArgs e) =>
        await RunAsync(() => _viewModel.MoveAsync(1, VideoHost.VideoWindowHandle));
    private async void PlayButton_Click(object sender, RoutedEventArgs e) =>
        await RunAsync(_viewModel.TogglePlaybackAsync);
    private void CloseButton_Click(object sender, RoutedEventArgs e) => Close();

    private async void ApproveButton_Click(object sender, RoutedEventArgs e)
    {
        if (!CanApprove || _context is not { } context || _closeTask is not null) return;
        await (_closeTask = CloseCoreAsync(wasActive: IsActive, approval: context));
    }

    private async void PositionSlider_MouseDown(object sender, MouseButtonEventArgs e)
    {
        if (IsClosing || !_viewModel.IsIdle || !_viewModel.Playback.CanSeek) return;
        if (PositionSlider.Template?.FindName("PART_Track", PositionSlider) is Track track &&
            track.Thumb is not null && e.OriginalSource is DependencyObject source &&
            !ReferenceEquals(source, track.Thumb) && !track.Thumb.IsAncestorOf(source))
        {
            e.Handled = true;
            var value = track.ValueFromPoint(e.GetPosition(track));
            if (double.IsFinite(value))
                await RunAsync(() => _viewModel.SeekAsync(TimeSpan.FromSeconds(Math.Clamp(value, 0, PositionSlider.Maximum))));
            return;
        }
        _sliderDragging = true;
        _viewModel.Playback.BeginSeek();
    }

    private void PositionSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (_sliderDragging) _viewModel.Playback.UpdateSeekPosition(e.NewValue);
    }

    private async void PositionSlider_MouseUp(object sender, MouseButtonEventArgs e)
    {
        if (!_sliderDragging) return;
        var position = _viewModel.Playback.TimelinePositionSeconds;
        _sliderDragging = false;
        await RunAsync(() => _viewModel.SeekAsync(TimeSpan.FromSeconds(position)));
    }

    private async void PositionSlider_LostMouseCapture(object sender, MouseEventArgs e)
    {
        // Thumb releases capture before mouse-up. Commit once rather than lose the preview.
        if (_sliderDragging)
        {
            var position = _viewModel.Playback.TimelinePositionSeconds;
            _sliderDragging = false;
            await RunAsync(() => _viewModel.SeekAsync(TimeSpan.FromSeconds(position)));
        }
    }

    private async void PositionSlider_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        double? seconds = e.Key switch
        {
            Key.Left or Key.Down => _viewModel.Playback.PositionSeconds - 1,
            Key.Right or Key.Up => _viewModel.Playback.PositionSeconds + 1,
            Key.PageDown => _viewModel.Playback.PositionSeconds - 10,
            Key.PageUp => _viewModel.Playback.PositionSeconds + 10,
            Key.Home => 0,
            Key.End => _viewModel.Playback.DurationSeconds,
            _ => null
        };
        if (!seconds.HasValue || !_viewModel.IsIdle || !_viewModel.Playback.CanSeek) return;
        e.Handled = true;
        await RunAsync(() => _viewModel.SeekAsync(TimeSpan.FromSeconds(
            Math.Clamp(seconds.Value, 0, _viewModel.Playback.DurationSeconds))));
    }

    private void Window_PreviewKeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key == Key.Escape) { e.Handled = true; Close(); }
    }

    private async void Window_Closing(object? sender, CancelEventArgs e)
    {
        if (_allowClose) return;
        e.Cancel = true;
        _cancelApproval = true;
        await (_closeTask ??= CloseCoreAsync(wasActive: IsActive));
    }

    internal Task CloseSafelyAsync()
    {
        _cancelApproval = true;
        return _closeTask ??= CloseCoreAsync(wasActive: false);
    }

    private async Task CloseCoreAsync(bool wasActive, CutReviewContext? approval = null)
    {
        string? approvalError = null;
        try
        {
            var disposal = _viewModel.DisposeAsync();
            // Close may have been called from Closing; let that event return first.
            await Task.Yield();
            await disposal;
            // No personal approval derives from Closed. Only the explicit button
            // supplies this immutable context, and only a successful player
            // disposal followed by current output validation can commit it.
            if (approval is not null && !_cancelApproval && !_reviewFailed)
            {
                if (!await approval.ApproveAsync(() => !_cancelApproval && !_reviewFailed &&
                    ReferenceEquals(_context, approval)) && !_cancelApproval)
                    approvalError = "Der geprüfte Schnittstand ist nicht mehr freigabefähig.";
            }
            else if (approval is not null && !_cancelApproval)
                approvalError = "Der Kontrollplayer meldete einen Fehler. Keine persönliche Freigabe.";
        }
        catch (Exception exception)
        {
            System.Diagnostics.Debug.WriteLine($"Kontrollplayer konnte nicht freigegeben werden: {exception.Message}");
            _context?.SetReady(false);
            if (approval is not null && !_cancelApproval)
                approvalError = $"Persönliche Freigabe nicht möglich: {exception.Message}";
        }
        finally
        {
            VideoHost.VideoWindowHandleCreated -= VideoHost_HandleCreated;
            _viewModel.PropertyChanged -= ReviewStateChanged;
            _viewModel.Playback.PropertyChanged -= ReviewStateChanged;
            Closing -= Window_Closing;
            // Check again after disposal: the user may have activated another window in the meantime.
            ReturnActivationToOwner = wasActive && IsActive;
            _allowClose = true;
            Close();
            if (approvalError is not null) approval?.ReportError(approvalError);
        }
    }
}
