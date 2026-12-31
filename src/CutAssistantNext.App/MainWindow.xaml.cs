using System.ComponentModel;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using CutAssistantNext.App.Controls;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Naming;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Analysis;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.App.Settings;
using CutAssistantNext.App.State;
using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Editing;
using CutAssistantNext.Core.Logging;
using CutAssistantNext.Core.Media;
using CutAssistantNext.Core.Naming;
using CutAssistantNext.Cutlists.Compatibility;
using CutAssistantNext.Cutlists.Editing;
using CutAssistantNext.Cutlists.IO;
using CutAssistantNext.Cutlists.Model;
using CutAssistantNext.Media.Analysis;
using CutAssistantNext.Media.Cutting;
using CutAssistantNext.Media.Playback;
using Microsoft.Win32;

namespace CutAssistantNext.App;

public partial class MainWindow : GeometryWindow
{
    private readonly IAppLogger _logger;
    private readonly WindowSettingsStore _windowSettingsStore;
    private readonly MainWindowViewModel _viewModel;
    private readonly IMediaPlayerService _mediaPlayerService;
    private readonly PlaybackViewModel _playbackViewModel;
    private readonly KeyframeNavigationViewModel _keyframeNavigation;
    private readonly PlayerFrameSearchViewModel _playerFrameSearch;
    private readonly CutPlanViewModel _cutPlanViewModel;
    private readonly CutReviewController _cutReviewController;
    private readonly SecondsJumpRepeat _secondsJump;
    private CutNamingState? _cutNamingState;
    private string? _loadedCutlistAuthor;
    private string? _loadedIntendedCutApplicationName;
    private string? _lastSuccessfulCutMediaPath;
    private CutEngineKind? _lastSuccessfulCutEngine;
    private string? _lastCutAudioNotice;
    private string? _lastSavedCutlistFilePath;
    private readonly CutlistWorkState _cutlistWork = new();
    private bool _cutlistUploadInProgress;
    private bool _cutlistSearchInProgress;
    private bool _mediaLoadInProgress;
    private bool _frameLoupeOpening;
    private bool _otrCanSettingsOpening;
    private bool _cutOutputOpening;
    private bool _timelineSliderDragging;

    private Task? _mediaPlayerInitializationTask;
    private bool _isClosed;
    private bool _shutdownStarted;
    private bool _allowClose;

    public MainWindow()
        : this(NullAppLogger.Instance)
    {
    }

