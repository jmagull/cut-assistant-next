using System.ComponentModel;
using System.IO;
using CutAssistantNext.App.Services;
using CutAssistantNext.App.Services.Cutting;
using CutAssistantNext.Core.Media;

namespace CutAssistantNext.App.ViewModels;

internal sealed class AutoBatchSourceExcludedException(string reason) : Exception(reason);
internal sealed class AutoBatchAlreadyQueuedException() : Exception("Bereits in Batch-CAN eingereiht.");

internal sealed record AutoBatchCandidate(string Source, BatchSourceIdentity Identity,
    MediaAnalysisResult Analysis, CutlistSearchResultsViewModel Model);

internal sealed class AutoBatchSelectionRow : INotifyPropertyChanged
{
    internal AutoBatchSelectionRow(AutoBatchFolderFile file)
    {
        SourcePath = Path.GetFullPath(file.Path);
        LastWriteTimeUtc = file.LastWriteTimeUtc;
        if (AutoBatchPreparation.ExclusionReason(SourcePath) is { } excluded) MarkExcluded(excluded);
        else SetStatus("Cutlist auswählen");
    }

    public string SourcePath { get; }
    public string FileName => Path.GetFileName(SourcePath);
    public DateTime LastWriteTimeUtc { get; private set; }
    public DateTime LastWriteTimeLocal => LastWriteTimeUtc.ToLocalTime();
    public string Status { get; private set; } = "";
    public string CutlistLabel { get; private set; } = "";
    public string StatusTone { get; private set; } = "Normal";
    public bool IsQueued { get; private set; }
    public bool IsExcluded { get; private set; }
    internal bool CanSearch => !IsQueued && !IsExcluded;

    internal void UpdateLastWriteTime(DateTime lastWriteTimeUtc)
    {
        if (LastWriteTimeUtc == lastWriteTimeUtc) return;
        LastWriteTimeUtc = lastWriteTimeUtc;
        Changed(nameof(LastWriteTimeUtc));
        Changed(nameof(LastWriteTimeLocal));
    }

    internal void SetStatus(string status)
    {
        if (Status == status) return;
        Status = status;
        Changed(nameof(Status));
    }

    internal void MarkQueued(CutlistResultRow? selected = null)
    {
        if (selected is not null)
        {
            CutlistLabel = selected.Author + " · " + selected.CutlistFileName;
            Changed(nameof(CutlistLabel));
        }
        if (!IsQueued)
        {
            IsQueued = true;
            Changed(nameof(IsQueued));
            SetStatus("Eingereiht");
        }
    }

    internal void UpdateBatchStatus(string status, string tone)
    {
        MarkQueued();
        SetStatus(status);
        if (StatusTone == tone) return;
        StatusTone = tone;
        Changed(nameof(StatusTone));
    }

    internal void MarkExcluded(string reason)
    {
        IsExcluded = true;
        SetStatus(reason);
        Changed(nameof(IsExcluded));
    }

    public event PropertyChangedEventHandler? PropertyChanged;
    private void Changed(string property) => PropertyChanged?.Invoke(this, new(property));
}
