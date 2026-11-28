using CutAssistantNext.App.ViewModels;
using CutAssistantNext.Media.Playback;

namespace CutAssistantNext.App.Tests;

public sealed class PlaybackViewModelTests
{
    [Fact]
    public void Constructor_ProjectsInitialServiceState()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused,
            Position = TimeSpan.FromSeconds(65),
            Duration = TimeSpan.FromSeconds(130)
        };

        using var viewModel =
            new PlaybackViewModel(service);

        Assert.Equal(
            MediaPlayerState.Paused,
            viewModel.State);

        Assert.Equal(
            TimeSpan.FromSeconds(65),
            viewModel.Position);

        Assert.Equal(
            TimeSpan.FromSeconds(130),
            viewModel.Duration);

        Assert.Equal(65, viewModel.PositionSeconds);
        Assert.Equal(130, viewModel.DurationSeconds);

        Assert.Equal("00:01:05", viewModel.PositionText);
        Assert.Equal("00:02:10", viewModel.DurationText);

        Assert.True(viewModel.CanPlay);
        Assert.False(viewModel.CanPause);
        Assert.True(viewModel.CanSeek);
        Assert.False(viewModel.HasError);
    }

    [Theory]
    [InlineData(MediaPlayerState.Empty, false)]
    [InlineData(MediaPlayerState.Loading, true)]
    [InlineData(MediaPlayerState.Paused, true)]
    [InlineData(MediaPlayerState.Playing, true)]
    [InlineData(MediaPlayerState.Ended, true)]
    [InlineData(MediaPlayerState.Error, false)]
    public void Volume_ProjectsValueTextAndAvailability(
        MediaPlayerState state,
        bool expectedCanSetVolume)
    {
        var service = new StubMediaPlayerService
        {
            State = state,
            Volume = 75
        };

        using var viewModel =
            new PlaybackViewModel(service);

        Assert.Equal(75, viewModel.Volume);
        Assert.Equal("75 %", viewModel.VolumeText);
        Assert.Equal(
            expectedCanSetVolume,
            viewModel.CanSetVolume);
    }

    [Theory]
    [InlineData(null, null, "Frame \u2013 / ca. \u2013")]
    [InlineData(18526L, null, "Frame 18.526 / ca. \u2013")]
    [InlineData(null, 67500L, "Frame \u2013 / ca. 67.500")]
    [InlineData(18526L, 67500L, "Frame 18.526 / ca. 67.500")]
    public void FrameText_FormatsAvailableFrameValues(
        long? frameNumber,
        long? estimatedFrameCount,
        string expected)
    {
        var service = new StubMediaPlayerService
        {
            FrameNumber = frameNumber,
            EstimatedFrameCount = estimatedFrameCount
        };

        using var viewModel =
            new PlaybackViewModel(service);

        Assert.Equal(expected, viewModel.FrameText);
        var parts = expected.Split(" / ", StringSplitOptions.None);
        Assert.Equal(parts[0], viewModel.CurrentFrameText);
        Assert.Equal(" / " + parts[1], viewModel.TotalFrameText);
    }

    [Theory]
    [InlineData(MediaPlayerState.Empty, false)]
    [InlineData(MediaPlayerState.Loading, false)]
    [InlineData(MediaPlayerState.Paused, true)]
    [InlineData(MediaPlayerState.Playing, false)]
    [InlineData(MediaPlayerState.Ended, false)]
    [InlineData(MediaPlayerState.Error, false)]
    public void CanStepFrame_DependsOnPausedState(
        MediaPlayerState state,
        bool expected)
    {
        var service = new StubMediaPlayerService
        {
            State = state
        };

        using var viewModel =
            new PlaybackViewModel(service);

        Assert.Equal(expected, viewModel.CanStepFrame);
    }

    [Fact]
    public void ServiceEvents_RaiseExpectedPropertyChanges()
    {
        var service = new StubMediaPlayerService();

        using var viewModel =
            new PlaybackViewModel(service);

        var changedProperties = new List<string>();

        viewModel.PropertyChanged +=
            (_, eventArgs) =>
            {
                if (eventArgs.PropertyName is not null)
                {
                    changedProperties.Add(
                        eventArgs.PropertyName);
                }
            };

        service.State = MediaPlayerState.Playing;
        service.RaiseStateChanged();

        service.Position =
            TimeSpan.FromSeconds(12);

        service.Duration =
            TimeSpan.FromSeconds(120);

        service.RaisePositionChanged();
        service.FrameNumber = 18526;
        service.EstimatedFrameCount = 67500;
        service.RaiseFrameChanged();

        service.Volume = 75;
        service.RaiseVolumeChanged();

        service.ErrorMessage = "Testfehler";
        service.RaiseErrorOccurred();

        Assert.Contains(
            nameof(PlaybackViewModel.State),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.CanPause),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.CanStepFrame),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.PositionText),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.DurationText),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.FrameNumber),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.EstimatedFrameCount),
            changedProperties);

        Assert.Contains(nameof(PlaybackViewModel.CurrentFrameText), changedProperties);
        Assert.Contains(nameof(PlaybackViewModel.TotalFrameText), changedProperties);
        Assert.Contains(nameof(PlaybackViewModel.FrameText), changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.Volume),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.VolumeText),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.ErrorMessage),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.HasError),
            changedProperties);

        Assert.Equal("00:00:12", viewModel.PositionText);
        Assert.Equal("00:02:00", viewModel.DurationText);
        Assert.Equal(
            "Frame 18.526 / ca. 67.500",
            viewModel.FrameText);
        Assert.Equal(75, viewModel.Volume);
        Assert.Equal("75 %", viewModel.VolumeText);
        Assert.True(viewModel.CanPause);
        Assert.True(viewModel.HasError);
    }

    [Fact]
    public void DurationChanged_UpdatesDurationProperties()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused,
            Position = TimeSpan.FromSeconds(10)
        };

        using var viewModel =
            new PlaybackViewModel(service);

        var changedProperties = new List<string>();

        viewModel.PropertyChanged +=
            (_, eventArgs) =>
            {
                if (eventArgs.PropertyName is not null)
                {
                    changedProperties.Add(
                        eventArgs.PropertyName);
                }
            };

        service.Duration =
            TimeSpan.FromSeconds(120);

        service.RaiseDurationChanged();

        Assert.Equal(120, viewModel.DurationSeconds);
        Assert.Equal("00:02:00", viewModel.DurationText);
        Assert.True(viewModel.CanSeek);

        Assert.Contains(
            nameof(PlaybackViewModel.DurationSeconds),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.DurationText),
            changedProperties);

        Assert.Contains(
            nameof(PlaybackViewModel.CanSeek),
            changedProperties);
    }

    [Theory]
    [InlineData(MediaPlayerState.Empty, false)]
    [InlineData(MediaPlayerState.Loading, false)]
    [InlineData(MediaPlayerState.Paused, true)]
    [InlineData(MediaPlayerState.Playing, true)]
    [InlineData(MediaPlayerState.Ended, false)]
    public void PlaybackToggleState_ReflectsPlayerState(
        MediaPlayerState state,
        bool canTogglePlayback)
    {
        var service = new StubMediaPlayerService
        {
            State = state
        };

        using var viewModel =
            new PlaybackViewModel(service);

        Assert.Equal(
            canTogglePlayback,
            viewModel.CanTogglePlayback);
    }

    [Fact]
    public async Task TogglePlaybackAsync_WhilePaused_ForwardsToPlay()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused
        };

        using var viewModel =
            new PlaybackViewModel(service);

        await viewModel.TogglePlaybackAsync();

        Assert.Equal(1, service.PlayCallCount);
        Assert.Equal(0, service.PauseCallCount);
    }

    [Fact]
    public async Task TogglePlaybackAsync_WhilePlaying_ForwardsToPause()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Playing
        };

        using var viewModel =
            new PlaybackViewModel(service);

        await viewModel.TogglePlaybackAsync();

        Assert.Equal(0, service.PlayCallCount);
        Assert.Equal(1, service.PauseCallCount);
    }

    [Fact]
    public async Task TogglePlaybackAsync_IgnoresConcurrentClicksUntilPlayCompletes()
    {
        var completion = new TaskCompletionSource();
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused,
            PlayCompletion = completion.Task
        };
        using var viewModel = new PlaybackViewModel(service);

        var first = viewModel.TogglePlaybackAsync();
        await viewModel.TogglePlaybackAsync();
        Assert.Equal(1, service.PlayCallCount);

        completion.SetResult();
        await first;
        service.State = MediaPlayerState.Playing;
        await viewModel.TogglePlaybackAsync();
        Assert.Equal(1, service.PauseCallCount);
    }

    [Fact]
    public async Task PlayAsync_ForwardsToService()
    {
        var service = new StubMediaPlayerService();

        using var viewModel =
            new PlaybackViewModel(service);

        await viewModel.PlayAsync();

        Assert.Equal(1, service.PlayCallCount);
    }

    [Fact]
    public async Task PauseAsync_ForwardsToService()
    {
        var service = new StubMediaPlayerService();

        using var viewModel =
            new PlaybackViewModel(service);

        await viewModel.PauseAsync();

        Assert.Equal(1, service.PauseCallCount);
    }

    [Fact]
    public async Task SetVolumeAsync_ForwardsValueToService()
    {
        var service = new StubMediaPlayerService();

        using var viewModel =
            new PlaybackViewModel(service);

        await viewModel.SetVolumeAsync(75);

        Assert.Equal(
            [75],
            service.VolumeValues);
    }

    [Fact]
    public async Task StepForwardAsync_ForwardsToService()
    {
        var service = new StubMediaPlayerService();

        using var viewModel =
            new PlaybackViewModel(service);

        await viewModel.StepForwardAsync();

        Assert.Equal(1, service.StepForwardCallCount);
    }

    [Fact]
    public async Task StepBackwardAsync_ForwardsToService()
    {
        var service = new StubMediaPlayerService();

        using var viewModel =
            new PlaybackViewModel(service);

        await viewModel.StepBackwardAsync();

        Assert.Equal(1, service.StepBackwardCallCount);
    }

    [Fact]
    public async Task JumpBackwardTenSeconds_UsesDirectSeek()
    {
        var service = new StubMediaPlayerService
        { State = MediaPlayerState.Paused, Duration = TimeSpan.FromSeconds(200), Position = TimeSpan.FromSeconds(100) };
        using var viewModel = new PlaybackViewModel(service) { JumpSecondsText = "10" };
        await viewModel.JumpAsync(-1);
        Assert.Equal(TimeSpan.FromSeconds(90), Assert.Single(service.SeekPositions));
        Assert.Empty(service.StepFrameCounts);
    }

    [Fact]
    public async Task JumpForwardTenSeconds_UsesDirectSeek()
    {
        var service = new StubMediaPlayerService
        { State = MediaPlayerState.Paused, Duration = TimeSpan.FromSeconds(200), Position = TimeSpan.FromSeconds(100) };
        using var viewModel = new PlaybackViewModel(service) { JumpSecondsText = "10" };
        await viewModel.JumpAsync(1);
        Assert.Equal(TimeSpan.FromSeconds(110), Assert.Single(service.SeekPositions));
        Assert.Empty(service.StepFrameCounts);
    }

    [Fact]
    public async Task JumpBackwardTwentySeconds_UsesDirectSeek()
    {
        var service = new StubMediaPlayerService
        { State = MediaPlayerState.Paused, Duration = TimeSpan.FromSeconds(200), Position = TimeSpan.FromSeconds(100) };
        using var viewModel = new PlaybackViewModel(service) { JumpSecondsText = "20" };
        await viewModel.JumpAsync(-1);
        Assert.Equal(TimeSpan.FromSeconds(80), Assert.Single(service.SeekPositions));
        Assert.Empty(service.StepFrameCounts);
    }

    [Fact]
    public async Task JumpForwardTwentySeconds_UsesDirectSeek()
    {
        var service = new StubMediaPlayerService
        { State = MediaPlayerState.Paused, Duration = TimeSpan.FromSeconds(200), Position = TimeSpan.FromSeconds(100) };
        using var viewModel = new PlaybackViewModel(service) { JumpSecondsText = "20" };
        await viewModel.JumpAsync(1);
        Assert.Equal(TimeSpan.FromSeconds(120), Assert.Single(service.SeekPositions));
        Assert.Empty(service.StepFrameCounts);
    }

    [Fact]
    public void Seeking_KeepsTimelinePositionDuringServiceUpdates()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Playing,
            Position = TimeSpan.FromSeconds(10),
            Duration = TimeSpan.FromSeconds(120)
        };

        using var viewModel =
            new PlaybackViewModel(service);

        viewModel.BeginSeek();
        viewModel.UpdateSeekPosition(42.5);

        service.Position =
            TimeSpan.FromSeconds(20);

        service.RaisePositionChanged();

        Assert.True(viewModel.IsSeeking);
        Assert.Equal(20, viewModel.PositionSeconds);
        Assert.Equal(42.5, viewModel.TimelinePositionSeconds);
    }

    [Fact]
    public void BeginSeek_WithoutDuration_DoesNothing()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Playing,
            Position = TimeSpan.FromSeconds(10),
            Duration = null
        };

        using var viewModel =
            new PlaybackViewModel(service);

        viewModel.BeginSeek();

        Assert.False(viewModel.IsSeeking);
        Assert.Equal(10, viewModel.TimelinePositionSeconds);
    }

    [Fact]
    public void CancelSeek_RestoresCurrentServicePosition()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused,
            Position = TimeSpan.FromSeconds(10),
            Duration = TimeSpan.FromSeconds(120)
        };

        using var viewModel =
            new PlaybackViewModel(service);

        viewModel.BeginSeek();
        viewModel.UpdateSeekPosition(45);

        Assert.Equal(45, viewModel.TimelinePositionSeconds);

        viewModel.CancelSeek();

        Assert.False(viewModel.IsSeeking);
        Assert.Equal(10, viewModel.TimelinePositionSeconds);
        Assert.Empty(service.SeekPositions);
    }

    [Fact]
    public async Task CommitSeekAsync_ClampsAndForwardsPosition()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused,
            Position = TimeSpan.FromSeconds(10),
            Duration = TimeSpan.FromSeconds(120)
        };

        using var viewModel =
            new PlaybackViewModel(service);

        viewModel.BeginSeek();
        viewModel.UpdateSeekPosition(150);

        Assert.Equal(120, viewModel.TimelinePositionSeconds);

        await viewModel.CommitSeekAsync();

        Assert.False(viewModel.IsSeeking);

        Assert.Equal(
            new[] { TimeSpan.FromSeconds(120) },
            service.SeekPositions);
    }

    [Theory]
    [InlineData(MediaPlayerState.Paused)]
    [InlineData(MediaPlayerState.Playing)]
    [InlineData(MediaPlayerState.Ended)]
    public async Task SeekToAsync_UpdatesPlayerAndTimeline(MediaPlayerState state)
    {
        var service = new StubMediaPlayerService
        {
            State = state,
            Position = TimeSpan.FromSeconds(10),
            Duration = TimeSpan.FromSeconds(120)
        };
        using var viewModel = new PlaybackViewModel(service);

        await viewModel.SeekToAsync(TimeSpan.FromSeconds(42.5));

        Assert.Equal(new[] { TimeSpan.FromSeconds(42.5) }, service.SeekPositions);
        Assert.Equal(TimeSpan.FromSeconds(42.5), viewModel.Position);
        Assert.Equal(42.5, viewModel.TimelinePositionSeconds);
        Assert.False(viewModel.IsSeeking);
        Assert.Equal(0, service.PlayCallCount);
        Assert.Equal(0, service.PauseCallCount);
    }

    [Fact]
    public async Task SeekToAsync_PendingSeekShowsTargetAndIgnoresSecondRequest()
    {
        var completion = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused,
            Position = TimeSpan.FromSeconds(10),
            Duration = TimeSpan.FromSeconds(120),
            SeekCompletion = completion.Task
        };
        using var viewModel = new PlaybackViewModel(service);

        var pending = viewModel.SeekToAsync(TimeSpan.FromSeconds(42.5));
        Assert.True(viewModel.IsSeeking);
        Assert.Equal(42.5, viewModel.TimelinePositionSeconds);
        Assert.Equal(TimeSpan.FromSeconds(10), viewModel.Position);

        await viewModel.SeekToAsync(TimeSpan.FromSeconds(80));
        Assert.Single(service.SeekPositions);
        Assert.Equal(42.5, viewModel.TimelinePositionSeconds);

        completion.SetResult();
        await pending;
        Assert.False(viewModel.IsSeeking);
        Assert.Equal(42.5, viewModel.TimelinePositionSeconds);
    }

    [Theory]
    [InlineData(MediaPlayerState.Empty)]
    [InlineData(MediaPlayerState.Loading)]
    [InlineData(MediaPlayerState.Error)]
    public async Task SeekToAsync_WhenUnavailable_DoesNothing(MediaPlayerState state)
    {
        var service = new StubMediaPlayerService
        {
            State = state,
            Duration = TimeSpan.FromSeconds(120)
        };
        using var viewModel = new PlaybackViewModel(service);

        await viewModel.SeekToAsync(TimeSpan.FromSeconds(42.5));

        Assert.Empty(service.SeekPositions);
        Assert.False(viewModel.IsSeeking);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0d)]
    [InlineData(-1d)]
    public async Task SeekToAsync_WithoutPositiveDuration_DoesNothing(double? seconds)
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused,
            Duration = seconds.HasValue ? TimeSpan.FromSeconds(seconds.Value) : null
        };
        using var viewModel = new PlaybackViewModel(service);

        await viewModel.SeekToAsync(TimeSpan.FromSeconds(42.5));

        Assert.Empty(service.SeekPositions);
        Assert.False(viewModel.IsSeeking);
    }

    [Fact]
    public async Task SeekToAsync_DuringSliderDrag_KeepsBufferedPosition()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused,
            Duration = TimeSpan.FromSeconds(120)
        };
        using var viewModel = new PlaybackViewModel(service);
        viewModel.BeginSeek();
        viewModel.UpdateSeekPosition(35);

        await viewModel.SeekToAsync(TimeSpan.FromSeconds(80));

        Assert.True(viewModel.IsSeeking);
        Assert.Equal(35, viewModel.TimelinePositionSeconds);
        Assert.Empty(service.SeekPositions);
    }

    [Fact]
    public async Task SeekToAsync_CancellationEndsSeek()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused,
            Position = TimeSpan.FromSeconds(10),
            Duration = TimeSpan.FromSeconds(120)
        };
        using var viewModel = new PlaybackViewModel(service);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            viewModel.SeekToAsync(TimeSpan.FromSeconds(42.5), cancellation.Token));

        Assert.False(viewModel.IsSeeking);
        Assert.Equal(10, viewModel.TimelinePositionSeconds);
        Assert.Empty(service.SeekPositions);
    }

    [Fact]
    public async Task SeekToAsync_FailureEndsSeekAndPropagatesError()
    {
        var service = new StubMediaPlayerService
        {
            State = MediaPlayerState.Paused,
            Position = TimeSpan.FromSeconds(10),
            Duration = TimeSpan.FromSeconds(120),
            SeekError = new InvalidOperationException("Seek fehlgeschlagen.")
        };
        using var viewModel = new PlaybackViewModel(service);

        var exception = await Assert.ThrowsAsync<InvalidOperationException>(() =>
            viewModel.SeekToAsync(TimeSpan.FromSeconds(42.5)));

        Assert.Equal("Seek fehlgeschlagen.", exception.Message);
        Assert.False(viewModel.IsSeeking);
        Assert.Equal(10, viewModel.TimelinePositionSeconds);
    }

    [Fact]
    public void Dispose_UnsubscribesFromServiceEvents()
    {
        var service = new StubMediaPlayerService();
        var viewModel = new PlaybackViewModel(service);

        var propertyChangedCount = 0;

        viewModel.PropertyChanged +=
            (_, _) => propertyChangedCount++;

        viewModel.Dispose();

        service.RaiseStateChanged();
        service.RaisePositionChanged();
        service.RaiseDurationChanged();
        service.RaiseVolumeChanged();
        service.RaiseErrorOccurred();

        Assert.Equal(0, propertyChangedCount);
    }

    internal sealed class StubMediaPlayerService
        : IMediaPlayerService
    {
        public MediaPlayerState State { get; set; } =
            MediaPlayerState.Empty;

        public TimeSpan Position { get; set; } =
            TimeSpan.Zero;

        public TimeSpan? Duration { get; set; }

        public long? FrameNumber { get; set; }

        public long? EstimatedFrameCount { get; set; }

        public double Volume { get; set; } = 100;

        public string? ErrorMessage { get; set; }

        public int PlayCallCount { get; private set; }

        public int PauseCallCount { get; private set; }

        public int StepForwardCallCount { get; private set; }

        public int StepBackwardCallCount { get; private set; }

        public List<int> StepFrameCounts { get; } = [];

        public List<TimeSpan> SeekPositions { get; } = [];

        public Task? PlayCompletion { get; set; }

        public Task? SeekCompletion { get; set; }

        public Exception? SeekError { get; set; }

        public List<double> VolumeValues { get; } = [];

        public event EventHandler? StateChanged;

        public event EventHandler? PositionChanged;

        public event EventHandler? DurationChanged;

        public event EventHandler? FrameChanged;

        public event EventHandler? VolumeChanged;

        public event EventHandler? ErrorOccurred;

        public Task InitializeAsync(
            nint videoWindowHandle,
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task LoadAsync(
            string mediaFilePath,
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public Task PlayAsync(
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            PlayCallCount++;

            return PlayCompletion ?? Task.CompletedTask;
        }

        public Task PauseAsync(
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            PauseCallCount++;

            return Task.CompletedTask;
        }

        public Task StepForwardAsync(
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            StepForwardCallCount++;

            return Task.CompletedTask;
        }

        public Task StepBackwardAsync(
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            StepBackwardCallCount++;

            return Task.CompletedTask;
        }

        public Task StepFramesAsync(
            int frameCount,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            StepFrameCounts.Add(frameCount);

            return Task.CompletedTask;
        }

        public async Task SeekAsync(
            TimeSpan position,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();
            if (SeekError is not null)
            {
                throw SeekError;
            }

            SeekPositions.Add(position);
            if (SeekCompletion is not null)
            {
                await SeekCompletion.WaitAsync(cancellationToken);
            }

            Position = position;
            RaisePositionChanged();
        }

        public Task SetVolumeAsync(
            double volume,
            CancellationToken cancellationToken = default)
        {
            cancellationToken.ThrowIfCancellationRequested();

            Volume = volume;
            VolumeValues.Add(volume);

            return Task.CompletedTask;
        }

        public Task StopAsync(
            CancellationToken cancellationToken = default)
        {
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
        }

        public void RaiseStateChanged()
        {
            StateChanged?.Invoke(
                this,
                EventArgs.Empty);
        }

        public void RaisePositionChanged()
        {
            PositionChanged?.Invoke(
                this,
                EventArgs.Empty);
        }

        public void RaiseDurationChanged()
        {
            DurationChanged?.Invoke(
                this,
                EventArgs.Empty);
        }

        public void RaiseFrameChanged()
        {
            FrameChanged?.Invoke(
            this,
            EventArgs.Empty);
        }

        public void RaiseVolumeChanged()
        {
            VolumeChanged?.Invoke(
                this,
                EventArgs.Empty);
        }

        public void RaiseErrorOccurred()
        {
            ErrorOccurred?.Invoke(
                this,
                EventArgs.Empty);
        }
    }
}
