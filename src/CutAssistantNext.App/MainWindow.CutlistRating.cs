using System.Net.Http;
using System.Windows;
using CutAssistantNext.App.Dialogs;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Settings;

namespace CutAssistantNext.App;

public partial class MainWindow
{
    private CutlistRatingWorkflow _cutlistRatings = new(new CutlistRatingSettingsStore());
    private bool _ratingTransitionInProgress;

    internal Func<bool>? CutlistReplacementPrompt { get; set; }
    internal Func<bool>? MediaReplacementPrompt { get; set; }

    // Controlled WPF tests can substitute the editor without contacting the server.
    internal Func<UsedCutlistRatingContext, Task<bool>>? RatingEditor { get; set; }

    private async Task RefreshRatingActionAsync()
    {
        var current = _cutlistRatings.Current;
        RateCurrentCutlistButton.Visibility = Visibility.Collapsed;
        if (current is not null && await _cutlistRatings.IsAvailableAsync(current) &&
            ReferenceEquals(current, _cutlistRatings.Current) && !_isClosed && !_shutdownStarted)
            RateCurrentCutlistButton.Visibility = Visibility.Visible;
    }

    private async void RateCurrentCutlist_Click(object sender, RoutedEventArgs e) => await RateCurrentCutlistAsync();

    internal async Task<bool> RateCurrentCutlistAsync()
    {
        if (_ratingTransitionInProgress || _mediaLoadInProgress || _cutlistSearchInProgress ||
            _isClosed || _shutdownStarted || _cutlistRatings.Current is not { } current) return false;
        _ratingTransitionInProgress = true;
        var operation = CutlistFeedback.BeginOperation();
        try
        {
            if (!await _cutlistRatings.IsPendingAsync(current) || !ReferenceEquals(current, _cutlistRatings.Current))
                return false;
            var sent = await (RatingEditor ?? (context => ShowRatingEditorAsync(context, this)))(current);
            if (sent) CutlistFeedback.ShowRatingSent(operation);
            return sent;
        }
        catch
        {
            MessageBox.Show(this, "Der Bewertungsstatus konnte nicht sicher geprüft werden. Keine automatische Wiederholung.",
                "Cutlist-Bewertung", MessageBoxButton.OK, MessageBoxImage.Warning);
            return false;
        }
        finally
        {
            _ratingTransitionInProgress = false;
            if (!_isClosed) await RefreshRatingActionAsync();
        }
    }

    private Task<bool> ShowRatingEditorAsync(UsedCutlistRatingContext context, Window owner)
    {
        // Do not forward the credential to a redirect target or replay a POST after a redirect.
        using var handler = new HttpClientHandler { AllowAutoRedirect = false };
        using var http = new HttpClient(handler) { Timeout = TimeSpan.FromSeconds(15) };
        var client = new CutlistServerClient(http);
        var service = new CutlistRatingService(new CutlistRatingSettingsStore(), client.RateAsync);
        var dialog = new CutlistRatingDialog(context, service) { Owner = owner };
        dialog.ShowDialog();
        return Task.FromResult(dialog.CompletedSuccessfully);
    }
}
