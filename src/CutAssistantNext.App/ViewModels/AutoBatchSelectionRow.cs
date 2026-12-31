using System.ComponentModel;
using System.IO;
using System.Windows.Data;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Media;

namespace CutAssistantNext.App.ViewModels;

internal sealed class AutoBatchSourceExcludedException(string reason) : Exception(reason);
internal sealed class AutoBatchAlreadyQueuedException() : Exception("Bereits in Batch-CAN eingereiht.");

internal sealed record AutoBatchCandidate(string Source, BatchSourceIdentity Identity,
    MediaAnalysisResult Analysis, CutlistSearchResultsViewModel Model)
{
    public ListCollectionView ResultsView { get; } = CreateView(Model);

    private static ListCollectionView CreateView(CutlistSearchResultsViewModel model)
    {
        var view = new ListCollectionView(model.Results);
        view.GroupDescriptions.Add(new PropertyGroupDescription(nameof(CutlistResultRow.Source)));
        view.SortDescriptions.Add(new SortDescription(nameof(CutlistResultRow.SourceOrder), ListSortDirection.Ascending));
        view.SortDescriptions.Add(new SortDescription(nameof(CutlistResultRow.ServerOrder), ListSortDirection.Descending));
        return view;
    }
}

internal sealed class AutoBatchSelectionRow : INotifyPropertyChanged
{
    internal AutoBatchSelectionRow(string path, bool alreadyQueued)
    {
        SourcePath = Path.GetFullPath(path);
        if (alreadyQueued) MarkQueued();
        else if (AutoBatchPreparation.ExclusionReason(SourcePath) is { } excluded) MarkExcluded(excluded);
        else SetStatus("Cutlist auswählen");
    }

    public string SourcePath { get; }
    public string FileName => Path.GetFileName(SourcePath);
    public string Status { get; private set; } = "";
    private string? _queuedCutlistLabel;
    public string CutlistLabel => _queuedCutlistLabel ?? (Candidate?.Model.SelectedResult is { } selected
        ? selected.Author + " · " + selected.CutlistFileName : "");
    public bool IsQueued { get; private set; }
    public bool IsExcluded { get; private set; }
    internal AutoBatchCandidate? Candidate { get; private set; }
    internal bool CanSearch => !IsQueued && !IsExcluded;
    internal bool CanEnqueue => CanSearch && Candidate?.Model.CanLoad == true;

    internal void SetCandidate(AutoBatchCandidate? candidate)
    {
        if (Candidate is { } old) old.Model.PropertyChanged -= ModelChanged;
        Candidate = candidate;
        if (candidate is not null) candidate.Model.PropertyChanged += ModelChanged;
        Changed(nameof(CutlistLabel));
    }

    private void ModelChanged(object? sender, PropertyChangedEventArgs e)
    {
        if (e.PropertyName == nameof(CutlistSearchResultsViewModel.SelectedResult)) Changed(nameof(CutlistLabel));
    }

    internal void SetStatus(string status)
    {
        Status = status;
        Changed(nameof(Status));
    }

    internal void MarkQueued()
    {
        _queuedCutlistLabel ??= CutlistLabel;
        IsQueued = true;
        Changed(nameof(CutlistLabel));
        SetStatus("Eingereiht");
        Changed(nameof(IsQueued));
    }

    internal void MarkExcluded(string reason)
    {
        IsExcluded = true;
        SetCandidate(null);
        SetStatus(reason);
        Changed(nameof(IsExcluded));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Changed(string property) => PropertyChanged?.Invoke(this, new(property));
}