    internal MainWindow(IAppLogger logger, string[]? startupArguments = null, string? startupDirectory = null)
    {
        _logger = logger
            ?? throw new ArgumentNullException(nameof(logger));

        InitializeComponent();

        _windowSettingsStore =
            new WindowSettingsStore();

        _mediaPlayerService =
            new MpvMediaPlayerService(_logger, keepOpenAtEnd: true);

        _playbackViewModel =
            new PlaybackViewModel(_mediaPlayerService);
        _playbackViewModel.RestoreJumpSeconds(_windowSettingsStore.Load()?.SeekStepSeconds);
        _cutReviewController = new CutReviewController(this, _logger, centralPlayback: _playbackViewModel);
        _secondsJump = new SecondsJumpRepeat(ExecuteNavigationAsync);

        _keyframeNavigation = new KeyframeNavigationViewModel(_playbackViewModel);
        _playerFrameSearch = new PlayerFrameSearchViewModel(_playbackViewModel);

        _cutPlanViewModel =
            new CutPlanViewModel();

        var ffmpegSettingsStore =
            new FfmpegSettingsStore();

        _viewModel = new MainWindowViewModel(
            new ConfiguredFfprobeRunner(
                ffmpegSettingsStore.Load,
                ffprobePath =>
                    new FfprobeRunner(
                        ffprobePath)),
            _logger);

        DataContext = _viewModel;
        PlaybackControls.DataContext = _playbackViewModel;
        PlayerFrameSearchControls.DataContext = _playerFrameSearch;
        KeyframeButtons.DataContext = _keyframeNavigation;
        KeyframeIndicator.DataContext = _keyframeNavigation;
        CutPlanSection.DataContext = _cutPlanViewModel;
        CutTimelineTrack.DataContext = _cutPlanViewModel;
        SchnittshuffleControls.DataContext = _cutPlanViewModel;
        Power2EditingDock.DataContext = _cutPlanViewModel;
        TimelineSlider.ValueChanged += (_, _) => UpdateProjectedCutPosition();
        _cutPlanViewModel.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(CutPlanViewModel.EstimatedOutputDurationText)) UpdateProjectedCutPosition();
            RefreshCutlistEditorialAction();
        };

        VideoHost.VideoWindowHandleCreated +=
            VideoHost_VideoWindowHandleCreated;

        Closing += MainWindow_Closing;
        Closed += (_, _) => CutlistFeedback.Clear();
        PreviewKeyDown += MainWindow_PreviewKeyDown;
        InitializeSecondsJump();
        UpdateShortcutTooltips();
        InitializeCutEngineRecommendation();

        InitializeAppearance();
        InitializeMediaInput(startupArguments ?? [], startupDirectory ?? Environment.CurrentDirectory);

        if (VideoHost.IsVideoWindowReady)
        {
            _ = EnsureMediaPlayerInitializedAsync();
        }
    }

    private async void VideoHost_VideoWindowHandleCreated(
        object? sender,
        EventArgs e)
    {
        RegisterVideoDropTarget();
        await EnsureMediaPlayerInitializedAsync();
    }

    private Task EnsureMediaPlayerInitializedAsync()
    {
        if (_isClosed ||
            !VideoHost.IsVideoWindowReady)
        {
            return Task.CompletedTask;
        }

        _mediaPlayerInitializationTask ??=
            InitializeMediaPlayerCoreAsync(
                VideoHost.VideoWindowHandle);

        return _mediaPlayerInitializationTask;
    }

    private async Task InitializeMediaPlayerCoreAsync(
        nint videoWindowHandle)
    {
        try
        {
            await _mediaPlayerService.InitializeAsync(
                videoWindowHandle);

            var windowSettings =
                _windowSettingsStore.Load();

            if (windowSettings?.Volume is double savedVolume &&
                double.IsFinite(savedVolume))
            {
                await _playbackViewModel.SetVolumeAsync(
                    savedVolume);
            }
        }
        catch (Exception exception)
        {
            if (!_isClosed)
            {
                MessageBox.Show(
                    this,
                    $"libmpv konnte nicht initialisiert werden:" +
                    $"{Environment.NewLine}{exception.Message}",
                    "Wiedergabeinitialisierung fehlgeschlagen",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }

    private async void MainWindow_Closing(
        object? sender,
        CancelEventArgs e)
    {
        if (_allowClose)
        {
            return;
        }

        e.Cancel = true;

        if (_shutdownStarted || _ratingTransitionInProgress)
        {
            return;
        }

        StopSecondsJump();
        if (_cutlistWork.NeedsProtection(_cutPlanViewModel) &&
            !(MediaReplacementPrompt?.Invoke() ?? MessageBox.Show(this,
                "CAN schließen und die ungesicherte Schnittarbeit verwerfen? Bitte bei Bedarf zuerst die Cutlist speichern.",
                "Ungesicherte Schnittarbeit", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes))
            return;
        if (!ConfirmBatchDeparture()) return;

        _shutdownStarted = true;
        _isClosed = true;
        CutlistFeedback.Clear();
        _mediaInputCancellation.Cancel();
        ClearBatchEditorRevision();
        _videoDropTarget?.Dispose();
        CommitGeometry();

        VideoHost.VideoWindowHandleCreated -=
            VideoHost_VideoWindowHandleCreated;

        PreviewKeyDown -= MainWindow_PreviewKeyDown;


        if (_autoBatchSelectionWindow is { } autoSelection) await autoSelection.CloseFromOwnerAsync();
        if (_batchCutWindow is not null) await _batchCutWindow.CloseFromOwnerAsync();
        await CloseSpotlightSafelyAsync();
        await _cutReviewController.CloseAsync();
        _playerFrameSearch.Dispose();
        _keyframeNavigation.Dispose();
        _playbackViewModel.Dispose();

        try
        {
            if (_mediaPlayerInitializationTask is not null)
            {
                await _mediaPlayerInitializationTask;
            }

            await _mediaPlayerService.DisposeAsync();
        }
        catch (Exception exception)
        {
            System.Diagnostics.Debug.WriteLine(
                $"Fehler beim Freigeben von libmpv: " +
                $"{exception.Message}");
        }
        finally
        {
            _mediaInputCancellation.Dispose();
            _allowClose = true;

            Closing -= MainWindow_Closing;

            _ = Dispatcher.BeginInvoke(new Action(Close));
        }
    }

    private protected override WindowSettingsStore GeometryStore => _windowSettingsStore;

    private protected override WindowSettings SupplementGeometry(WindowSettings geometry) =>
        geometry with { Volume = _playbackViewModel.Volume, SeekStepSeconds = _playbackViewModel.JumpSecondsSetting };

    private void UpdateProjectedCutPosition()
    {
        var seconds = TimelineSlider.Value;
        var position = seconds <= 0 ? TimeSpan.Zero :
            seconds >= TimeSpan.MaxValue.TotalSeconds ? TimeSpan.MaxValue : TimeSpan.FromSeconds(seconds);
        ProjectedCutPositionText.Text = _cutPlanViewModel.FormatOutputPosition(position);
    }

    private async void TimelineSlider_PreviewMouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (!IsInitialized || _isClosed || _mediaLoadInProgress || !_playbackViewModel.CanSeek)
        {
            return;
        }

        if (_playbackViewModel.IsSeeking)
        {
            e.Handled = true;
            return;
        }

        if (TimelineSlider.Template?.FindName("PART_Track", TimelineSlider) is not Track track ||
            track.Thumb is null ||
            e.OriginalSource is DependencyObject source &&
            (ReferenceEquals(source, track.Thumb) || track.Thumb.IsAncestorOf(source)))
        {
            _timelineSliderDragging = true;
            _playbackViewModel.BeginSeek();
            return;
        }

        var positionSeconds = track.ValueFromPoint(e.GetPosition(track));
        if (!double.IsFinite(positionSeconds))
        {
            return;
        }

        _timelineSliderDragging = false;
        e.Handled = true;
        await ExecutePlaybackActionAsync(() =>
            _playbackViewModel.SeekToAsync(TimeSpan.FromSeconds(positionSeconds)));
    }

    private async void CutTimelineTrack_SeekRequested(
        object? sender,
        TimelineSeekRequestedEventArgs e)
    {
        if (!IsInitialized || _isClosed || _mediaLoadInProgress)
        {
            return;
        }

        await ExecutePlaybackActionAsync(() =>
            _playbackViewModel.SeekToAsync(e.Position));
    }

    private void TimelineSlider_ValueChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double> e)
    {
        if (!IsInitialized)
        {
            return;
        }

        _playbackViewModel.UpdateSeekPosition(
            e.NewValue);
    }

    private async void TimelineSlider_PreviewMouseLeftButtonUp(
        object sender,
        MouseButtonEventArgs e)
    {
        if (!IsInitialized || !_timelineSliderDragging)
        {
            return;
        }

        _timelineSliderDragging = false;
        await ExecutePlaybackActionAsync(
            () => _playbackViewModel.CommitSeekAsync());
    }

    private async void VolumeSlider_ValueChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double> e)
    {
        if (!IsInitialized ||
            !_playbackViewModel.CanSetVolume)
        {
            return;
        }

        await ExecutePlaybackActionAsync(
            () => _playbackViewModel.SetVolumeAsync(
                e.NewValue));
    }

    private async void MainWindow_PreviewKeyDown(object sender, KeyEventArgs e) =>
        await HandlePlaybackKeyDownAsync(e, Keyboard.Modifiers, Keyboard.IsKeyDown);

    internal async Task HandlePlaybackKeyDownAsync(KeyEventArgs e, ModifierKeys modifiers, Func<Key, bool>? isDown = null)
    {
        if (e.Key != _pendingStandaloneKey || modifiers != ModifierKeys.None) _pendingStandaloneKey = Key.None;
        if (e.Handled || IsPlaybackTextInput(e.OriginalSource as DependencyObject) ||
            IsPlaybackTextInput(Keyboard.FocusedElement as DependencyObject)) return;

        var action = _shortcuts.Match(e.Key, modifiers, isDown);
        if (modifiers == ModifierKeys.None && action is not null && _shortcuts.IsArrowPrefix(e.Key))
        {
            // Give the arrow chord priority when its prefix also has a standalone binding.
            if (!e.IsRepeat) _pendingStandaloneKey = e.Key;
            e.Handled = true;
            return;
        }

        if (TryHandleSecondsJumpKey(e, modifiers, isDown))
        {
            e.Handled = true;
            return;
        }

        if (action is { } shortcut) await ExecutePlaybackShortcutAsync(e, shortcut, single: false);
    }

    private async Task ExecutePlaybackShortcutAsync(KeyEventArgs e, PlaybackShortcut action, bool single)
    {
        if (action == PlaybackShortcut.OpenBatchCan)
        {
            e.Handled = true;
            if (!e.IsRepeat && !_isClosed && IsEnabled) ShowBatchCutWindow();
            return;
        }

        if (action == PlaybackShortcut.CancelCut && !_mediaLoadInProgress && !_isClosed &&
            IsEnabled && _cutPlanViewModel.PendingStart.HasValue)
        {
            _cutPlanViewModel.CancelPendingStart();
            e.Handled = true;
            return;
        }

        if (action is PlaybackShortcut.CutStart or PlaybackShortcut.CutEnd or PlaybackShortcut.VideoStart or PlaybackShortcut.VideoEnd)
        {
            e.Handled = true;
            if (e.IsRepeat || _isClosed || _mediaLoadInProgress || _frameLoupeOpening || !IsEnabled ||
                _playerFrameSearch.IsNavigating || _keyframeNavigation.IsNavigating || _playbackViewModel.IsSeeking) return;
            var button = action switch
            {
                PlaybackShortcut.CutStart => CutStartButton,
                PlaybackShortcut.CutEnd => CutEndButton,
                PlaybackShortcut.VideoStart => VideoStartButton,
                _ => VideoEndButton
            };
            // Invoke the same guarded action as the existing button, independent of its layout host.
            if (button.IsEnabled) button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            return;
        }

        if (action is PlaybackShortcut.IncreaseJumpSeconds or PlaybackShortcut.DecreaseJumpSeconds)
        {
            if (_isClosed || _mediaLoadInProgress || !IsEnabled || !PlaybackControls.IsEnabled ||
                !_playbackViewModel.CanSeek) return;
            e.Handled = true;
            if (!e.IsRepeat) _playbackViewModel.ChangeJumpPreset(action == PlaybackShortcut.IncreaseJumpSeconds);
            return;
        }

        if (_playerFrameSearch.IsNavigating) return;
        if (action is PlaybackShortcut.FrameBackward or PlaybackShortcut.FrameForward or
            PlaybackShortcut.KeyframeBackward or PlaybackShortcut.KeyframeForward or
            PlaybackShortcut.SecondsBackward or PlaybackShortcut.SecondsForward or
            PlaybackShortcut.ShuffleBackward or PlaybackShortcut.ShuffleForward)
        {
            if (!CanNavigate(action)) return;
            e.Handled = true;
            if (!e.IsRepeat)
            {
                if (single) await _secondsJump.JumpOnceAsync((int)action);
                else await HoldNavigationKeyAsync(action, e.Key);
            }
            return;
        }

        if (action == PlaybackShortcut.FrameLoupe)
        {
            e.Handled = true;
            if (!e.IsRepeat) await OpenFrameLoupeAsync();
        }
        if (action == PlaybackShortcut.TogglePlayback && _playbackViewModel.CanTogglePlayback)
        {
            e.Handled = true;
            if (!e.IsRepeat) await ExecutePlaybackActionAsync(() => _playbackViewModel.TogglePlaybackAsync());
        }
    }

    internal Task? TryHandleKeyframeShortcutAsync(KeyEventArgs e, ModifierKeys modifiers)
    {
        if (e.Handled || IsPlaybackTextInput(e.OriginalSource as DependencyObject) ||
            IsPlaybackTextInput(Keyboard.FocusedElement as DependencyObject)) return null;
        var action = _shortcuts.Match(e.Key, modifiers, Keyboard.IsKeyDown);
        if (action is not (PlaybackShortcut.KeyframeBackward or PlaybackShortcut.KeyframeForward) ||
            !CanNavigate(action.Value)) return null;
        e.Handled = true;
        return e.IsRepeat ? Task.CompletedTask : HoldNavigationKeyAsync(action.Value, e.Key);
    }

    internal static bool IsPlaybackTextInput(DependencyObject? source)
    {
        for (var node = source; node is not null; node = node is Visual || node is System.Windows.Media.Media3D.Visual3D
            ? VisualTreeHelper.GetParent(node) : LogicalTreeHelper.GetParent(node))
            if (node is TextBoxBase or PasswordBox or ComboBox) return true;
        return false;
    }

    private async void PlayButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        await ExecutePlaybackActionAsync(
            () => _playbackViewModel.TogglePlaybackAsync());
    }

    private async void RemoveSegmentsDataGrid_PreviewMouseLeftButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (sender is not DataGrid dataGrid ||
            e.OriginalSource is not DependencyObject source)
        {
            return;
        }

        var clickedRow =
            ItemsControl.ContainerFromElement(
                dataGrid,
                source) as DataGridRow;

        if (clickedRow is null)
        {
            return;
        }

        var clickedCell =
            FindVisualParent<DataGridCell>(
                source);

        // Do not intercept text focus or editing if a cell contains an editor.
        if (clickedCell?.IsEditing == true || FindVisualParent<TextBoxBase>(source) is not null)
        {
            return;
        }

        if (clickedCell is not null &&
            clickedRow.Item is RemoveSegment segment)
        {
            TimeSpan? seekPosition =
                null;

            if (ReferenceEquals(
                    clickedCell.Column,
                    RemoveSegmentStartColumn))
            {
                seekPosition =
                    segment.Start;
            }
            else if (ReferenceEquals(
                         clickedCell.Column,
                         RemoveSegmentEndColumn))
            {
                seekPosition =
                    segment.End;
            }

            if (seekPosition.HasValue)
            {
                e.Handled =
                    true;

                var selectionApplied = false;
                ExecuteCutPlanAction(() =>
                {
                    _cutPlanViewModel.ToggleSegmentSelection(
                        segment,
                        ReferenceEquals(clickedCell.Column, RemoveSegmentStartColumn)
                            ? CutEdgeSide.Start
                            : CutEdgeSide.End);
                    selectionApplied = true;
                });
                if (!selectionApplied)
                {
                    return;
                }

                // Navigation is independent of whether this click selected or deselected the row.
                await ExecutePlaybackActionAsync(
                    () => _playbackViewModel.SeekToAsync(seekPosition.Value));

                return;
            }
        }

        if (!ReferenceEquals(
                dataGrid.SelectedItem,
                clickedRow.Item))
        {
            return;
        }

        e.Handled =
            true;

        dataGrid.SelectedItem =
            null;

        _cutPlanViewModel.SelectedRemoveSegment =
            null;
    }

    private async void RemoveSegmentsDataGrid_PreviewMouseRightButtonDown(
        object sender,
        MouseButtonEventArgs e)
    {
        if (sender is not DataGrid dataGrid ||
            e.OriginalSource is not DependencyObject source ||
            _isClosed || _mediaLoadInProgress)
        {
            return;
        }

        var cell = FindVisualParent<DataGridCell>(source);
        if (cell is null || cell.IsEditing || FindVisualParent<TextBoxBase>(source) is not null)
        {
            return;
        }

        var row = ItemsControl.ContainerFromElement(dataGrid, source) as DataGridRow;
        if (row?.Item is not RemoveSegment segment)
        {
            return;
        }

        CutEdgeSide? side = ReferenceEquals(cell.Column, RemoveSegmentStartColumn)
            ? CutEdgeSide.Start
            : ReferenceEquals(cell.Column, RemoveSegmentEndColumn) ? CutEdgeSide.End : null;
        if (side is null)
        {
            return;
        }

        // Right-click navigation must not select another row or change the current loupe target.
        e.Handled = true;
        if (!_playbackViewModel.CanSeek)
        {
            return;
        }

        TimeSpan? position = null;
        var calculated = false;
        ExecuteCutPlanAction(() =>
        {
            position = _cutPlanViewModel.GetEdgeReviewPosition(segment, side.Value);
            calculated = true;
        });
        if (!calculated)
        {
            return;
        }

        if (position is null)
        {
            MessageBox.Show(
                this,
                "An dieser Schnittkante gibt es keinen angrenzenden Filmabschnitt zum Prüfen.",
                "Schnittkante prüfen",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
            return;
        }

        await ExecutePlaybackActionAsync(() => _playbackViewModel.SeekToAsync(position.Value));
    }

    private void SetCutStartButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        ExecuteCutPlanAction(
            () =>
            {
                _cutPlanViewModel.SetStart(
                    _playbackViewModel.Position);

                _logger.Information(
                    $"Schnittanfang wurde gesetzt: " +
                    $"{_playbackViewModel.Position:c}");
            });
    }
    private void SetCutStartAtBeginningButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        ExecuteCutPlanAction(
            () =>
            {
                _cutPlanViewModel.SetStart(
                    TimeSpan.Zero);

                _logger.Information(
                    "Schnittanfang wurde auf den Dateianfang gesetzt.");
            });
    }


    private void SetCutEndButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        ExecuteCutPlanAction(
            () =>
            {
                var endPosition =
                    _playbackViewModel.Position;

                _cutPlanViewModel.SetEnd(
                    endPosition);

                _logger.Information(
                    $"Schnittende wurde gesetzt: " +
                    $"{endPosition:c}");
            });
    }
    private void SetCutEndAtMediaEndButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        ExecuteCutPlanAction(
            () =>
            {
                var mediaDuration =
                    _cutPlanViewModel.MediaDuration
                    ?? throw new InvalidOperationException(
                        "Es wurde noch keine Mediendatei für den Schnittplan initialisiert.");

                _cutPlanViewModel.SetEnd(
                    mediaDuration);

                _logger.Information(
                    $"Schnittende wurde auf das Dateiende gesetzt: " +
                    $"{mediaDuration:c}");
            });
    }

    private void RemoveCutSegmentButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        ExecuteCutPlanAction(
            () =>
            {
                var selectedSegment =
                    _cutPlanViewModel.SelectedRemoveSegment
                    ?? throw new InvalidOperationException(
                        "Es ist kein Schnittbereich ausgewählt.");

                if (!_cutPlanViewModel.Remove(selectedSegment))
                {
                    throw new InvalidOperationException(
                        "Der ausgewählte Schnittbereich konnte nicht gelöscht werden.");
                }

                _logger.Information(
                    $"Schnittbereich wurde gelöscht: " +
                    $"{selectedSegment.Start:c} - {selectedSegment.End:c}");
            });
    }

    private void ExecuteCutPlanAction(
        Action action)
    {
        try
        {
            action();
        }
        catch (Exception exception)
        {
            _logger.Warning(
                $"Schnittmarke konnte nicht übernommen werden: " +
                $"{exception.Message}");

            if (!_isClosed)
            {
                MessageBox.Show(
                    this,
                    exception.Message,
                    "Schnittmarke ungültig",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);
            }
        }
    }

    private static T? FindVisualParent<T>(
        DependencyObject source)
        where T : DependencyObject
    {
        var current =
            source;

        while (current is not null)
        {
            if (current is T matchingParent)
            {
                return matchingParent;
            }

            current =
                System.Windows.Media.VisualTreeHelper.GetParent(
                    current);
        }

        return null;
    }

    private async Task ExecutePlaybackActionAsync(Func<Task> action)
    {
        if (_playerFrameSearch.IsNavigating) return;
        try
        {
            PlaybackActionStatus.Visibility = Visibility.Collapsed;
            await action();
        }
        catch (Exception exception)
        {
            if (_isClosed) return;

            _logger.Error("Wiedergabeaktion fehlgeschlagen.", exception);
            PlaybackActionStatus.Text = "Die Wiedergabeaktion konnte nicht ausgeführt werden. " +
                "Versuche, die Position erneut zu ändern oder die Datei neu zu öffnen.";
            PlaybackActionStatus.Visibility = Visibility.Visible;
        }
    }

    private async void SearchLeft_Click(object sender, RoutedEventArgs e) => await SearchPlayerFramesAsync(-1);

    private async void SearchRight_Click(object sender, RoutedEventArgs e) => await SearchPlayerFramesAsync(1);

    private void ResetPlayerSearch_Click(object sender, RoutedEventArgs e) => _playerFrameSearch.ResetSearch();

    private async Task SearchPlayerFramesAsync(int direction)
    {
        if (_isClosed || _mediaLoadInProgress || _keyframeNavigation.IsNavigating || !_viewModel.IsPlayerFrameSearchVisible) return;
        await _playerFrameSearch.SearchAsync(direction);
        if (!_isClosed && _playerFrameSearch.IsSearchError)
            MessageBox.Show(this, _playerFrameSearch.Status, "Halbierungssuche", MessageBoxButton.OK, MessageBoxImage.Warning);
    }

    private void ConfigurePlayerFrameSearch(string path)
    {
        var settings = new FrameLoupeSettingsStore().Load();
        if (_viewModel.AnalysisResult is not { VideoStreams.Count: 1, Duration: TimeSpan duration } media ||
            duration <= TimeSpan.Zero || !_viewModel.IsPlayerFrameSearchVisible)
        {
            _playerFrameSearch.SetMedia(null, settings.InitialSearchFrames);
            return;
        }
        _playerFrameSearch.SetMedia(position =>
        {
            var tools = new FfmpegSettingsStore().Load() ?? FfmpegSettings.CreateDefault();
            var resolver = new ToolPathResolver();
            return new FrameLoupeViewModel(path, media.VideoStreams[0].Index, duration, position, null,
                (decimal)(media.StartTimeSeconds ?? 0), settings.InitialSearchFrames,
                new FfprobeFrameRunner(resolver.Resolve(BundledToolKind.Ffprobe, tools.FfprobeExecutablePath)),
                new FfmpegFramePreviewRunner(resolver.Resolve(BundledToolKind.Ffmpeg, tools.FfmpegExecutablePath)), media.FormatName);
        }, settings.InitialSearchFrames);
    }

    private async Task LoadKeyframesAsync(string path)
    {
        try
        {
            if (_isClosed || _viewModel.AnalysisResult is not { } analysis) return;
            var settings = new FfmpegSettingsStore().Load() ?? FfmpegSettings.CreateDefault();
            var executable = new ToolPathResolver().Resolve(BundledToolKind.Ffprobe, settings.FfprobeExecutablePath);
            await _keyframeNavigation.LoadAsync(path, analysis, new FfprobeFrameRunner(executable));
        }
        catch (Exception exception)
        {
            _logger.Warning($"Keyframe-Analyse konnte nicht gestartet werden: {exception.Message}");
        }
    }
    private async void FrameLoupeButton_Click(object sender, RoutedEventArgs e)
    {
        await OpenFrameLoupeAsync();
    }

    private async Task OpenFrameLoupeAsync()
    {
        if (_frameLoupeOpening || _mediaLoadInProgress || _isClosed || _playerFrameSearch.IsNavigating || !_viewModel.CanOpenFrameLoupe)
        {
            return;
        }

        if (!_playbackViewModel.CanSeek ||
            _viewModel.AnalysisResult is not { VideoStreams.Count: > 0 } analysis)
        {
            MessageBox.Show(this, "Bitte zuerst eine analysierte Videodatei im Player laden.",
                "Frame-Lupe", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var segment = _cutPlanViewModel.SelectedRemoveSegment;
        if (analysis.VideoStreams.Count != 1)
        {
            MessageBox.Show(this, "Diese Datei enthält mehrere Videostreams. Die Zuordnung zur aktiven mpv-Videospur ist noch nicht verfügbar.",
                "Frame-Lupe", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var side = _cutPlanViewModel.SelectedEdgeSide;
        var path = _viewModel.FilePath;
        _frameLoupeOpening = true;
        try
        {
            if (_playbackViewModel.CanPause)
            {
                await _playbackViewModel.PauseAsync();
            }

            if (_isClosed || _mediaLoadInProgress || !_playbackViewModel.CanSeek ||
                !ReferenceEquals(analysis, _viewModel.AnalysisResult) ||
                !ReferenceEquals(segment, _cutPlanViewModel.SelectedRemoveSegment) ||
                side != _cutPlanViewModel.SelectedEdgeSide || path != _viewModel.FilePath)
            {
                return;
            }

            var target = FrameLoupeTarget.Capture(_cutPlanViewModel, _playbackViewModel);
            var tools = new FfmpegSettingsStore().Load() ?? FfmpegSettings.CreateDefault();
            var resolver = new ToolPathResolver();
            var frameAnalysis = new FfprobeFrameRunner(resolver.Resolve(BundledToolKind.Ffprobe, tools.FfprobeExecutablePath));
            var preview = new FfmpegFramePreviewRunner(resolver.Resolve(BundledToolKind.Ffmpeg, tools.FfmpegExecutablePath));
            var settings = new FrameLoupeSettingsStore().Load();
            var viewModel = new FrameLoupeViewModel(path, analysis.VideoStreams[0].Index,
                target.MediaDuration, target.Position, target.Side,
                (decimal)(analysis.StartTimeSeconds ?? 0), settings.InitialSearchFrames, frameAnalysis, preview, analysis.FormatName, _cutPlanViewModel.EditingMode);
            Action<FrameLoupeSelection>? applySelection = null;
            if (target.Side is CutEdgeSide edgeSide && target.Segment is { } edgeSegment)
            {
                applySelection = selection =>
                {
                    if (_isClosed || _mediaLoadInProgress || path != _viewModel.FilePath)
                    {
                        throw new InvalidOperationException("Die Mediendatei hat sich inzwischen geändert. Bitte die Frame-Lupe erneut öffnen.");
                    }

                    _cutPlanViewModel.ApplyFrameEdge(edgeSegment, edgeSide, selection.Position);
                    _logger.Information($"Frame-Lupe: {edgeSide}-Kante von {target.Position:c} auf {selection.Position:c} übernommen; " +
                        $"Stream {selection.StreamIndex}, " +
                        $"{(selection.UsesReconstructedTimestamp ? "rekonstruierter AVI-Zeitstempel" : "Original-PTS")} {selection.Pts}, " +
                        $"Zeitbasis {selection.TimeBase.Numerator}/{selection.TimeBase.Denominator}.");
                };
            }

            var dialog = new FrameLoupeDialog(viewModel, applySelection) { Owner = this };
            dialog.ShowDialog();
        }
        catch (Exception exception)
        {
            _logger.Warning($"Frame-Lupe konnte nicht geöffnet werden: {exception.Message}");
            if (!_isClosed)
            {
                MessageBox.Show(this, exception.Message, "Frame-Lupe",
                    MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        finally
        {
            _frameLoupeOpening = false;
        }
    }

    private void FrameLoupeSettingsMenuItem_Click(object sender, RoutedEventArgs e)
    {
        new FrameLoupeSettingsDialog { Owner = this }.ShowDialog();
    }

    private void VideoInformationMenuItem_Click(
        object sender,
        RoutedEventArgs e)
    {
        var dialog =
            new VideoInformationDialog(
                _viewModel)
            {
                Owner = this
            };

        dialog.ShowDialog();
    }

    private void CreditsMenuItem_Click(object sender, RoutedEventArgs e)
    {
        new CreditsDialog(OpenHelpLink) { Owner = this }.ShowDialog();
    }

    private void UserGuideMenuItem_Click(object sender, RoutedEventArgs e)
    {
        OpenHelpLink("https://github.com/jmagull/cut-assistant-next/blob/main/docs/NUTZERANLEITUNG.md");
    }

    private void GitHubProjectMenuItem_Click(object sender, RoutedEventArgs e)
    {
        OpenHelpLink("https://github.com/jmagull/cut-assistant-next");
    }

    private void OpenHelpLink(string address)
    {
        try
        {
            System.Diagnostics.Process.Start(
                new System.Diagnostics.ProcessStartInfo(address)
                {
                    UseShellExecute = true
                });
        }
        catch (Exception exception)
        {
            _logger.Error("Der Hilfe-Link konnte nicht geöffnet werden.", exception);
            MessageBox.Show(
                this,
                "Der Browser konnte nicht geöffnet werden. " +
                "Bitte öffne diese Adresse in deinem Browser:" +
                Environment.NewLine + Environment.NewLine + address,
                "Hilfe",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);
        }
    }

    private void QuitMenuItem_Click(
        object sender,
        RoutedEventArgs e)
    {
        Close();
    }

    private void CutlistSettingsMenuItem_Click(
        object sender,
        RoutedEventArgs e)
    {
        var cutlistSettingsStore =
            new CutlistSettingsStore();

        var cutlistSettings =
            cutlistSettingsStore.Load()
            ?? CutlistSettings.CreateDefault();

        var serverSettingsStore =
            new CutlistServerSettingsStore();

        var serverSettings =
            serverSettingsStore.Load()
            ?? CutlistServerSettings.CreateDefault();

        var autoBatchSettingsStore = new AutoBatchSettingsStore();
        var viewModel =
            new CutlistSettingsViewModel(
                cutlistSettings,
                serverSettings,
                autoBatchSettingsStore.Load());

        var dialog =
            new CutlistSettingsDialog(
                viewModel)
            {
                Owner = this
            };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        cutlistSettingsStore.Save(
            viewModel.CreateSettings());

        serverSettingsStore.Save(
            viewModel.CreateServerSettings());
        try { autoBatchSettingsStore.Save(viewModel.AutoBatchEngine); }
        catch (Exception error) when (error is IOException or UnauthorizedAccessException)
        {
            MessageBox.Show(this, "Der Standard-Schnittmotor konnte nicht gespeichert werden.\n" + error.Message,
                "Cutlist-Einstellungen", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void VideoFolderSettingsMenuItem_Click(object sender, RoutedEventArgs e)
    {
        var store = new VideoFolderSettingsStore();
        new VideoFolderSettingsDialog(new VideoFolderSettingsViewModel(store.Load()), store)
        {
            Owner = this
        }.ShowDialog();
    }

    private void CutApplicationSettingsButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var store =
            new CutApplicationSettingsStore();

        var settings =
            store.Load()
            ?? CutApplicationSettings.CreateDefault();

        var viewModel =
            new CutApplicationSettingsViewModel(
                settings);

        var dialog =
            new CutApplicationSettingsDialog(
                viewModel)
            {
                Owner = this
            };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        store.Save(
            viewModel.CreateSettings());
    }

    private void NamingSettingsButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var store =
            new NamingSettingsStore();

        var settings =
            new NamingSettingsLoader().Load();

        var nameContext = NamingEditorSample.CreateContext();

        var viewModel =
            new NamingSettingsViewModel(
                settings,
                nameContext);

        var dialog =
            new NamingSettingsDialog(
                viewModel)
            {
                Owner = this
            };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        store.Save(
            viewModel.CreateSettings());
    }

    private void FfmpegSettingsButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var store =
            new FfmpegSettingsStore();

        var settings =
            store.Load()
            ?? FfmpegSettings.CreateDefault();

        var viewModel =
            new FfmpegSettingsViewModel(
                settings);

        var dialog =
            new FfmpegSettingsDialog(
                viewModel)
            {
                Owner = this
            };

        if (dialog.ShowDialog() != true)
        {
            return;
        }

        store.Save(
            viewModel.CreateSettings());
    }
    private async void OtrCanSettingsButton_Click(object sender, RoutedEventArgs e)
    {
        if (_otrCanSettingsOpening || _shutdownStarted) return;
        _otrCanSettingsOpening = true;
        try
        {
            var store = new OtrCanSettingsStore();
            var settings = await Task.Run(store.Load);
            if (_isClosed || _shutdownStarted) return;

            var checker = new OtrCanToolChecker();
            using var viewModel = new OtrCanSettingsViewModel(settings,
                (candidate, token) => checker.CheckAsync(candidate,
                    new FfmpegSettingsStore().Load() ?? FfmpegSettings.CreateDefault(), token, checkEac3: true),
                candidate => { store.Save(candidate); return Task.CompletedTask; });
            new OtrCanSettingsDialog(viewModel) { Owner = this }.ShowDialog();
        }
        catch (Exception error)
        {
            if (!_isClosed)
            {
                MessageBox.Show(this, $"Die OTR-CAN-Einstellungen konnten nicht geöffnet werden: {error.Message}",
                    "OTR-CAN-Werkzeuge", MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
        finally
        {
            _otrCanSettingsOpening = false;
        }
    }

    private async void CutMp4BoxButton_Click(object sender, RoutedEventArgs e) =>
        await ShowCutOutputAsync(CutEngineKind.Mp4Box);

    private async void CutOtrCanButton_Click(object sender, RoutedEventArgs e) =>
        await ShowCutOutputAsync(CutEngineKind.OtrCan);

    private async void CutOtrCanLightButton_Click(object sender, RoutedEventArgs e) =>
        await ShowCutOutputAsync(CutEngineKind.OtrCanLight);

    private async Task ShowCutOutputAsync(CutEngineKind engineKind)
    {
        if (_cutOutputOpening || _shutdownStarted || _autoBatchPreparing) return;
        if (_batchCutWindow is { IsRunning: true })
        {
            MessageBox.Show(this, "Bitte warte, bis der laufende Batch beendet ist.",
                "Schneiden", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }
        var analysis =
            _viewModel.AnalysisResult;

        if (analysis is null)
        {
            MessageBox.Show(
                this,
                "Bitte zuerst eine Mediendatei auswählen und erfolgreich analysieren.",
                "Schneiden",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        if (!ConfirmKeepSelection()) return;

        OtrCanSettings selection;
        _cutOutputOpening = true;
        try
        {
            selection = engineKind != CutEngineKind.Mp4Box
                ? await Task.Run(() => new OtrCanSettingsStore().Load())
                : new OtrCanSettings();
        }
        catch (Exception error)
        {
            MessageBox.Show(this, error.Message, "Schnittmotor", MessageBoxButton.OK, MessageBoxImage.Error);
            return;
        }
        finally { _cutOutputOpening = false; }
        if (_shutdownStarted || !ReferenceEquals(analysis, _viewModel.AnalysisResult)) return;
        var requiresPreparation = ConfiguredCutEngineFactory.RequiresPreparation(engineKind, analysis);
        var needsPreparationConfirmation = requiresPreparation || VideoPreparation.ConvertsMp3(engineKind, analysis);
        var namingSettings =
            new NamingSettingsLoader().Load();

        var currentNamingState = _cutNamingState ??
            new CutNamingState(
                namingSettings.DefaultNameTemplate,
                NameTemplateContextFactory.Create(
                    _viewModel.FileName));

        var viewModel =
            new CutOutputViewModel(
                currentNamingState,
                namingSettings.DefaultNameTemplate);

        var dialog =
            new CutOutputDialog(
                viewModel)
            {
                Owner = this,
                Title = "Schneiden – " + engineKind.DisplayName()
            };

        dialog.CutRequested +=
            async (_, _) =>
            {

                if (!dialog.IsEnabled)
                {
                    return;
                }

                if (needsPreparationConfirmation && MessageBox.Show(dialog,
                    VideoPreparation.ConfirmationText(engineKind, analysis),
                    engineKind != CutEngineKind.Mp4Box ? engineKind.DisplayName() + " – Video-Vorbereitung" : "Experimentelle Video-Vorbereitung",
                    MessageBoxButton.YesNo, MessageBoxImage.Question, MessageBoxResult.No) != MessageBoxResult.Yes)
                    return;

                dialog.IsEnabled = false;
                Mp4BoxProgressDialog? progressDialog = null;

                try
                {
                    var movieName = viewModel.OutputMovieName;
                    var originalFilePath = _viewModel.FilePath;
                    var outputTarget = await Task.Run(() => MovieOutputTargetResolver.Resolve(
                        new VideoFolderSettingsStore().Load().CutVideosDirectory,
                        movieName,
                        originalFilePath));

                    if (!dialog.IsVisible)
                    {
                        return;
                    }

                    var overwriteConfirmed = false;
                    var revision = _batchEditorJob;
                    if (revision is not null && (outputTarget.Exists ||
                        string.Equals(outputTarget.FilePath, revision.Request.OutputFilePath, StringComparison.OrdinalIgnoreCase)))
                        throw new IOException("Bitte für die Überarbeitung einen freien Ausgabenamen wählen. Der bisherige Film bleibt erhalten.");
                    if (revision?.EditorSnapshot is { } snapshot)
                        await Task.Run(() => snapshot.Source.Verify(originalFilePath), _mediaInputCancellation.Token);
                    if (!dialog.IsVisible || _shutdownStarted) return;
                    if (outputTarget.Exists)
                    {
                        overwriteConfirmed = MessageBox.Show(
                            dialog,
                            $"Die Ausgabedatei existiert bereits:{Environment.NewLine}{outputTarget.FilePath}" +
                            $"{Environment.NewLine}{Environment.NewLine}Möchtest Du diese Datei überschreiben?",
                            "Ausgabedatei überschreiben",
                            MessageBoxButton.YesNo,
                            MessageBoxImage.Warning,
                            MessageBoxResult.No) == MessageBoxResult.Yes;
                        if (!overwriteConfirmed)
                        {
                            return;
                        }
                    }

                    var framesPerSecond =
                        CutMediaAnalysisValidator.GetFramesPerSecond(
                            analysis);

                    var cutPlan = _cutPlanViewModel.CreateCutPlanSnapshot();
                    Mp4BoxSplitRange? measuredTail = null;
                    if (engineKind == CutEngineKind.Mp4Box && !requiresPreparation)
                    {
                        var preflight = await ConfirmMp4BoxTailAsync(dialog, originalFilePath, analysis, cutPlan, framesPerSecond);
                        if (preflight.Plan is null) return;
                        cutPlan = preflight.Plan;
                        measuredTail = preflight.Range;
                    }

                    var cutRequest = CutRequestFactory.Create(
                        originalFilePath,
                        outputTarget.FilePath,
                        cutPlan,
                        framesPerSecond,
                        overwriteExistingOutput: overwriteConfirmed);

                    _cutNamingState = viewModel.CreateNamingState();

                    CutCompletionViewModel? completionViewModel = null;

                    var cutApplicationSettingsStore =
                        new CutApplicationSettingsStore();

                    var progressViewModel =
                        new Mp4BoxProgressViewModel();

                    using var cancellationTokenSource =
                        new CancellationTokenSource();

                    var progress =
                        new BufferedCutProgressReporter(progressViewModel.ApplyProgress);

                    progressDialog =
                        new Mp4BoxProgressDialog(
                            progressViewModel, progress)
                        {
                            Owner = dialog
                        };

                    var cutSucceeded =
                        false;

                    progressDialog.CancelRequested +=
                        (_, _) =>
                        {
                            cancellationTokenSource.Cancel();
                        };

                    progressDialog.Closed +=
                        (_, _) =>
                        {
                            dialog.IsEnabled = true;

                            if (cutSucceeded)
                            {
                                dialog.Close();
                            }
                        };

                    var cutEngineFactory =
                        new ConfiguredCutEngineFactory(new ConfiguredMp4BoxCutServiceFactory(
                            cutApplicationSettingsStore.Load,
                            (executablePath, runnerProgress) =>
                                new Mp4BoxRunner(
                                    executablePath,
                                    _logger,
                                    runnerProgress)),
                            confirmAudioFallback: (offer, token) => Dispatcher.InvokeAsync(() =>
                            {
                                token.ThrowIfCancellationRequested();
                                var audioDialog = new AacEmergencyDialog(offer)
                                {
                                    Owner = (Window?)progressDialog ?? this
                                };
                                using var cancellationRegistration = token.Register(() =>
                                    Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        if (audioDialog.IsVisible) audioDialog.Close();
                                    })));
                                return audioDialog.ShowDialog() == true ? audioDialog.SelectedChoice : null;
                            }, System.Windows.Threading.DispatcherPriority.Normal, token).Task,
                            confirmMp4BoxFallback: (failure, token) => Dispatcher.InvokeAsync(() =>
                            {
                                token.ThrowIfCancellationRequested();
                                var fallbackDialog = new AudioMp4BoxFallbackDialog(failure, Path.GetFileName(outputTarget.FilePath))
                                {
                                    Owner = (Window?)progressDialog ?? this
                                };
                                using var registration = token.Register(() => Dispatcher.BeginInvoke(new Action(() =>
                                {
                                    if (fallbackDialog.IsVisible) fallbackDialog.Close();
                                })));
                                return fallbackDialog.ShowDialog() == true;
                            }, System.Windows.Threading.DispatcherPriority.Normal, token).Task,
                            chooseAudioRecovery: (offer, token) => Dispatcher.InvokeAsync(() =>
                                {
                                    token.ThrowIfCancellationRequested();
                                    var choices = new AudioMp4BoxFallbackDialog(offer, Path.GetFileName(outputTarget.FilePath)) { Owner = (Window?)progressDialog ?? this };
                                    using var registration = token.Register(() => Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        if (choices.IsVisible) choices.Close();
                                    })));
                                    return choices.ShowDialog() == true ? choices.SelectedChoice : AudioRecoveryChoice.Cancel;
                                }, System.Windows.Threading.DispatcherPriority.Normal, token).Task);

                    dialog.IsEnabled = false;
                    var cutEngine = await Task.Run(() => cutEngineFactory.Create(engineKind, selection, progress));
                    if (!dialog.IsVisible) return;

                    ClearRepeatableCutReview();
                    progressViewModel.MarkRunning();

                    progressDialog.Show();

                    CutWorkspace? preparationWorkspace = null;
                    var usedFrameTimeFallback = false;
                    try
                    {
                        var workingRoot = await Task.Run(() => new VideoFolderSettingsStore().Load()
                            .ResolveWorkingDirectory(outputTarget.FilePath));
                        cutRequest = cutRequest.WithWorkingDirectory(workingRoot);
                        var sourceForCut = cutRequest.OriginalFilePath;
                        using var preparationSourceLock = requiresPreparation && engineKind != CutEngineKind.Mp4Box
                            ? new FileStream(sourceForCut, FileMode.Open, FileAccess.Read, FileShare.Read) : null;
                        if (requiresPreparation)
                        {
                            preparationWorkspace = await Task.Run(() => CutWorkspace.Create(outputTarget.FilePath,
                                workingRoot, progress), cancellationTokenSource.Token);
                            await Task.Run(() =>
                            {
                                var bytes = new FileInfo(sourceForCut).Length;
                                var estimate = engineKind != CutEngineKind.Mp4Box
                                    ? CutStorageEstimate.OtrCan(bytes, TimeSpan.FromTicks(cutRequest.KeepSegments.Sum(s => s.Duration.Ticks)),
                                        engineKind == CutEngineKind.OtrCanLight ? 0 :
                                            analysis.AudioStreams.Sum(s => (long)(s.SampleRate ?? 48000) * (s.Channels ?? 2) * 8), analysis.Duration)
                                    : CutStorageEstimate.Mp4Box(bytes);
                                CutStoragePreflight.EnsureSufficient(sourceForCut, preparationWorkspace.DirectoryPath,
                                    outputTarget.FilePath, estimate with { WorkingBytes = checked(estimate.WorkingBytes + bytes * 2),
                                        Basis = "Zusätzliche MP4-Vorbereitung plus folgende Verarbeitung. " + estimate.Basis }, progress);
                            }, cancellationTokenSource.Token);
                            var temporaryVideo = Path.Combine(preparationWorkspace.DirectoryPath, "prepared-source.mp4");
                            var tools =
                                new FfmpegSettingsStore().Load()
                                ?? FfmpegSettings.CreateDefault();

                            var resolver =
                                new ToolPathResolver();

                            var ffmpegPath =
                                resolver.Resolve(
                                    BundledToolKind.Ffmpeg,
                                    tools.FfmpegExecutablePath);

                            var ffprobePath =
                                resolver.Resolve(
                                    BundledToolKind.Ffprobe,
                                    tools.FfprobeExecutablePath);

                            await VideoPreparation.PrepareAsync(
                                sourceForCut,
                                temporaryVideo,
                                analysis,
                                ffmpegPath,
                                ffprobePath,
                                progress,
                                cancellationTokenSource.Token);
                            cutRequest = cutRequest.WithSourceFilePath(temporaryVideo);
                        }

                        CutResult cutResult;
                        try
                        {
                            cutResult = measuredTail is not null && cutEngine is Mp4BoxCutService mp4Box
                                ? await mp4Box.RunWithTailRangeAsync(cutRequest, measuredTail, progress, cancellationTokenSource.Token)
                                : await cutEngine.RunWithResultAsync(cutRequest, progress, cancellationTokenSource.Token);
                        }
                        catch (OtrCanFrameTimeFailureException failure)
                        {
                            if (preparationWorkspace is not null)
                            {
                                var oldWorkspace = preparationWorkspace.DirectoryPath;
                                await Task.Run(preparationWorkspace.Dispose);
                                preparationWorkspace = null;
                                if (Directory.Exists(oldWorkspace))
                                    throw new IOException("Die bisherige Arbeitskopie konnte nicht bereinigt werden. Kein MP4Box-Neustart.");
                            }
                            cutRequest = cutRequest.WithSourceFilePath(cutRequest.OriginalFilePath);
                            cutResult = await cutEngineFactory.CreateFrameTimeFallback().DecideAsync(failure, cutRequest,
                                (offer, token) => Dispatcher.InvokeAsync(() =>
                                {
                                    token.ThrowIfCancellationRequested();
                                    var choices = new AudioMp4BoxFallbackDialog(offer, Path.GetFileName(outputTarget.FilePath)) { Owner = (Window?)progressDialog ?? this };
                                    using var registration = token.Register(() => Dispatcher.BeginInvoke(new Action(() =>
                                    {
                                        if (choices.IsVisible) choices.Close();
                                    })));
                                    return choices.ShowDialog() == true && choices.SelectedChoice == AudioRecoveryChoice.Mp4Box;
                                }, System.Windows.Threading.DispatcherPriority.Normal, token).Task, progress, cancellationTokenSource.Token);
                            usedFrameTimeFallback = true;
                        }
                        var reviewIdentity = await CutReviewOutput.CaptureAsync(cutResult, cutRequest.OutputFilePath);
                        completionViewModel = new CutCompletionViewModel(cutResult, reviewIdentity: reviewIdentity)
                        {
                            IsBatchCorrection = revision is not null
                        };

                        cutSucceeded = true;
                        SetRepeatableCutReview(completionViewModel);
                        _lastSuccessfulCutMediaPath = originalFilePath;
                        _lastSuccessfulCutEngine = usedFrameTimeFallback ? CutEngineKind.Mp4Box : cutEngine switch
                        {
                            OtrCanMp4BoxFallbackCutService { UsedMp4Box: true } => CutEngineKind.Mp4Box,
                            OtrCanMp4BoxFallbackCutService { UsedOtrCanLight: true } => CutEngineKind.OtrCanLight,
                            _ => engineKind,
                        };
                        _lastCutAudioNotice = cutResult.Notice?.StartsWith("Notfallausgabe:", StringComparison.Ordinal) == true ||
                            cutResult.Notice?.StartsWith("MP4Box-Fallback:", StringComparison.Ordinal) == true ||
                            cutResult.Notice?.StartsWith("Experimentelle AAC-Zeitlückenreparatur:", StringComparison.Ordinal) == true
                            ? cutResult.Notice : null;

                        progress.Flush();
                        progressViewModel.MarkSucceeded();

                        progressDialog.MarkOperationCompleted(
                            startAutoClose: false);
                    }
                    catch (OperationCanceledException)
                    {
                        progressViewModel.ApplyProgress(
                            new CutProgressUpdate(
                                CutProgressKind.Status,
                                "Abgebrochen."));

                        progress.Flush();
                        progressViewModel.MarkCancelled();

                        progressDialog.MarkOperationCompleted(
                            startAutoClose: false);
                    }
                    catch (Exception exception)
                    {
                        if (preparationWorkspace is not null)
                            await Task.Run(() => CutStoragePreflight.ReportFailure(exception, preparationWorkspace.DirectoryPath,
                                outputTarget.FilePath, progress));
                        progress.Flush();
                        progressViewModel.MarkFailedException(exception);

                        progressDialog.MarkOperationCompleted(
                            startAutoClose: false);
                    }
                    finally
                    {
                        if (preparationWorkspace is not null) await Task.Run(preparationWorkspace.Dispose);
                        progress.Flush();

                    }

                    if (revision is not null && ReferenceEquals(revision, _batchEditorJob))
                    {
                        if (cutSucceeded && completionViewModel is not null)
                            await RecordSingleBatchCorrectionAsync(revision, cutRequest, cutPlan, completionViewModel,
                                analysis, _lastSuccessfulCutEngine ?? engineKind, progressViewModel.ProtocolText);
                        else
                            _batchCutWindow?.RecordSingleAttempt(revision.Id,
                                $"Korrektur im Einzelschnitt ohne neue Ausgabe: {outputTarget.FilePath}\n{progressViewModel.ProtocolText}");
                    }

                    if (cutSucceeded && completionViewModel is not null)
                    {
                        progressDialog.Close();
                        new CutCompletionDialog(completionViewModel, progressViewModel.ProtocolText,
                            reviewAsync: (model, index, completionDialog) =>
                                _cutReviewController.ReviewAsync(CreateCutReviewContext(model, completionDialog), index))
                        {
                            Owner = this
                        }.Show();
                    }
                }
                catch (Exception exception)
                {
                    if (dialog.IsVisible)
                    {
                        MessageBox.Show(
                            dialog,
                            $"Schneiden ist nicht möglich:{Environment.NewLine}{exception.Message}",
                            "Schneiden",
                            MessageBoxButton.OK,
                            exception is ArgumentException ? MessageBoxImage.Warning : MessageBoxImage.Error);
                    }
                }
                finally
                {
                    if (dialog.IsVisible && (progressDialog is null || !progressDialog.IsVisible))
                    {
                        dialog.IsEnabled = true;
                    }
                }
            };

        var addedToBatch = false;
        dialog.EnqueueRequested += async (_, _) =>
        {
            if (!dialog.IsEnabled) return;
            dialog.IsEnabled = false;
            try
            {
                addedToBatch = await EnqueueBatchCutAsync(dialog, analysis, engineKind, viewModel.CreateNamingState());
                if (addedToBatch) dialog.Close();
            }
            catch (Exception error)
            {
                if (dialog.IsVisible)
                    MessageBox.Show(dialog, error.Message, "Batch-CAN", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            finally
            {
                if (dialog.IsVisible) dialog.IsEnabled = true;
            }
        };
        dialog.ShowDialog();
        if (addedToBatch && !_shutdownStarted) ShowBatchCutWindow();
    }

    private async void LoadServerCutlistButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (_mediaLoadInProgress)
        {
            return;
        }

        await SearchCutlistsForCurrentMediaAsync();
    }

    private async void LoadCutlistButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (_mediaLoadInProgress || _cutlistSearchInProgress || _ratingTransitionInProgress || !IsEnabled) return;

        var mediaDuration =
            _viewModel.MediaDuration;

        if (!mediaDuration.HasValue ||
            mediaDuration.Value <= TimeSpan.Zero)
        {
            MessageBox.Show(
                this,
                "Bitte zuerst eine Mediendatei auswählen und erfolgreich analysieren.",
                "Cutlist laden",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        string cutlistDirectory;
        IsEnabled = false;
        try
        {
            cutlistDirectory = await Task.Run(() => VideoFolderPathResolver.ResolveCutlists(
                new VideoFolderSettingsStore().Load()));
        }
        finally
        {
            if (!_isClosed) IsEnabled = true;
        }

        if (_isClosed || _shutdownStarted) return;

        var dialog =
            new OpenFileDialog
            {
                Title = "Cutlist laden",
                InitialDirectory = cutlistDirectory,
                Filter =
                    "Cutlist-Dateien (*.cutlist)|*.cutlist|" +
                    "Alle Dateien (*.*)|*.*",
                CheckFileExists = true,
                Multiselect = false
            };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        await LoadCutlistFromFile(
            dialog.FileName,
            mediaDuration.Value,
            rememberAsUploadCandidate: true);
    }
    private async Task LoadCutlistFromFile(string fileName, TimeSpan mediaDuration, bool rememberAsUploadCandidate)
    {
        try
        {
            await LoadCutlistDocument(CutlistFileReader.Read(fileName), mediaDuration,
                rememberAsUploadCandidate ? Path.GetFullPath(fileName) : null);
        }
        catch (Exception exception)
        {
            CutlistFeedback.BeginOperation();
            MessageBox.Show(this, exception.Message, "Cutlist konnte nicht geladen werden", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    // Controlled import tests use isolated settings, prompts and a measured-frame fixture.
    internal CutlistSettingsStore? CutlistImportSettingsStore { get; set; }
    internal Func<string, string, bool>? CutlistCompatibilityPrompt { get; set; }
    internal IFrameAnalysisRunner? CutlistConversionFrameRunner { get; set; }
    internal Action<string>? CutlistImportError { get; set; }

    private Task LoadCutlistDocument(CutlistDocument document, TimeSpan mediaDuration, string? uploadCandidatePath,
        CutlistRatingSource? serverSource = null, bool confirmedAlternative = false, bool fromServer = false) =>
        LoadCutlistDocumentCore(document, mediaDuration, uploadCandidatePath, serverSource, confirmedAlternative, fromServer);

    private async Task LoadCutlistDocumentCore(CutlistDocument document, TimeSpan mediaDuration, string? uploadCandidatePath,
        CutlistRatingSource? serverSource = null, bool confirmedAlternative = false, bool fromServer = false,
        byte[]? serverBytes = null)
    {
        var feedbackOperation = CutlistFeedback.BeginOperation();
        var importedLocalPath = uploadCandidatePath;
        try
        {
            var settings = (CutlistImportSettingsStore ?? new CutlistSettingsStore()).Load() ?? CutlistSettings.CreateDefault();
            var recordingMatch = CutlistRecordingIdentity.CompareSearchCandidate(_viewModel.FilePath, document.General.ApplyToFile);
            var individualizedTemplate = CutlistRecordingIdentity.IsIndividualizedAlternative(recordingMatch);
            var alternativeNotice = recordingMatch switch
            {
                CutlistRecordingMatch.AlternativeQuality =>
                    "Die Cutlist stammt aus einer anderen Aufnahmequalität. Eine abweichende Dateigröße ist dabei erwartbar. Bitte kontrolliere Bildrate und Schnittgrenzen.",
                CutlistRecordingMatch.AlternativeContainer =>
                    "Die Cutlist stammt aus einem anderen Containerformat. Bitte kontrolliere Zeitbasis und Schnittgrenzen.",
                CutlistRecordingMatch.AlternativeQualityAndContainer =>
                    "Die Cutlist stammt aus einer anderen Aufnahmequalität und einem anderen Containerformat. Bitte kontrolliere Bildrate, Zeitbasis und Schnittgrenzen.",
                CutlistRecordingMatch.IndividualizedAlternative =>
                    "Die Cutlist stammt aus einer anderen Aufnahme derselben Ausstrahlung und dient als Vorlage. Zeitachse und Schnittgrenzen können abweichen. Bitte prüfe alle Schnittgrenzen und passe sie bei Bedarf manuell an.",
                CutlistRecordingMatch.IndividualizedAlternativeQuality =>
                    "Die Cutlist stammt aus einer anderen Aufnahmequalität derselben Ausstrahlung und dient als Vorlage. Bildrate, Zeitachse und Schnittgrenzen können abweichen. Bitte prüfe alle Schnittgrenzen und passe sie bei Bedarf manuell an.",
                _ => null
            };
            if (alternativeNotice is not null && !confirmedAlternative &&
                settings.FileSizeLoad != CutlistFileSizeLoadPreference.LoadDirectly)
            {
                var message = alternativeNotice + "\n\nCutlist laden?";
                if (!(CutlistCompatibilityPrompt?.Invoke("Alternative Cutlist", message) ??
                    MessageBox.Show(this, message, "Alternative Cutlist", MessageBoxButton.YesNo,
                        MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes))
                    return;
            }
            if (uploadCandidatePath is not null && !LocalCutlistImport.ConfirmAssignment(
                    _viewModel.FilePath, document.General.ApplyToFile, message => CutlistCompatibilityPrompt?.Invoke("Cutlist als Vorlage laden", message) ?? MessageBox.Show(
                        this, message, "Cutlist als Vorlage laden", MessageBoxButton.YesNo,
                        MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes, alternativeNotice is not null))
                return;

            var fileSizeMismatch =
                CutlistFileSizeCompatibilityDetector.FindMismatch(
                    document.General.OriginalFileSizeBytes,
                    _viewModel.AnalysisResult?.FileSizeBytes);

            if (fileSizeMismatch is not null && settings.FileSizeLoad != CutlistFileSizeLoadPreference.LoadDirectly)
            {
                var message = "Die Dateigröße der geladenen Mediendatei weicht deutlich " +
                        "von der in der Cutlist gespeicherten Größe ab." +
                        $"{Environment.NewLine}{Environment.NewLine}" +
                        $"Größe laut Cutlist: {fileSizeMismatch.ExpectedFileSizeBytes:N0} Bytes" +
                        $"{Environment.NewLine}" +
                        $"Geladene Datei: {fileSizeMismatch.ActualFileSizeBytes:N0} Bytes" +
                        $"{Environment.NewLine}" +
                        $"Abweichung: {fileSizeMismatch.DifferenceRatio:P1}" +
                        $"{Environment.NewLine}{Environment.NewLine}" +
                        "Die Cutlist könnte für eine andere oder anders aufgezeichnete " +
                        "Mediendatei erstellt worden sein." +
                        $"{Environment.NewLine}{Environment.NewLine}" +
                        "Trotzdem laden?";

                if (!(CutlistCompatibilityPrompt?.Invoke("Cutlist laden", message) ??
                    MessageBox.Show(this, message, "Cutlist laden", MessageBoxButton.YesNo,
                        MessageBoxImage.Warning) == MessageBoxResult.Yes))
                {
                    return;
                }
            }

            var media = _viewModel.AnalysisResult;
            var context = media is null ? null : new CutlistMediaContext(_viewModel.FilePath, media, _cutlistMediaGeneration);
            VideoFrameWindow? tail = null;
            var videoEnd = CutlistImportReview.GetVideoEnd(media, mediaDuration);
            var sourceFps = document.General.FramesPerSecond;
            var targetFps = media?.VideoStreams.FirstOrDefault()?.FramesPerSecond;
            var frameRateConverted = CutlistFrameRateConversion.IsMismatch(sourceFps, targetFps);
            var preparedDocument = document;
            if (frameRateConverted)
            {
                if (context is null || media is null || !CutlistFrameRateConversion.CanConvert(document, media, recordingMatch))
                    throw new InvalidDataException($"Die Bildrate der Cutlist ({sourceFps:0.###} fps) weicht vom Film ({targetFps:0.###} fps) ab. " +
                        "Eine Umrechnung ist nur für eindeutig zugeordnete alternative Aufnahmen mit 25 und 50 fps möglich.");

                using var timeout = CancellationTokenSource.CreateLinkedTokenSource(_mediaInputCancellation.Token);
                timeout.CancelAfter(TimeSpan.FromSeconds(30));
                try
                {
                    preparedDocument = await CutlistFrameRateConversion.ConvertAsync(document, context.FilePath, media,
                        videoEnd, CutlistConversionFrameRunner ?? CreateCutlistFrameRunner(), timeout.Token);
                }
                catch (OperationCanceledException) when (!IsCurrentCutlistContext(context)) { return; }
                catch (OperationCanceledException error)
                {
                    throw new TimeoutException("Die Prüfung der Bildgrenzen hat zu lange gedauert. Die Cutlist wurde nicht geladen.", error);
                }
                if (!IsCurrentCutlistContext(context)) return;
                var conversionMessage =
                        $"Die Cutlist wurde für eine Aufnahme mit {sourceFps:0.###} fps erstellt. Die geladene Aufnahme besitzt {targetFps:0.###} fps.\n\n" +
                        "Die Schnittgrenzen können auf das Bildraster der geladenen Aufnahme umgerechnet werden. " +
                        "Bitte kontrolliere anschließend sämtliche Schnittübergänge.\n\nCutlist umrechnen und laden?";
                if (settings.FrameRateLoad != CutlistFrameRateLoadPreference.ConvertAndLoad &&
                    !(CutlistCompatibilityPrompt?.Invoke("Cutlist umrechnen", conversionMessage) ??
                        MessageBox.Show(this, conversionMessage, "Cutlist umrechnen", MessageBoxButton.YesNo,
                            MessageBoxImage.Warning, MessageBoxResult.No) == MessageBoxResult.Yes))
                    return;
                uploadCandidatePath = null;
            }
            if (context is not null && (CutlistImportReview.NeedsTailProbe(preparedDocument.Cuts, videoEnd) ||
                    frameRateConverted && preparedDocument.Cuts[^1].End > videoEnd))
                tail = await ReadCutlistTailAsync(context.FilePath, media, videoEnd);
            if (context is not null && !IsCurrentCutlistContext(context)) return;

            var review = CutlistImportReview.Analyze(preparedDocument, mediaDuration, media, tail);
            var cutPlan = review.Plan;
            if (review.Fragment is { } fragment)
            {
                var canRemove = document.Cuts.Count > 1;
                var question = new CutlistEndFragmentDialog(DescribeFragment(review) +
                    "\n\nMP4Box kann einen so kurzen Endbereich möglicherweise nicht zuverlässig schneiden." +
                    (canRemove ? " Beim Entfernen bleibt das Ende des davorliegenden Bereichs erhalten." : "") +
                    " Die Cutlist-Datei bleibt unverändert.",
                    allowUnchangedImport: true, allowRemoval: canRemove) { Owner = this };
                if (question.ShowDialog() != true) return;
                if (question.RemoveFragment)
                {
                    cutPlan = CutlistEndFragmentCorrector.BuildCutPlan(preparedDocument, review.Plan.MediaDuration, fragment);
                    uploadCandidatePath = null;
                }
            }

            var defaultAuthor = settings.DefaultAuthor ?? string.Empty;
            var (own, foreignOrigin, protectLocalSource) = importedLocalPath is not null
                ? await Task.Run(() =>
                {
                    var history = (Own: _cutlistUploadHistory.IsOwn(document),
                        ForeignOrigin: _cutlistUploadHistory.ReadForeignOrigin(document));
                    var canOverwrite = LocalCutlistImport.CanOverwriteSource(importedLocalPath, recordingMatch,
                        fromServer || frameRateConverted || fileSizeMismatch is not null, history, document.Info.Author,
                        defaultAuthor, new VideoFolderSettingsStore().Load().OwnCutlistsDirectory);
                    return (history.Own, history.ForeignOrigin, !canOverwrite);
                })
                : (false, (string?)null, false);
            CutlistServerOwnership.Proof? serverProof = null;
            if (fromServer && serverBytes is not null && recordingMatch == CutlistRecordingMatch.Exact &&
                !frameRateConverted && !individualizedTemplate && media?.FileSizeBytes is { } exactSize &&
                exactSize == document.General.OriginalFileSizeBytes)
            {
                var token = _mediaInputCancellation.Token;
                try
                {
                    serverProof = await CutlistServerOwnership.ResolveAsync(document, serverSource,
                        _viewModel.FilePath, exactSize, new VideoFolderSettingsStore().Load().OwnCutlistsDirectory,
                        _cutlistUploadHistory, token);
                }
                catch (OperationCanceledException) when (token.IsCancellationRequested) { return; }
            }
            if (context is not null && !IsCurrentCutlistContext(context)) return;
            if (!ConfirmCutlistReplacement()) return;
            if (_ratingTransitionInProgress || _isClosed || _shutdownStarted ||
                context is not null && !IsCurrentCutlistContext(context)) return;
            var namingState = _cutNamingState;

            var suggestedMovieName =
                document.Info.SuggestedMovieName;

            if (!string.IsNullOrWhiteSpace(
                    suggestedMovieName))
            {
                var namingSettings =
                    new NamingSettingsLoader().Load();

                namingState ??=
                    new CutNamingState(
                        namingSettings.DefaultNameTemplate,
                        NameTemplateContextFactory.Create(
                            _viewModel.FileName));

                namingState =
                    namingState.UseConfirmedMovieName(
                        suggestedMovieName,
                        preserve: true);
            }

            // Retain provenance before recording the equivalent downloaded document as own.
            // A failed persistence of the foreign origin must not unlock an unprotected copy.
            if (serverProof is not null && (_cutlistUploadHistory.IsOwn(document) ||
                serverProof.ForeignOrigin is null ||
                _cutlistUploadHistory.RememberForeignOrigin(document, serverProof.ForeignOrigin)))
            {
                _cutlistUploadHistory.RememberOwn(document);
                own = true;
                foreignOrigin = serverProof.ForeignOrigin;
            }
            _cutPlanViewModel.LoadCutPlan(cutPlan);
            _batchEditorUsesOriginalCutlist = false;
            // Even a previously owned cutlist of another user recording is only a template here.
            _cutlistWork.Import(review.Plan, fromServer, own && !frameRateConverted && !individualizedTemplate,
                individualizedTemplate ? CutlistRangeSnapshot.FromPlan(review.Plan).Key : foreignOrigin, importedLocalPath,
                protectLocalSource, document, own && fromServer ? serverBytes : null);
            if (_cutlistWork.EditableServerBytes is not null && serverSource is not null)
            {
                // This exact own version has been downloaded from an identified server entry.
                // Remember that publication, not an upload action in the current session.
                _cutlistUploadHistory.RememberUploaded(_cutlistUploadHistory.CreateUpload(
                    serverSource.Name, document, CutlistUploadHistory.ServerScope(serverSource.PersonalServerUrl)));
                _cutlistUploadHistory.RememberOwnServerPublication(serverSource, document);
            }
            _cutlistRatings.Use(serverSource, _viewModel.FilePath, defaultAuthor, document.Info.Author);
            _ = RefreshRatingActionAsync();
            _cutNamingState = namingState;
            _lastSavedCutlistFilePath = individualizedTemplate ? null : uploadCandidatePath;
            RefreshCutlistEditorialAction();

            _loadedCutlistAuthor =
                document.Info.Author;
            _loadedIntendedCutApplicationName =
                document.General.IntendedCutApplicationName;

            _logger.Information(
                $"Cutlist wurde geladen: {document.General.ApplyToFile}");

            var notice = string.Join("\n", new[] { alternativeNotice, review.FrameRateNotice }
                .Where(message => !string.IsNullOrWhiteSpace(message)));
            CutlistFeedback.ShowLoaded(feedbackOperation, frameRateConverted, notice,
                fileSizeMismatch: fileSizeMismatch is not null);
        }
        catch (Exception exception)
        {
            CutlistFeedback.BeginOperation();
            var message = $"Die Cutlist konnte nicht geladen werden:{Environment.NewLine}{exception.Message}";
            if (CutlistImportError is { } reportError) reportError(message);
            else MessageBox.Show(this, message, "Cutlist laden", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }

    private void GenerateCutlistButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        var analysis =
            _viewModel.AnalysisResult;

        if (analysis is null)
        {
            MessageBox.Show(
                this,
                "Bitte zuerst eine Mediendatei auswählen und erfolgreich analysieren.",
                "Cutlist erzeugen",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        CutPlan cutPlan;
        try { cutPlan = CutlistSaveGuard.CreateSnapshot(_cutPlanViewModel); }
        catch (InvalidOperationException error) when (_cutPlanViewModel.PendingStart.HasValue)
        {
            MessageBox.Show(this, error.Message, CutlistSaveGuard.Title, MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        if (MainEditableCutlist() is { } editable)
        {
            if (CutlistRangeSnapshot.Fingerprint(editable.Document.Cuts) == CutlistRangeSnapshot.FromPlan(cutPlan).Key ||
                ConfirmKeepSelection())
                EditCurrentCutlist(this, editable, cutPlan);
            return;
        }
        if (ConfirmKeepSelection()) ShowCutlistSaveDialog(this, analysis, cutPlan);
    }

    private string? ShowCutlistSaveDialog(Window owner, MediaAnalysisResult analysis, CutPlan cutPlan,
        CutEngineKind? batchEngine = null, CutNamingState? draftNaming = null)
    {
        if (MainEditableCutlist() is { } editable)
            return EditCurrentCutlist(owner, editable, cutPlan);

        var sourcePath = _viewModel.FilePath;
        var fileName =
            _viewModel.FileName;

        var settings =
            new CutlistSettingsStore().Load()
            ?? CutlistSettings.CreateDefault();

        var namingSettings =
            new NamingSettingsLoader().Load();

        var cutApplicationSettings =
            new CutApplicationSettingsStore().Load()
            ?? CutApplicationSettings.CreateDefault();

        var currentNamingState = draftNaming ?? _cutNamingState;
        var cutlistViewModel =
            currentNamingState is null
                ? CutlistGenerationViewModelFactory.Create(
                    settings,
                    namingSettings,
                    fileName,
                    analysis)
                : CutlistGenerationViewModelFactory.Create(
                    settings,
                    fileName,
                    analysis,
                    currentNamingState,
                    namingSettings);

        cutlistViewModel.ApplyTemplateAuthor(
            _loadedCutlistAuthor);
        if (!string.IsNullOrWhiteSpace(_lastCutAudioNotice))
            cutlistViewModel.ApplyQuickText(_lastCutAudioNotice);
        cutlistViewModel.SelectedCutEngine =
            (batchEngine ?? CutlistIntendedApplicationResolver.PreferredEngine(
                _viewModel.FilePath,
                _loadedIntendedCutApplicationName,
                _lastSuccessfulCutMediaPath,
                _lastSuccessfulCutEngine));

        var dialog =
            new CutlistGenerationDialog(
                cutlistViewModel)
            {
                Owner = owner
            };
        if (batchEngine is not null) dialog.PrepareForBatch();

        var saveInProgress = false;
        string? savedPath = null;
        var captureDraft = () => new
        {
            cutlistViewModel.SuggestedMovieName, cutlistViewModel.Author, cutlistViewModel.UserComment,
            cutlistViewModel.SelectedRating, cutlistViewModel.EpgError, cutlistViewModel.ActualContent,
            cutlistViewModel.MissingBeginning, cutlistViewModel.MissingEnding, cutlistViewModel.MissingVideo,
            cutlistViewModel.MissingAudio, cutlistViewModel.OtherError, cutlistViewModel.OtherErrorDescription,
            cutlistViewModel.SelectedCutEngine
        };
        var initialDraft = captureDraft();
        dialog.Closing += (_, e) =>
        {
            // Keep the original and upload association stable until this save has finished.
            if (saveInProgress)
            {
                e.Cancel = true;
            }
            else if (savedPath is null && !initialDraft.Equals(captureDraft()))
            {
                e.Cancel = MessageBox.Show(dialog,
                    "Die Änderungen an den Cutlist-Angaben verwerfen?",
                    "Ungespeicherte Cutlist-Angaben", MessageBoxButton.YesNo, MessageBoxImage.Warning,
                    MessageBoxResult.No) != MessageBoxResult.Yes;
            }
        };

        dialog.SaveRequested += async (_, _) => await SaveAsync(saveAs: false);
        dialog.SaveAsRequested += async (_, _) => await SaveAsync(saveAs: true);
        dialog.ShowDialog();
        return savedPath;

        async Task SaveAsync(bool saveAs)
        {
            if (saveInProgress || !dialog.IsEnabled)
            {
                return;
            }

            saveInProgress = true;
            dialog.IsEnabled = false;
            var feedbackOperation = batchEngine is null ? CutlistFeedback.BeginOperation() : (long?)null;
            try
            {
                var originalFileName = Path.GetFileName(fileName);
                var applicationVersion =
                    typeof(MainWindow)
                        .Assembly
                        .GetName()
                        .Version?
                        .ToString(3)
                    ?? throw new InvalidOperationException(
                        "Die Anwendungsversion konnte nicht ermittelt werden.");

                var intendedCutApplication =
                    cutlistViewModel.SelectedCutEngine != CutEngineKind.Mp4Box
                        ? await CutlistIntendedApplicationResolver.ForOtrCanAsync(
                            new OtrCanSettingsStore().Load(), kind: cutlistViewModel.SelectedCutEngine)
                        : CutApplicationSettingsMapper.ToCutApplicationInfo(
                            cutApplicationSettings);

                var document =
                    cutlistViewModel.CreateDocument(
                        cutPlan,
                        originalFileName,
                        applicationVersion,
                        analysis,
                        intendedCutApplication);
                var namingState = cutlistViewModel.CreateNamingState();

                var ownDirectory = new VideoFolderSettingsStore().Load().OwnCutlistsDirectory;
                CutlistOutputTarget target;
                if (saveAs)
                {
                    var picker = new SaveFileDialog
                    {
                        Title = "Cutlist speichern unter", Filter = "Cutlist-Dateien (*.cutlist)|*.cutlist",
                        DefaultExt = ".cutlist", AddExtension = true, OverwritePrompt = false,
                        InitialDirectory = ownDirectory, FileName = CutlistFileName.FromOriginal(originalFileName),
                    };
                    if (picker.ShowDialog(dialog) != true) return;
                    target = await Task.Run(() => CutlistOutputTargetResolver.ResolveSaveAs(picker.FileName));
                }
                else
                {
                    target = await Task.Run(() => CutlistOutputTargetResolver.Resolve(ownDirectory, originalFileName));
                }

                var overwriteConfirmed = false;
                if (string.Equals(target.FilePath, _cutlistWork.ProtectedLocalPath, StringComparison.OrdinalIgnoreCase))
                {
                    MessageBox.Show(dialog, "Bitte unter einem anderen Namen speichern. Die geladene Vorlage bleibt erhalten.",
                        "Cutlist speichern", MessageBoxButton.OK, MessageBoxImage.Information);
                    return;
                }
                if (target.Exists)
                {
                    overwriteConfirmed = MessageBox.Show(
                        dialog,
                        $"Die Cutlist existiert bereits:{Environment.NewLine}{target.FilePath}" +
                        $"{Environment.NewLine}{Environment.NewLine}Möchtest Du diese Cutlist überschreiben?",
                        "Cutlist überschreiben",
                        MessageBoxButton.YesNo,
                        MessageBoxImage.Warning,
                        MessageBoxResult.No) == MessageBoxResult.Yes;
                    if (!overwriteConfirmed)
                    {
                        return;
                    }
                }

                var ownStand = _cutlistWork.CanClaimOwn(cutPlan);
                var foreignOrigin = _cutlistWork.ForeignOrigin;
                var importedDocument = _cutlistWork.ImportedDocument;
                var previouslySavedDocument = _cutlistWork.SavedDocument;
                await Task.Run(() =>
                {
                    CutlistFileWriter.WriteSafely(target.FilePath, document, overwriteExisting: overwriteConfirmed);
                    var originRecorded = foreignOrigin is null || _cutlistUploadHistory.RememberForeignOrigin(document, foreignOrigin);
                    if (ownStand && originRecorded) _cutlistUploadHistory.RememberOwn(document);
                });

                savedPath = target.FilePath;
                _lastSavedCutlistFilePath = target.FilePath;
                _cutlistWork.Saved(cutPlan, document);
                RefreshCutlistEditorialAction();
                _loadedIntendedCutApplicationName = document.General.IntendedCutApplicationName;
                _cutNamingState = namingState;
                if (ownStand)
                    await RefreshBatchSavedCutlistAsync(sourcePath, target.FilePath, document, importedDocument, previouslySavedDocument);

                saveInProgress = false;
                dialog.Close();
                if (feedbackOperation is { } operation && !_isClosed && !_shutdownStarted &&
                    ReferenceEquals(_viewModel.AnalysisResult, analysis))
                    CutlistFeedback.ShowSaved(operation, target.FilePath);
            }
            catch (Exception exception)
            {
                if (batchEngine is null) CutlistFeedback.BeginOperation();
                var message = exception.Message;
                if (exception is IOException or UnauthorizedAccessException &&
                    !message.Contains("Einstellungen", StringComparison.Ordinal))
                {
                    message += Environment.NewLine +
                        "Bitte überprüfe das Verzeichnis für eigene Cutlists unter Einstellungen.";
                }

                MessageBox.Show(
                    dialog,
                    message,
                    "Cutlist konnte nicht gespeichert werden",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            finally
            {
                saveInProgress = false;
                if (dialog.IsVisible)
                {
                    dialog.IsEnabled = true;
                }
            }
        }
    }

    private async void UploadCutlistButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (_cutlistUploadInProgress)
        {
            return;
        }

        if (_viewModel.AnalysisResult is null)
        {
            MessageBox.Show(
                this,
                "Bitte zuerst eine Mediendatei auswählen und erfolgreich analysieren.",
                "Cutlist hochladen",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        if (string.IsNullOrWhiteSpace(
                _lastSavedCutlistFilePath) ||
            !File.Exists(
                _lastSavedCutlistFilePath))
        {
            MessageBox.Show(
                this,
                "Bitte zuerst über „Cutlist erzeugen …“ eine Cutlist erstellen und speichern.",
                "Cutlist hochladen",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        var originalFileName =
            Path.GetFileName(
                _viewModel.FileName);

        CutlistDocument document;

        try
        {
            document =
                CutlistFileReader.Read(
                    _lastSavedCutlistFilePath);
        }
        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                $"Die gespeicherte Cutlist konnte nicht gelesen werden:" +
                $"{Environment.NewLine}{exception.Message}",
                "Cutlist hochladen",
                MessageBoxButton.OK,
                MessageBoxImage.Error);

            return;
        }

        if (!string.Equals(
                document.General.ApplyToFile,
                originalFileName,
                StringComparison.Ordinal))
        {
            MessageBox.Show(
                this,
                "Die zuletzt gespeicherte Cutlist gehört nicht zur aktuell geladenen Mediendatei." +
                $"{Environment.NewLine}{Environment.NewLine}" +
                "Bitte zuerst für diese Mediendatei eine neue Cutlist erzeugen und speichern.",
                "Cutlist hochladen",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var serverSettings =
            new CutlistServerSettingsStore().Load();

        if (serverSettings is null ||
            string.IsNullOrWhiteSpace(
                serverSettings.PersonalServerUrl))
        {
            MessageBox.Show(
                this,
                "Bitte zuerst unter Cutlist-Einstellungen die persönliche Server-URL eintragen.",
                "Cutlist hochladen",
                MessageBoxButton.OK,
                MessageBoxImage.Information);

            return;
        }

        if (!CutlistServerSettingsValidator.TryValidatePersonalServerUrl(
                serverSettings.PersonalServerUrl,
                out var errorMessage))
        {
            MessageBox.Show(
                this,
                errorMessage,
                "Cutlist hochladen",
                MessageBoxButton.OK,
                MessageBoxImage.Warning);

            return;
        }

        var cutlistFileName =
            Path.GetFileName(
                _lastSavedCutlistFilePath);
        var scope = CutlistUploadHistory.ServerScope(serverSettings.PersonalServerUrl);
        var upload = _cutlistUploadHistory.CreateUpload(cutlistFileName, document, scope);
        if (AlreadyUploaded())
        {
            MessageBox.Show(this, "Diese Schnittfassung ist bereits als hochgeladen erfasst.",
                "Cutlist hochladen", MessageBoxButton.OK, MessageBoxImage.Information);
            return;
        }

        var differsFromEditor = !CutlistRangeSnapshot.MatchesEditor(document, _cutPlanViewModel);
        var standNotice = differsFromEditor
            ? "Der aktuelle Editorstand weicht von der gespeicherten Cutlist ab. Bei Ja wird ausschließlich der abweichende gespeicherte Stand aus der unten genannten Datei übertragen. Wähle Nein, um zuerst den aktuellen Stand zu speichern.\n\n"
            : "";

        var confirmation =
            MessageBox.Show(
                this,
                standNotice + (upload.IsLegacyRevision ? "Der ältere Uploadnachweis kennt nur die Schnittgrenzen. Bitte prüfe, ob diese korrigierte Fassung noch nicht veröffentlicht wurde.\n\n" : "") +
                $"Die gespeicherte Cutlist{Environment.NewLine}" +
                $"{_lastSavedCutlistFilePath}{Environment.NewLine}{Environment.NewLine}" +
                $"für{Environment.NewLine}" +
                $"{originalFileName}{Environment.NewLine}{Environment.NewLine}" +
                "wird auf den persönlichen Cutlist-Server hochgeladen." +
                $"{Environment.NewLine}{Environment.NewLine}" +
                "Möchten Sie fortfahren?",
                "Cutlist hochladen",
                MessageBoxButton.YesNo,
                differsFromEditor ? MessageBoxImage.Warning : MessageBoxImage.Question,
                MessageBoxResult.No);

        if (confirmation !=
            MessageBoxResult.Yes)
        {
            return;
        }

        _cutlistUploadInProgress =
            true;

        if (sender is Button uploadButton)
        {
            uploadButton.IsEnabled =
                false;
        }

        try
        {
            using var gate = _cutlistUploadHistory.AcquireUploadLock(upload.RangeFingerprint!);
            if (AlreadyUploaded())
                throw new InvalidOperationException("Diese Schnittfassung ist bereits als hochgeladen erfasst.");
            var uploadResult =
                await SendCutlistToServerAsync(
                    serverSettings.PersonalServerUrl,
                    cutlistFileName,
                    upload.Payload);
            _cutlistUploadHistory.RememberUploaded(upload);
            _cutlistUploadHistory.RememberOwnServerPublication(upload, serverSettings.PersonalServerUrl, uploadResult.CutlistId);

            var serverMessage =
                string.IsNullOrWhiteSpace(
                    uploadResult.Message)
                    ? "Upload erfolgreich."
                    : uploadResult.Message;

            MessageBox.Show(
                this,
                "Die Cutlist wurde erfolgreich hochgeladen." +
                $"{Environment.NewLine}{Environment.NewLine}" +
                $"Server-ID: {uploadResult.CutlistId}" +
                $"{Environment.NewLine}" +
                serverMessage,
                "Cutlist hochladen",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }

        catch (Exception exception)
        {
            MessageBox.Show(
                this,
                $"Die Cutlist konnte nicht hochgeladen werden:" +
                $"{Environment.NewLine}{exception.Message}",
                "Cutlist hochladen",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
        finally
        {
            _cutlistUploadInProgress =
                false;

            if (sender is Button uploadButtonToEnable)
            {
                uploadButtonToEnable.IsEnabled =
                    true;
            }
        }

        bool AlreadyUploaded() => _cutlistUploadHistory.WasUploaded(upload) ||
            _cutlistUploadHistory.WasUploaded(upload.RangeFingerprint!) &&
            (!_cutlistUploadHistory.IsOwn(document) ||
                _cutlistUploadHistory.ReadForeignOrigin(document) == CutlistRangeSnapshot.Fingerprint(document.Cuts));
    }

    private static async Task<CutlistUploadResult> SendCutlistToServerAsync(string serverUrl, string fileName, byte[] payload)
    {
        using var httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
        var result = await new CutlistServerClient(httpClient)
            .UploadAsync(serverUrl, fileName, payload, ApplicationVersion.NumericVersion);
        if (string.IsNullOrWhiteSpace(result.CutlistId))
            throw new InvalidDataException("Der Cutlist-Server hat keine gültige Cutlist-ID zurückgegeben.");
        return result;
    }

    private async void SelectMediaFileButton_Click(
        object sender,
        RoutedEventArgs e)
    {
        if (!CanOpenMedia) return;

        StopSecondsJump();
        _mediaLoadInProgress = true;

        try
        {
            await SelectMediaFileAsync();
        }
        finally
        {
            _mediaLoadInProgress = false;
        }
    }

    private async Task SelectMediaFileAsync()
    {
        var originalDirectory = await Task.Run(() => VideoFolderPathResolver.Resolve(
            new VideoFolderSettingsStore().Load().OriginalVideosDirectory));

        if (_isClosed || _shutdownStarted) return;

        var dialog = new OpenFileDialog
        {
            Title = "Videodatei laden",
            InitialDirectory = originalDirectory,
            Filter = "Videodateien (*.mp4;*.avi;*.mkv;*.mov;*.ts;*.m2ts;*.mpg;*.mpeg;*.wmv;*.webm)|*.mp4;*.avi;*.mkv;*.mov;*.ts;*.m2ts;*.mpg;*.mpeg;*.wmv;*.webm|Alle Dateien (*.*)|*.*",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
        {
            return;
        }

        if (!ConfirmMediaReplacement()) return;
        await LoadMediaFileCoreAsync(dialog.FileName);
    }

    private async Task<bool> LoadMediaFileCoreAsync(string mediaPath, MediaAnalysisResult? probed = null,
        CutEditingMode? revisionMode = null)
    {
        if (_ratingTransitionInProgress || _isClosed || _shutdownStarted) return false;
        var editingSettings = await Task.Run(() => new AppearanceSettingsStore().Load(), _mediaInputCancellation.Token);
        if (_isClosed || _mediaInputCancellation.IsCancellationRequested) return false;
        if (revisionMode is null) EndBatchRevision();
        _cutlistRatings.Clear();
        _ = RefreshRatingActionAsync();
        ++_cutlistMediaGeneration;
        CutlistFeedback.Clear();
        ClearRepeatableCutReview();
        _logger.Information($"Mediendatei wurde ausgewählt: {mediaPath}");

        _playerFrameSearch.SetMedia(null);
        _keyframeNavigation.Reset();
        _cutPlanViewModel.Reset();
        _cutlistWork.Reset();

        _cutNamingState = null;
        _loadedCutlistAuthor = null;
        _loadedIntendedCutApplicationName = null;
        _lastSuccessfulCutMediaPath = null;
        _lastSuccessfulCutEngine = null;
        _lastCutAudioNotice = null;
        _lastSavedCutlistFilePath = null;
        RefreshCutlistEditorialAction();

        if (probed is null) await _viewModel.AnalyzeAsync(mediaPath, _mediaInputCancellation.Token);
        else await _viewModel.ApplyProbedMediaAsync(mediaPath, probed, _mediaInputCancellation.Token);
        if (_isClosed || _mediaInputCancellation.IsCancellationRequested) return false;

        if (_viewModel.MediaDuration.HasValue &&
            _viewModel.MediaDuration.Value > TimeSpan.Zero)
        {
            _cutPlanViewModel.Initialize(
                _viewModel.MediaDuration.Value, revisionMode ?? editingSettings.CutEditing);
            _cutlistWork.Start(_cutPlanViewModel.CreateCutPlanSnapshot());
        }

        try
        {
            await EnsureMediaPlayerInitializedAsync();

            if (_isClosed) return false;
            await _mediaPlayerService.LoadAsync(
                mediaPath, _mediaInputCancellation.Token);

            ConfigurePlayerFrameSearch(mediaPath);
            _ = LoadKeyframesAsync(mediaPath);

            if (revisionMode is null)
                await SearchCutlistsForCurrentMediaAsync(skipIfNotConfigured: true);
            return _viewModel.AnalysisResult is not null;
        }
        catch (Exception exception)
        {
            if (!_isClosed)
            {
                MessageBox.Show(
                    this,
                    $"Die Mediendatei konnte nicht wiedergegeben werden:" +
                    $"{Environment.NewLine}{exception.Message}",
                    "Wiedergabe fehlgeschlagen",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
        return false;
    }
}
