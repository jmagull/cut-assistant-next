using System.Runtime.ExceptionServices;
using System.Windows;
using System.Windows.Controls;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Cutting;
using CutAssistantNext.Core.Media;

namespace CutAssistantNext.App.Tests;

[Collection("WpfUi")]
public sealed class AudioMp4BoxFallbackDialogTests
{
    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void FrameTimeDialogsShareLayoutAndOnlyExplicitMp4BoxIsAvailable(bool light, bool available)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var request = new CutRequest(Path.Combine(Path.GetTempPath(), "source.mp4"),
                    Path.Combine(Path.GetTempPath(), "target.mp4"), [new(TimeSpan.Zero, TimeSpan.FromSeconds(5))], 50);
                var evidence = new FrameTimeFallbackEvidence(request, new(1, 1, "hash"), null, false, "index", "times", "keys");
                var offer = new FrameTimeFallbackOffer(new(light, new InvalidDataException("Bildzeitfehler"), evidence),
                    available, available ? null : "Tool fehlt.");
                var single = new AudioMp4BoxFallbackDialog(offer, "Film.mp4");
                var batch = new BatchAudioDecisionDialog("Film.mp4", new(offer.Diagnosis, [], CanUseMp4Box: available, FrameTimeOffer: offer),
                    string.Join("\n", Enumerable.Repeat("Protokoll", 30)), _ => throw new InvalidOperationException("No automatic choice"));
                Assert.Equal(offer.Title, single.Title);
                Assert.Equal(single.Title, batch.Title);
                foreach (var view in new[] { single.DecisionView, batch.DecisionView })
                {
                    var retry = Assert.IsType<Button>(view.FindName("RetryButton"));
                    Assert.Equal(available ? Visibility.Visible : Visibility.Collapsed, retry.Visibility);
                    Assert.False(retry.IsDefault);
                    Assert.True(Assert.IsType<Button>(view.FindName("CancelButton")).IsDefault);
                    foreach (var name in new[] { "TrackButton", "LightButton", "RepairButton", "Eac3ReencodeButton" })
                        Assert.Equal(Visibility.Collapsed, Assert.IsType<Button>(view.FindName(name)).Visibility);
                    var warning = Assert.IsType<TextBlock>(view.FindName("Mp4BoxHintText"));
                    Assert.Equal(FrameTimeFallbackOffer.Warning, warning.Text);
                    var details = Assert.IsType<Button>(view.FindName("DetailsButton"));
                    var cancel = Assert.IsType<Button>(view.FindName("CancelButton"));
                    Assert.Equal(HorizontalAlignment.Left, details.HorizontalAlignment);
                    Assert.Equal(HorizontalAlignment.Right, cancel.HorizontalAlignment);
                    details.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    view.Measure(new Size(620, 420)); view.Arrange(new Rect(0, 0, 620, 420)); view.UpdateLayout();
                    var bounds = warning.TransformToAncestor(view).TransformBounds(new Rect(warning.RenderSize));
                    Assert.True(bounds.Height > 0 && bounds.Top >= 0 && bounds.Bottom <= view.ActualHeight + .1);
                }
                Assert.Equal(AudioRecoveryChoice.Cancel, single.SelectedChoice);
                single.Close(); batch.Close();
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); Assert.True(thread.Join(TimeSpan.FromSeconds(15)));
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public void Mp4BoxWarningStaysFullyVisibleWithLongDetailsInCompactDialog(bool isBatch)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var media = new MediaAnalysisResult("mp4", "MP4", 1, TimeSpan.FromSeconds(10), [],
                    [new(1, "aac", null, 48000, 2, "stereo"), new(2, "ac3", null, 48000, 6, "5.1")]);
                var diagnosis = string.Join(Environment.NewLine, Enumerable.Repeat("otr-can Light: Kanalprüfung fehlgeschlagen", 24));
                var error = new OtrCanAudioFailureException(media, media, new InvalidOperationException(diagnosis), lightDiagnosis: diagnosis);
                var tracks = new AudioTrackRecoveryOffer("Fehlerhafte Tonspur: Spur 2. Verbleibende Tonspur(en): Spur 1.",
                    _ => throw new Exception("only render"));
                var offer = new AudioRecoveryOffer(error, new AacGapRepairOffer("unavailable"), TrackRecovery: tracks);
                var single = isBatch ? null : new AudioMp4BoxFallbackDialog(offer, "Beispielfilm.mp4");
                var batch = isBatch ? new BatchAudioDecisionDialog("Beispielfilm.mp4", BatchCutDecision.FromAudioOffer(offer)!, diagnosis, _ => false) : null;
                var view = single?.DecisionView ?? batch!.DecisionView;
                var hint = Assert.IsType<TextBlock>(view.FindName("Mp4BoxHintText"));
                var question = Assert.IsType<TextBlock>(view.FindName("DecisionQuestion"));
                var details = Assert.IsType<Button>(view.FindName("DetailsButton"));
                var cancel = Assert.IsType<Button>(view.FindName("CancelButton"));
                var scroll = Assert.IsType<ScrollViewer>(view.FindName("DiagnosisScrollViewer"));
                Assert.Same(question.Parent, hint.Parent);
                details.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                view.Measure(new Size(620, 420));
                view.Arrange(new Rect(0, 0, 620, 420));
                view.UpdateLayout();
                Assert.True(scroll.ExtentHeight > scroll.ViewportHeight);
                foreach (var element in new FrameworkElement[] { hint, details, cancel })
                {
                    var bounds = element.TransformToAncestor(view).TransformBounds(new Rect(element.RenderSize));
                    Assert.True(bounds.Height > 0 && bounds.Top >= 0 && bounds.Bottom <= view.ActualHeight + 0.1,
                        $"{element.Name}: {bounds} outside view height {view.ActualHeight}");
                }
                single?.Close();
                batch?.Close();
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); Assert.True(thread.Join(TimeSpan.FromSeconds(15)));
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

    [Theory]
    [InlineData(true, true)]
    [InlineData(true, false)]
    [InlineData(false, true)]
    [InlineData(false, false)]
    public void LightDialogShowsOnlyAvailableAlternativesWithMatchingLabels(bool tracksAvailable, bool mp4Available)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var media = new MediaAnalysisResult("mp4", "MP4", 1, TimeSpan.FromSeconds(10), [],
                    [new(1, "aac", null, 48000, 2, "stereo"), new(2, "ac3", null, 48000, 6, "5.1")]);
                var error = new OtrCanAudioFailureException(media, media, new InvalidOperationException("Technischer Kanalprüfungsfehler"),
                    lightDiagnosis: "otr-can Light: Kanalprüfung fehlgeschlagen");
                var tracks = tracksAvailable ? new AudioTrackRecoveryOffer("AC-3 entfällt; AAC bleibt", _ => throw new Exception("only render")) :
                    new AudioTrackRecoveryOffer("Spur-Abwahl gesperrt");
                var offer = new AudioRecoveryOffer(error, new AacGapRepairOffer("unavailable"),
                    mp4Available, "nicht gefunden", TrackRecovery: tracks);
                var dialog = new AudioMp4BoxFallbackDialog(offer, "Beispielfilm.mp4");
                var batch = new BatchAudioDecisionDialog("Beispielfilm.mp4", BatchCutDecision.FromAudioOffer(offer)!,
                    "Technisches Protokoll", _ => false);
                Assert.Equal(dialog.Title, batch.Title);
                foreach (var name in new[] { "HeadingText", "FilmName", "DiagnosisText", "TrackStatusText", "Mp4BoxStatusText",
                             "Mp4BoxHintText", "DecisionQuestion", "RepairStatusText", "LightHintText", "Eac3HintText" })
                {
                    var singleText = Assert.IsType<TextBlock>(dialog.DecisionView.FindName(name));
                    var batchText = Assert.IsType<TextBlock>(batch.DecisionView.FindName(name));
                    Assert.Equal(singleText.Text, batchText.Text);
                    Assert.Equal(singleText.Visibility, batchText.Visibility);
                    Assert.Equal(singleText.FontSize, batchText.FontSize);
                    Assert.Equal(singleText.FontWeight, batchText.FontWeight);
                    Assert.Equal(singleText.Margin, batchText.Margin);
                }
                Assert.Equal(Visibility.Collapsed, Assert.IsType<TextBlock>(dialog.DecisionView.FindName("BatchHint")).Visibility);
                Assert.Equal(Visibility.Visible, Assert.IsType<TextBlock>(batch.DecisionView.FindName("BatchHint")).Visibility);
                foreach (var name in new[] { "TrackButton", "RetryButton", "LightButton", "RepairButton",
                             "Eac3ReencodeButton", "DetailsButton", "CancelButton" })
                {
                    var singleButton = Assert.IsType<Button>(dialog.DecisionView.FindName(name));
                    var batchButton = Assert.IsType<Button>(batch.DecisionView.FindName(name));
                    Assert.Equal(singleButton.Visibility, batchButton.Visibility);
                    Assert.Equal(singleButton.HorizontalAlignment, batchButton.HorizontalAlignment);
                    Assert.Equal(singleButton.Margin, batchButton.Margin);
                    Assert.Equal(singleButton.Padding, batchButton.Padding);
                    Assert.Equal(singleButton.Width, batchButton.Width);
                }
                batch.Close();
                dialog.Measure(new Size(620, 700)); dialog.Arrange(new Rect(0, 0, 620, dialog.DesiredSize.Height)); dialog.UpdateLayout();
                Assert.Contains("otr-can Light", dialog.Title);
                Assert.Equal(dialog.Title, Assert.IsType<TextBlock>(dialog.DecisionView.FindName("HeadingText")).Text);
                var question = Assert.IsType<TextBlock>(dialog.DecisionView.FindName("DecisionQuestion"));
                Assert.Equal("Wie möchtest Du den Film schneiden?", question.Text);
                Assert.Equal(tracksAvailable || mp4Available ? Visibility.Visible : Visibility.Collapsed, question.Visibility);
                var track = Assert.IsType<Button>(dialog.DecisionView.FindName("TrackButton"));
                var mp4 = Assert.IsType<Button>(dialog.DecisionView.FindName("RetryButton"));
                Assert.Equal(tracksAvailable ? Visibility.Visible : Visibility.Collapsed, track.Visibility);
                Assert.Equal(mp4Available ? Visibility.Visible : Visibility.Collapsed, mp4.Visibility);
                Assert.Equal(track.Width, mp4.Width);
                Assert.Equal(new[] { "Fehlerhafte Tonspur abwählen", "Framegenauer Schnitt mit otr-can Light" },
                    Assert.IsType<StackPanel>(track.Content).Children.OfType<TextBlock>().Select(text => text.Text));
                Assert.Equal(new[] { "Alle Tonspuren behalten", "Keyframebasierter Schnitt mit MP4Box" },
                    Assert.IsType<StackPanel>(mp4.Content).Children.OfType<TextBlock>().Select(text => text.Text));
                Assert.Contains(tracksAvailable ? "AC-3 entfällt; AAC bleibt" : "Spur-Abwahl gesperrt",
                    Assert.IsType<TextBlock>(dialog.DecisionView.FindName("TrackStatusText")).Text);
                var hint = Assert.IsType<TextBlock>(dialog.DecisionView.FindName("Mp4BoxHintText"));
                Assert.Equal(mp4Available ? Visibility.Visible : Visibility.Collapsed, hint.Visibility);
                Assert.Contains("MP4Box repariert vorhandene Tonfehler nicht", hint.Text);
                var cancel = Assert.IsType<Button>(dialog.DecisionView.FindName("CancelButton"));
                Assert.True(cancel.IsDefault); Assert.True(cancel.IsCancel);
                var details = Assert.IsType<Button>(dialog.DecisionView.FindName("DetailsButton"));
                Assert.Equal(HorizontalAlignment.Left, details.HorizontalAlignment);
                Assert.Equal(HorizontalAlignment.Right, cancel.HorizontalAlignment);
                var footer = Assert.IsType<Grid>(details.Parent);
                Assert.Same(footer, cancel.Parent);
                Assert.True(footer.Margin.Top >= 12);
                details.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                var protocol = Assert.IsType<TextBox>(dialog.DecisionView.FindName("Protocol"));
                Assert.Equal(Visibility.Visible, protocol.Visibility);
                Assert.Contains("Technischer Kanalprüfungsfehler", protocol.Text);
                details.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                Assert.Equal(Visibility.Collapsed, protocol.Visibility);
                Assert.Equal(AudioRecoveryChoice.Cancel, dialog.SelectedChoice);
                dialog.Close();
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); Assert.True(thread.Join(TimeSpan.FromSeconds(15)));
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
    }

    [Fact]
    public void CancelIsDefaultAndRetryRequiresItsOwnExplicitAction()
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var media = new MediaAnalysisResult("mp4", "MP4", 1, TimeSpan.FromSeconds(10), [], [new(1, "aac", null, 48000, 2, "stereo")]);
                var error = new OtrCanAudioFailureException(media, media, new InvalidOperationException("[audio-diagnostic-v1] gap"));
                var dialog = new AudioMp4BoxFallbackDialog(error);
                dialog.Measure(new Size(760, 700)); dialog.Arrange(new Rect(0, 0, 760, dialog.DesiredSize.Height)); dialog.UpdateLayout();
                var retry = Assert.IsType<Button>(dialog.DecisionView.FindName("RetryButton"));
                Assert.False(retry.IsDefault); Assert.Equal("Mit MP4Box schneiden", retry.Content);
                var cancel = Assert.IsType<Button>(dialog.DecisionView.FindName("CancelButton")); Assert.True(cancel.IsDefault); Assert.True(cancel.IsCancel);
                var text = Assert.IsType<TextBlock>(dialog.DecisionView.FindName("DiagnosisText")); Assert.Equal(error.Message, text.Text);
                Assert.True(dialog.DesiredSize.Height <= 700); dialog.Close();
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); Assert.True(thread.Join(TimeSpan.FromSeconds(15)));
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
    [Theory]
    [InlineData(true, true, false, true)]
    [InlineData(false, true, false, false)]
    [InlineData(false, false, false, true)]
    [InlineData(false, true, true, false)]
    public void ShowsOnlyProvenActionsWithCancelAsDefault(bool repairable, bool mp4Available, bool canOmitTrack, bool lightAvailable)
    {
        Exception? failure = null;
        var thread = new Thread(() =>
        {
            try
            {
                var media = new MediaAnalysisResult("mp4", "MP4", 1, TimeSpan.FromSeconds(10), [], [new(1, "aac", null, 48000, 2, "stereo")]);
                var error = new OtrCanAudioFailureException(media, media, new InvalidOperationException("[audio-diagnostic-v1] gap"));
                var repair = new AacGapRepairOffer(repairable ? "512 fehlende Samples" : "Fehlender Endton", repairable ? (_, _, _) => throw new Exception("should only render") : null);
                var tracks = canOmitTrack ? new AudioTrackRecoveryOffer("AC-3 entfällt; AAC bleibt", _ => throw new Exception("only render")) :
                    new AudioTrackRecoveryOffer("Keine nachgewiesene Restspur");
                var dialog = new AudioMp4BoxFallbackDialog(new AudioRecoveryOffer(error, repair, mp4Available, "nicht gefunden", TrackRecovery: tracks, CanUseOtrCanLight: lightAvailable));
                dialog.Measure(new Size(620, 700)); dialog.Arrange(new Rect(0, 0, 620, dialog.DesiredSize.Height)); dialog.UpdateLayout();
                var retry = Assert.IsType<Button>(dialog.DecisionView.FindName("RetryButton"));
                var action = Assert.IsType<Button>(dialog.DecisionView.FindName("RepairButton"));
                var light = Assert.IsType<Button>(dialog.DecisionView.FindName("LightButton"));
                Assert.Equal(lightAvailable ? Visibility.Visible : Visibility.Collapsed, light.Visibility);
                Assert.False(light.IsDefault);
                Assert.Equal("Mit MP4Box schneiden", retry.Content); Assert.Equal(mp4Available, retry.IsEnabled);
                Assert.Equal(mp4Available ? Visibility.Visible : Visibility.Collapsed, retry.Visibility);
                var trackButton = Assert.IsType<Button>(dialog.DecisionView.FindName("TrackButton"));
                Assert.Equal(canOmitTrack ? Visibility.Visible : Visibility.Collapsed, trackButton.Visibility);
                Assert.Equal(canOmitTrack, trackButton.IsEnabled);
                Assert.False(trackButton.IsDefault);
                Assert.Contains(canOmitTrack ? "AAC bleibt" : "Keine nachgewiesene Restspur",
                    Assert.IsType<TextBlock>(dialog.DecisionView.FindName("TrackStatusText")).Text);
                Assert.Equal(repairable ? Visibility.Visible : Visibility.Collapsed, action.Visibility);
                Assert.Equal(repairable, action.IsEnabled); Assert.False(action.IsDefault); Assert.False(retry.IsDefault);
                var cancel = Assert.IsType<Button>(dialog.DecisionView.FindName("CancelButton")); Assert.True(cancel.IsDefault); Assert.True(cancel.IsCancel);
                Assert.Equal(AudioRecoveryChoice.Cancel, dialog.SelectedChoice);
                Assert.Contains(repairable ? "512" : "Fehlender Endton", Assert.IsType<TextBlock>(dialog.DecisionView.FindName("RepairStatusText")).Text);
                Assert.True(dialog.DesiredSize.Height <= 700);
                dialog.Close();
            }
            catch (Exception error) { failure = error; }
        });
        thread.SetApartmentState(ApartmentState.STA); thread.Start(); Assert.True(thread.Join(TimeSpan.FromSeconds(15)));
        if (failure is not null) ExceptionDispatchInfo.Capture(failure).Throw();
    }
}
